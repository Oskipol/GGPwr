public class ClassGroup
{
    public int Id { set; get; }
    public int CourseId { set; get; }
    public Course Course { get; set; } = null!;
    public ClassType ClassType { get; set; }
    public int? UsosUnitId { get; set; }
    public int GroupNumber { get; set; }
    public int DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public Parity WeekParity { get; set; } = Parity.All;
    public string? Room { get; set; }
    public string? LecturerName { get; set; }
    public string? LecturerEmail { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
public enum Parity { All, Odd, Even }
public enum ClassType { W, C, L, P, S }