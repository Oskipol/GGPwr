public record MessageDTO(int Id, int PostId, int SenderId, int ReceiverId, string Content, DateTime CreatedAt, DateTime UpdatedAt);
public record SendMessageDTO(int PostId, int? ReceiverId, [Required, MaxLength(2000)] string Content);
