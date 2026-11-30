using System.Globalization;
using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class CoursesService(
    AppDbContext db,
    UsosClient usos
)
{
    public async Task<Result<List<CourseDTO>>> GetCourseAsync(string nazwa)
    {
        var courses = await db.Courses.Where(c => c.IsActive == true && (EF.Functions.ILike(c.Name, $"%{nazwa}%") || EF.Functions.ILike(c.Code, $"%{nazwa}%"))).OrderBy(c => c.Name).Take(10).Select(c => new CourseDTO(c.Id, c.Code, c.Name, c.Faculty, c.Term)).ToListAsync();
        return Result<List<CourseDTO>>.Ok(courses);
    }

    public async Task<Result<List<GroupDTO>>> GetGroupsAsync(int Id)
    {
        var groups = await db.ClassGroups.Where(g => g.IsActive == true && g.CourseId == Id).OrderBy(g => g.ClassType).ThenBy(g => g.GroupNumber).Select(g => new GroupDTO(g.Id, g.ClassType.ToString(), g.GroupNumber, g.DayOfWeek, g.StartTime, g.EndTime, g.WeekParity.ToString(), g.Room ?? "", g.LecturerName ?? "")).ToListAsync();
        return Result<List<GroupDTO>>.Ok(groups);
    }

    public async Task<Result<CourseDTO>> ImportCourseAsync(string usosId)
    {
        var code = usosId.Trim().ToUpper();
        try
        {
            var term = await usos.GetCurrentTermAsync();
            if (term is null) return Result<CourseDTO>.Fail("Can't determine current term", 503);

            var existing = await db.Courses.FirstOrDefaultAsync(c => c.Code == code && c.Term == term.Id);
            if (existing is not null) return Result<CourseDTO>.Ok(ToDto(existing));

            var zapytanie = await usos.GetCourseAsync(code);
            if (zapytanie is null || !zapytanie.IsCurrentlyConducted || !zapytanie.Terms.Any(t => t.Id == term.Id))
                return Result<CourseDTO>.Fail("Course is not conducted this term", 404);

            var course = new Course
            {
                Code = zapytanie.Id,
                Name = zapytanie.Name.Pl,
                Faculty = zapytanie.FacId,
                Term = term.Id,
            };

            var week1 = MondayOf(term.StartDate);
            var weeks = Enumerable.Range(2, 4).Select(i => week1.AddDays(7 * i)).ToList();
            var activities = new List<UsosActivity>();
            foreach (var monday in weeks)
                activities.AddRange(await usos.GetActivitiesAsync(code, term.Id, monday));

            var added = new HashSet<(ClassType, int)>();
            foreach (var unitId in await usos.GetUnitIdsAsync(code, term.Id))
            {
                var unit = await usos.GetUnitAsync(unitId);
                if (unit is null || !Enum.TryParse<ClassType>(unit.ClasstypeId, true, out var classType)) continue;

                foreach (var group in unit.Groups)
                {
                    if (!added.Add((classType, group.GroupNumber))) continue;

                    var slot = FindSlot(activities.Where(a => a.UnitId == unitId && a.GroupNumber == group.GroupNumber), week1);
                    if (slot is null) continue;

                    course.ClassGroups.Add(new ClassGroup
                    {
                        ClassType = classType,
                        UsosUnitId = unitId,
                        GroupNumber = group.GroupNumber,
                        DayOfWeek = slot.Day,
                        StartTime = slot.Start,
                        EndTime = slot.End,
                        WeekParity = slot.Parity,
                        Room = slot.Room,
                        LecturerName = group.Lecturers is { Count: > 0 } l
                            ? string.Join(", ", l.Select(x => $"{x.FirstName} {x.LastName}"))
                            : null,
                    });
                }
            }

            if (course.ClassGroups.Count == 0)
                return Result<CourseDTO>.Fail("No class groups found in USOS", 404);

            db.Courses.Add(course);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                db.ChangeTracker.Clear();
                var other = await db.Courses.FirstOrDefaultAsync(c => c.Code == code && c.Term == term.Id);
                if (other is null) throw;
                return Result<CourseDTO>.Ok(ToDto(other));
            }
            return Result<CourseDTO>.Ok(ToDto(course));
        }
        catch (HttpRequestException ex) when ((int?)ex.StatusCode is 400 or 404)
        {
            return Result<CourseDTO>.Fail("Course not found in USOS", 404);
        }
        catch (HttpRequestException)
        {
            return Result<CourseDTO>.Fail("USOS is unavailable, try again later", 502);
        }
    }

    private static CourseDTO ToDto(Course c) => new(c.Id, c.Code, c.Name, c.Faculty, c.Term);


    internal record Slot(int Day, TimeOnly Start, TimeOnly End, Parity Parity, string? Room);

    internal static DateOnly MondayOf(DateOnly d) => d.AddDays(-(((int)d.DayOfWeek + 6) % 7));

    internal static Slot? FindSlot(IEnumerable<UsosActivity> acts, DateOnly week1)
    {
        var list = acts.Select(a => new
        {
            Start = DateTime.ParseExact(a.StartTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            End = DateTime.ParseExact(a.EndTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            a.RoomNumber,
            a.BuildingId,
        }).ToList();
        if (list.Count == 0) return null;

        var best = list
            .GroupBy(x => (x.Start.DayOfWeek, Start: TimeOnly.FromDateTime(x.Start), End: TimeOnly.FromDateTime(x.End)))
            .OrderByDescending(g => g.Count())
            .First();

        var weekNumbers = best
            .Select(x => (MondayOf(DateOnly.FromDateTime(x.Start)).DayNumber - week1.DayNumber) / 7 + 1)
            .Distinct()
            .ToList();

        var parity =
            weekNumbers.Count >= 3 ? Parity.All :
            weekNumbers.All(w => w % 2 == 1) ? Parity.Odd :
            weekNumbers.All(w => w % 2 == 0) ? Parity.Even :
            Parity.All;

        var first = best.First();
        var room = (first.BuildingId, first.RoomNumber) switch
        {
            (not null, not null) => $"{first.BuildingId}/{first.RoomNumber}",
            (null, not null) => first.RoomNumber,
            (not null, null) => first.BuildingId,
            _ => null,
        };

        var day = best.Key.DayOfWeek == System.DayOfWeek.Sunday ? 7 : (int)best.Key.DayOfWeek;
        return new Slot(day, best.Key.Start, best.Key.End, parity, room);
    }
    public async Task<Result<List<GroupRankingDTO>>> GetRankingAsync(int courseId)
    {
        if (!await db.Courses.AnyAsync(c => c.Id == courseId && c.IsActive))
            return Result<List<GroupRankingDTO>>.Fail("Course not found", 404);

        var rows = await db.Database.SqlQuery<GroupRankingRow>($"""
        SELECT g.class_type,
               g.group_number,
               g.day_of_week,
               g.start_time,
               COUNT(*) AS leaving,
               RANK() OVER (PARTITION BY g.class_type ORDER BY COUNT(*) DESC) AS place
        FROM posts p
        JOIN class_groups g ON g.id = p.offered_group_id
        WHERE g.course_id = {courseId}
          AND p.is_active
          AND p.status = 'Active'
          AND p.expires_at > now()
        GROUP BY g.id, g.class_type, g.group_number, g.day_of_week, g.start_time
        ORDER BY g.class_type, place, g.group_number
        """).ToListAsync();

        var result = rows
            .Select(r => new GroupRankingDTO(r.ClassType, r.GroupNumber, r.DayOfWeek, r.StartTime, (int)r.Leaving, (int)r.Place))
            .ToList();

        return Result<List<GroupRankingDTO>>.Ok(result);
    }
}