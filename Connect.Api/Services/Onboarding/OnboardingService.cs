using Connect.Core.Entities;
using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Onboarding;
using Connect.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Services.Onboarding;

public class OnboardingService(ConnectDbContext db, IStorageService storage) : IOnboardingService
{
    private const int MaxPhotosPerUser = 6;

    private static readonly HashSet<string> AllowedImageTypes =
        ["image/jpeg", "image/png", "image/webp"];

    private static readonly HashSet<string> AllowedDocTypes =
        ["image/jpeg", "image/png", "application/pdf"];

    public async Task CompleteOnboardingAsync(
        int userId, CompleteOnboardingRequest request, CancellationToken ct = default)
    {
        if (!request.AgeVerified)
            throw new InvalidOperationException("Age verification must be accepted.");

        var age = CalculateAge(request.DateOfBirth);
        if (age < 18)
            throw new InvalidOperationException("You must be 18 or older to use this platform.");

        var user = await db.Users.FindAsync([userId], ct)
            ?? throw new InvalidOperationException("User not found.");

        user.DateOfBirth    = request.DateOfBirth;
        user.Gender         = request.Gender;
        user.AgeVerifiedSelf = true;

        await db.SaveChangesAsync(ct);
    }

    public async Task UploadPhotoAsync(
        int userId, Stream fileStream, string contentType, bool isProfilePhoto, CancellationToken ct = default)
    {
        if (!AllowedImageTypes.Contains(contentType))
            throw new InvalidOperationException("Unsupported image type. Use JPEG, PNG, or WebP.");

        var photoCount = await db.UserPhotos.CountAsync(p => p.UserId == userId, ct);
        if (photoCount >= MaxPhotosPerUser)
            throw new InvalidOperationException($"Maximum of {MaxPhotosPerUser} photos allowed.");

        var ext      = contentType switch { "image/png" => "png", "image/webp" => "webp", _ => "jpg" };
        var key      = $"photos/{userId}/{Guid.NewGuid():N}.{ext}";
        var imageUrl = await storage.UploadAsync(key, fileStream, contentType, ct);

        // If this is set as profile photo, demote any existing profile photo
        if (isProfilePhoto)
        {
            var existingProfile = await db.UserPhotos
                .Where(p => p.UserId == userId && p.IsProfilePhoto)
                .ToListAsync(ct);
            existingProfile.ForEach(p => p.IsProfilePhoto = false);
        }

        var nextSort = (byte)Math.Min(photoCount + 1, MaxPhotosPerUser);

        db.UserPhotos.Add(new UserPhoto
        {
            UserId         = userId,
            ImageUrl       = imageUrl,
            SortOrder      = nextSort,
            IsProfilePhoto = isProfilePhoto,
            IsApproved     = false,
            UploadedAt     = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
    }

    public async Task DeletePhotoAsync(int userId, int photoId, CancellationToken ct = default)
    {
        var photo = await db.UserPhotos
            .FirstOrDefaultAsync(p => p.UserPhotoId == photoId && p.UserId == userId, ct)
            ?? throw new InvalidOperationException("Photo not found.");

        // Extract R2 key from URL (everything after the base URL)
        var uri = new Uri(photo.ImageUrl);
        var key = uri.AbsolutePath.TrimStart('/');

        db.UserPhotos.Remove(photo);
        await db.SaveChangesAsync(ct);

        await storage.DeleteAsync(key, ct);
    }

    public async Task ApplyForHostAsync(
        int userId, ApplyForHostRequest request, CancellationToken ct = default)
    {
        if (request.TokenRatePerMinute <= 0)
            throw new InvalidOperationException("Token rate must be greater than zero.");

        var user = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId, ct)
            ?? throw new InvalidOperationException("User not found.");

        if (!user.AgeVerifiedSelf || user.Gender is null)
            throw new InvalidOperationException("Complete onboarding before applying to be a host.");

        if (user.Role == UserRole.Host)
            throw new InvalidOperationException("User is already a host.");

        user.Role = UserRole.Host;

        if (user.Profile is null)
        {
            db.UserProfiles.Add(new UserProfile
            {
                UserId             = userId,
                Bio                = request.Bio,
                TokenRatePerMinute = request.TokenRatePerMinute,
                IsHostApproved     = false,
                UpdatedAt          = DateTime.UtcNow
            });
        }
        else
        {
            user.Profile.Bio                = request.Bio;
            user.Profile.TokenRatePerMinute = request.TokenRatePerMinute;
            user.Profile.IsHostApproved     = false;
            user.Profile.UpdatedAt          = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task UploadIdDocumentAsync(
        int userId, Stream fileStream, string contentType, CancellationToken ct = default)
    {
        if (!AllowedDocTypes.Contains(contentType))
            throw new InvalidOperationException("Unsupported document type. Use JPEG, PNG, or PDF.");

        var user = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId && u.Role == UserRole.Host, ct)
            ?? throw new InvalidOperationException("Host user not found.");

        if (user.Profile is null)
            throw new InvalidOperationException("Host profile not found.");

        var ext = contentType == "application/pdf" ? "pdf"
                : contentType == "image/png"        ? "png"
                : "jpg";
        var key = $"ids/{userId}/{Guid.NewGuid():N}.{ext}";
        var url = await storage.UploadAsync(key, fileStream, contentType, ct);

        user.Profile.IdDocumentUrl = url;
        user.Profile.UpdatedAt     = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
    }

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age   = today.Year - dob.Year;
        if (dob.AddYears(age) > today) age--;
        return age;
    }
}
