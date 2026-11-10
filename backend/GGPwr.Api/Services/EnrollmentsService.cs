using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class EnrollmentsService(AppDbContext db)
{
    private static IQueryable<EnrollmentDTO> ToDto(IQueryable<Enrollment> q) =>
    q.Select(e => new EnrollmentDTO(
        e.Id,
        e.ClassGroupId,
        e.ClassGroup.Course.Code,
        e.ClassGroup.Course.Name,
        e.ClassGroup.ClassType.ToString(),
        e.ClassGroup.GroupNumber,
        e.ClassGroup.DayOfWeek,
        e.ClassGroup.StartTime,
        e.ClassGroup.EndTime,
        e.ClassGroup.WeekParity.ToString(),
        e.ClassGroup.Room,
        e.ClassGroup.LecturerName));
    public async Task<Result<List<EnrollmentDTO>>> GetMineAsync(int userId)
    {
        var list = await ToDto(db.Enrollments
                .Where(e => e.UserId == userId)
                .OrderBy(e => e.ClassGroup.DayOfWeek)
                .ThenBy(e => e.ClassGroup.StartTime))
            .ToListAsync();
        return Result<List<EnrollmentDTO>>.Ok(list);
    }
    public async Task<Result<EnrollmentDTO>> CreateAsync(int userId, CreateEnrollmentDTO dto)
    {
        var group = await db.ClassGroups
            .Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.Id == dto.ClassGroupId);
        if (group is null || !group.IsActive || !group.Course.IsActive)
            return Result<EnrollmentDTO>.Fail("Class group not found", 404);

        var sameSlot = await db.Enrollments
            .Where(e => e.UserId == userId
                     && e.ClassGroup.CourseId == group.CourseId
                     && e.ClassGroup.ClassType == group.ClassType)
            .Select(e => new { e.ClassGroupId, e.ClassGroup.GroupNumber })
            .FirstOrDefaultAsync();
        if (sameSlot is not null)
            return sameSlot.ClassGroupId == group.Id
                ? Result<EnrollmentDTO>.Fail("You are already in this group", 409)
                : Result<EnrollmentDTO>.Fail($"You are already in group {sameSlot.GroupNumber} of this course and class type. Remove it first", 409);

        var enrollment = new Enrollment
        {
            UserId = userId,
            ClassGroupId = group.Id,
            Source = EnrollmentSource.Manual,
        };
        db.Enrollments.Add(enrollment);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Result<EnrollmentDTO>.Fail("You are already in this group", 409);
        }

        var result = await ToDto(db.Enrollments.Where(e => e.Id == enrollment.Id)).FirstAsync();
        return Result<EnrollmentDTO>.Ok(result);
    }
    public async Task<Result> DeleteAsync(int userId, int enrollmentId)
    {
        var enrollment = await db.Enrollments
            .FirstOrDefaultAsync(e => e.Id == enrollmentId && e.UserId == userId);
        if (enrollment is null)
            return Result.Fail("Enrollment not found", 404);

        var usedInPost = await db.Posts.AnyAsync(p =>
            p.AuthorId == userId &&
            p.OfferedGroupId == enrollment.ClassGroupId &&
            p.IsActive &&
            (p.Status == PostStatus.Active || p.Status == PostStatus.Reserved));
        if (usedInPost)
            return Result.Fail("You have an active post for this group. Delete it first", 409);

        var usedInExchange = await db.Exchanges.AnyAsync(x =>
            x.ResponderId == userId &&
            x.ResponderGroupId == enrollment.ClassGroupId &&
            (x.Status == ExchangeStatus.Proposed || x.Status == ExchangeStatus.Accepted));
        if (usedInExchange)
            return Result.Fail("You offered this group in an exchange. Cancel it first", 409);

        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync();
        return Result.Ok();
    }
}