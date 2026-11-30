using System.ComponentModel.DataAnnotations;
public record MessageDTO(int Id, int PostId, int SenderId, int ReceiverId, string Content, DateTime CreatedAt, DateTime? UpdatedAt);
public record SendMessageDTO(int PostId, int? ReceiverId, [Required, MaxLength(2000)] string Content);

public record MarkReadDTO([Range(1, int.MaxValue)] int PostId, int? OtherUserId);

public record ConversationDTO(
    int PostId,
    string CourseCode,
    string CourseName,
    string ClassType,
    int GroupNumber,
    bool IAmAuthor,
    PersonDTO Other,
    string LastMessage,
    DateTime LastMessageAt,
    bool LastFromMe,
    int UnreadCount);