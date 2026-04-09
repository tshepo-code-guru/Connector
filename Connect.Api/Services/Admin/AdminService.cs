using Connect.Core.Enums;
using Connect.Core.Interfaces;
using Connect.Core.Models.Admin;
using Connect.Data;
using Microsoft.EntityFrameworkCore;

namespace Connect.Api.Services.Admin;

public class AdminService(ConnectDbContext db, IStorageService storage) : IAdminService
{
    // ── Photos ────────────────────────────────────────────────────────────────

    public async Task<IEnumerable<PendingPhotoDto>> GetPendingPhotosAsync(CancellationToken ct = default)
    {
        return await db.UserPhotos
            .Where(p => !p.IsApproved)
            .OrderBy(p => p.UploadedAt)
            .Select(p => new PendingPhotoDto
            {
                UserPhotoId     = p.UserPhotoId,
                UserId          = p.UserId,
                UserDisplayName = p.User.DisplayName,
                ImageUrl        = p.ImageUrl,
                IsProfilePhoto  = p.IsProfilePhoto,
                UploadedAt      = p.UploadedAt
            })
            .ToListAsync(ct);
    }

    public async Task ApprovePhotoAsync(int photoId, int adminUserId, CancellationToken ct = default)
    {
        var photo = await db.UserPhotos.FindAsync([photoId], ct)
            ?? throw new InvalidOperationException("Photo not found.");

        photo.IsApproved  = true;
        photo.ApprovedAt  = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task RejectPhotoAsync(int photoId, int adminUserId, CancellationToken ct = default)
    {
        var photo = await db.UserPhotos.FindAsync([photoId], ct)
            ?? throw new InvalidOperationException("Photo not found.");

        // Extract key from URL and delete from R2
        var key = new Uri(photo.ImageUrl).AbsolutePath.TrimStart('/');
        db.UserPhotos.Remove(photo);
        await db.SaveChangesAsync(ct);
        await storage.DeleteAsync(key, ct);
    }

    // ── Hosts ─────────────────────────────────────────────────────────────────

    public async Task<IEnumerable<PendingHostDto>> GetPendingHostsAsync(CancellationToken ct = default)
    {
        return await db.Users
            .Where(u => u.Role == UserRole.Host && u.Profile != null && !u.Profile.IsHostApproved)
            .OrderBy(u => u.CreatedAt)
            .Select(u => new PendingHostDto
            {
                UserId             = u.UserId,
                DisplayName        = u.DisplayName,
                Email              = u.Email,
                CountryCode        = u.CountryCode,
                Bio                = u.Profile!.Bio,
                TokenRatePerMinute = u.Profile!.TokenRatePerMinute,
                IdDocumentUrl      = u.Profile!.IdDocumentUrl,
                AppliedAt          = u.Profile!.UpdatedAt
            })
            .ToListAsync(ct);
    }

    public async Task ApproveHostAsync(int userId, int adminUserId, CancellationToken ct = default)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct)
            ?? throw new InvalidOperationException("Host profile not found.");

        profile.IsHostApproved       = true;
        profile.HostApprovedAt       = DateTime.UtcNow;
        profile.HostApprovedByUserId = adminUserId;
        profile.UpdatedAt            = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
    }

    public async Task RejectHostAsync(int userId, int adminUserId, string? notes, CancellationToken ct = default)
    {
        var user = await db.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.UserId == userId, ct)
            ?? throw new InvalidOperationException("User not found.");

        // Revert role back to Viewer
        user.Role = UserRole.Viewer;

        if (user.Profile is not null)
        {
            user.Profile.IsHostApproved = false;
            user.Profile.UpdatedAt      = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(ct);
    }
}
