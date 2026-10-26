public class PostTargetGroup
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public int ClassGroupId { get; set; }
    public ClassGroup ClassGroup { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}