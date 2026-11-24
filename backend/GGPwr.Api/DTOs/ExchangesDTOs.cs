using System.ComponentModel.DataAnnotations;

public record CreateExchangeDTO([Range(1, int.MaxValue)] int PostId, [Range(1, int.MaxValue)] int ResponderGroupId, bool ConfirmCollision = false);
public record ExchangeDTO(int Id, int PostId, string Status, Course_DTO Course, PersonDTO Author, GroupDTO AuthorGroup, PersonDTO Responder, GroupDTO ResponderGroup, DateTime DecisionDeadline, DateTime? AcceptedAt, DateTime? CompletedAt, DateTime CreatedAt);

public record Course_DTO(string Code, string Name);
public record PersonDTO(int id, string name);
public record StudentDTO(string FirstName, string LastName, string Email, string StudentNumber);
public record ExchangeRequestDTO(int ExchangeId, string Status, Course_DTO Course, StudentDTO Author, GroupDTO AuthorGroup, string? AuthorGroupLecturerEmail, StudentDTO Responder, GroupDTO ResponderGroup, string? ResponderGroupLecturerEmail, DateTime? AcceptedAt);