using Connect.Core.Models.Onboarding;

namespace Connect.Core.Interfaces;

public interface IOnboardingService
{
    Task CompleteOnboardingAsync(int userId, CompleteOnboardingRequest request, CancellationToken ct = default);
    Task UploadPhotoAsync(int userId, Stream fileStream, string contentType, bool isProfilePhoto, CancellationToken ct = default);
    Task DeletePhotoAsync(int userId, int photoId, CancellationToken ct = default);
    Task ApplyForHostAsync(int userId, ApplyForHostRequest request, CancellationToken ct = default);
    Task UploadIdDocumentAsync(int userId, Stream fileStream, string contentType, CancellationToken ct = default);
}
