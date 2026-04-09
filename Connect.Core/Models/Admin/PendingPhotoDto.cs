namespace Connect.Core.Models.Admin;

public class PendingPhotoDto
{
    public int UserPhotoId { get; set; }
    public int UserId { get; set; }
    public string UserDisplayName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsProfilePhoto { get; set; }
    public DateTime UploadedAt { get; set; }
}
