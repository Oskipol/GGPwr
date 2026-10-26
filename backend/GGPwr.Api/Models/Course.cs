public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public string Term { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public ICollection<ClassGroup> ClassGroups { get; set; } = new List<ClassGroup>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}