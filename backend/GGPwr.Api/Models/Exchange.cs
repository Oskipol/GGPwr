public class Exchange
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;
    public int ResponderId { get; set; }
    public User Responder { get; set; } = null!;
    public int ResponderGroupId { get; set; }
    public ClassGroup ResponderGroup { get; set; } = null!;
    public ExchangeStatus Status { get; set; } = ExchangeStatus.Proposed;
    public DateTime DecisionDeadline { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
public enum ExchangeStatus { Proposed, Accepted, Rejected, Cancelled, Expired, Completed }