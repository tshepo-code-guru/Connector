namespace Connect.Core.Entities;

public class UserFollow
{
    public int UserFollowId { get; set; }
    public int FollowerId   { get; set; }   // the viewer
    public int FollowedId   { get; set; }   // the host
    public DateTime FollowedAt { get; set; }

    public User Follower { get; set; } = null!;
    public User Followed { get; set; } = null!;
}
