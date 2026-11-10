
public record UsosLangDict(string Pl, string En);
public record UsosTermRef(string Id);
public record UsosCourse(string Id, UsosLangDict Name, bool IsCurrentlyConducted, string FacId, string? ProfileUrl, List<UsosTermRef> Terms);
public record UsosTerm(string Id, DateOnly StartDate, DateOnly FinishDate);
public record UsosCourseEdition(List<int> CourseUnitsIds);
public record UsosLecturer(string FirstName, string LastName);
public record UsosGroup(int GroupNumber, List<UsosLecturer>? Lecturers);
public record UsosUnit(int Id, string ClasstypeId, List<UsosGroup> Groups);
public record UsosActivity(string StartTime, string EndTime, int UnitId, int GroupNumber, string? RoomNumber, string? BuildingId);