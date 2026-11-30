using System.ComponentModel.DataAnnotations;

public record AdminUserDTO(
    int Id, string Email, string FirstName, string LastName, string StudentNumber,
    string Role, bool IsActive, DateTime? EmailVerifiedAt, DateTime CreatedAt);

public record AdminUserFilterDTO(
    string? Search,
    [Range(1, int.MaxValue)] int Page = 1,
    [Range(1, 100)] int PageSize = 20);

public record ChangeRoleDTO([Required] string Role);