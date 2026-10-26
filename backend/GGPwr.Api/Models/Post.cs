public class Post
{
    public int Id { get; set; }
    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;
    public int OfferedGroupId { get; set; }
    public ClassGroup OfferedGroup { get; set; } = null!;
    public ICollection<PostTargetGroup> TargetGroups { get; set; } = new List<PostTargetGroup>();
    public string? Description { get; set; }
    public PostStatus Status { get; set; } = PostStatus.Active;
    public DateTime ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
public enum PostStatus { Active, Reserved, Completed, Expired }