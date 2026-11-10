using System.ComponentModel.DataAnnotations;

public record EnrollmentDTO(
    int Id,
    int ClassGroupId,
    string CourseCode,
    string CourseName,
    string ClassType,
    int GroupNumber,
    int DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string WeekParity,
    string? Room,
    string? LecturerName);
public record CreateEnrollmentDTO([Range(1, int.MaxValue)] int ClassGroupId);