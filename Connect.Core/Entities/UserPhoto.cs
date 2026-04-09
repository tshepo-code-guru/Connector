namespace Connect.Core.Entities;

public class UserPhoto
{
    public int UserPhotoId { get; set; }
    public int UserId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public byte SortOrder { get; set; } = 1;
    public bool IsProfilePhoto { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime UploadedAt { get; set; }

    public User User { get; set; } = null!;
}
