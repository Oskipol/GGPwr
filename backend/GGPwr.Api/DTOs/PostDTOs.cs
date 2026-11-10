using System.ComponentModel.DataAnnotations;

public record CreatePostDTO(
    [Range(1, int.MaxValue)] int OfferedGroupId,
    [Required, MinLength(1), MaxLength(10)] List<int> TargetGroupIds,
    [MaxLength(1000)] string? Description);

public record PostDTO(
    int Id,
    int AuthorId,
    string AuthorName,
    int CourseId,
    string CourseCode,
    string CourseName,
    GroupDTO OfferedGroup,
    List<GroupDTO> TargetGroups,
    string? Description,
    string Status,
    DateTime ExpiresAt,
    DateTime CreatedAt);
public record PostFilterDTO(
int? CourseId,
string? ClassType,
[Range(1, 7)] int? Day,
[Range(1, int.MaxValue)] int Page = 1,
[Range(1, 50)] int PageSize = 20);

public record PagedDTO<T>(List<T> Items, int Total, int Page, int PageSize);
public record UpdatePostDTO(
    [Required, MinLength(1), MaxLength(10)] List<int> TargetGroupIds,
    [MaxLength(1000)] string? Description);