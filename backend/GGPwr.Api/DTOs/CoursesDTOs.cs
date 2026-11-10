using System.ComponentModel.DataAnnotations;

public record ImportCourseDTO([Required, MaxLength(40)] string Code);
public record CourseDTO(int Id, string Code, string Name, string Faculty, string Term);
public record GroupDTO(int Id, string ClassType, int GroupNumber, int DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, string WeekParity, string? Room, string? LecturerName);
