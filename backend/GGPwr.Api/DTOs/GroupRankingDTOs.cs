using System.ComponentModel.DataAnnotations.Schema;

public class GroupRankingRow
{
    [Column("class_type")] public string ClassType { get; set; } = "";
    [Column("group_number")] public int GroupNumber { get; set; }
    [Column("day_of_week")] public int DayOfWeek { get; set; }
    [Column("start_time")] public TimeOnly StartTime { get; set; }
    [Column("leaving")] public long Leaving { get; set; }
    [Column("place")] public long Place { get; set; }
}

public record GroupRankingDTO(string ClassType, int GroupNumber, int DayOfWeek, TimeOnly StartTime, int Leaving, int Place);