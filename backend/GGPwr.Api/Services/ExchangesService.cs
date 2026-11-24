using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class ExchangeService(AppDbContext db)
{

    private Task<bool> HasCollisionAsync(int userId, ClassGroup newGroup, int ignoreGroupId) =>

        db.Enrollments.AnyAsync(e => e.UserId == userId && e.ClassGroupId != ignoreGroupId && e.ClassGroup.DayOfWeek == newGroup.DayOfWeek && e.ClassGroup.StartTime < newGroup.EndTime && e.ClassGroup.EndTime > newGroup.StartTime && (e.ClassGroup.WeekParity == Parity.All || newGroup.WeekParity == Parity.All || e.ClassGroup.WeekParity == newGroup.WeekParity));

    public async Task<Result<ExchangeDTO>> ProposeAsync(int userId, CreateExchangeDTO dto)
    {
        var post = await db.Posts.Include(p => p.TargetGroups).Include(p => p.OfferedGroup).FirstOrDefaultAsync(p => p.Id == dto.PostId);
        if (post is null) return Result<ExchangeDTO>.Fail("Post doesn't exist", 404);
        if (!post.IsActive || DateTime.UtcNow > post.ExpiresAt) return Result<ExchangeDTO>.Fail("Post is inactive or expired", 404);
        if (post.Status != PostStatus.Active) return Result<ExchangeDTO>.Fail("Post isn't active", 409);
        if (post.AuthorId == userId) return Result<ExchangeDTO>.Fail("You can't respond to your own posts", 400);
        if (!post.TargetGroups.Any(t => t.ClassGroupId == dto.ResponderGroupId)) return Result<ExchangeDTO>.Fail("Author doesn't want this group", 400);
        var isEnrolled = await db.Enrollments.AnyAsync(e => e.UserId == userId && e.ClassGroupId == dto.ResponderGroupId);
        if (!isEnrolled) return Result<ExchangeDTO>.Fail("You can only offer a group you are enrolled in", 403);
        var open = new[] { ExchangeStatus.Proposed, ExchangeStatus.Accepted };
        if (await db.Exchanges.AnyAsync(x => x.PostId == post.Id && open.Contains(x.Status))) return Result<ExchangeDTO>.Fail("Someone has already proposed an exchange for this post", 409);
        if (await db.Exchanges.AnyAsync(x => x.ResponderId == userId && x.ResponderGroupId == dto.ResponderGroupId && open.Contains(x.Status))) return Result<ExchangeDTO>.Fail("You already offered this group in another exchange", 409);
        if (!dto.ConfirmCollision && await HasCollisionAsync(userId, post.OfferedGroup, dto.ResponderGroupId)) return Result<ExchangeDTO>.Fail("collision", 409);
        var exchange = new Exchange
        {
            PostId = post.Id,
            ResponderId = userId,
            ResponderGroupId = dto.ResponderGroupId,
            Status = ExchangeStatus.Proposed,
            DecisionDeadline = DateTime.UtcNow.AddHours(48)
        };
        db.Exchanges.Add(exchange);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Result<ExchangeDTO>.Fail("Someone has already proposed an exchange for this post", 409);
        }
        var result = await ToDto(db.Exchanges.Where(x => x.Id == exchange.Id)).FirstAsync();
        return Result<ExchangeDTO>.Ok(result);
    }
    private static IQueryable<ExchangeDTO> ToDto(IQueryable<Exchange> q) =>
    q.Select(x => new ExchangeDTO(
        x.Id,
        x.PostId,
        x.Status.ToString(),
        new Course_DTO(
            x.Post.OfferedGroup.Course.Code,
            x.Post.OfferedGroup.Course.Name),
        new PersonDTO(
            x.Post.AuthorId,
            x.Post.Author.FirstName + " " + x.Post.Author.LastName),
        new GroupDTO(
            x.Post.OfferedGroup.Id,
            x.Post.OfferedGroup.ClassType.ToString(),
            x.Post.OfferedGroup.GroupNumber,
            x.Post.OfferedGroup.DayOfWeek,
            x.Post.OfferedGroup.StartTime,
            x.Post.OfferedGroup.EndTime,
            x.Post.OfferedGroup.WeekParity.ToString(),
            x.Post.OfferedGroup.Room ?? "",
            x.Post.OfferedGroup.LecturerName ?? ""),
        new PersonDTO(
            x.ResponderId,
            x.Responder.FirstName + " " + x.Responder.LastName),
        new GroupDTO(
            x.ResponderGroup.Id,
            x.ResponderGroup.ClassType.ToString(),
            x.ResponderGroup.GroupNumber,
            x.ResponderGroup.DayOfWeek,
            x.ResponderGroup.StartTime,
            x.ResponderGroup.EndTime,
            x.ResponderGroup.WeekParity.ToString(),
            x.ResponderGroup.Room,
            x.ResponderGroup.LecturerName),
        x.DecisionDeadline,
        x.AcceptedAt,
        x.CompletedAt,
        x.CreatedAt));
    public async Task<Result<ExchangeDTO>> acceptAsync(int exchangeId, int userId, bool confirmCollision)
    {
        var now = DateTime.UtcNow;
        var exchange = await db.Exchanges
    .Include(x => x.Post)
    .Include(x => x.ResponderGroup)
    .FirstOrDefaultAsync(x => x.Id == exchangeId && x.Post.AuthorId == userId);
        if (exchange is null) return Result<ExchangeDTO>.Fail("Exchange not found", 404);
        if (exchange.Status != ExchangeStatus.Proposed) return Result<ExchangeDTO>.Fail("This exchange is no longer pending", 409);
        if (exchange.DecisionDeadline <= now) return Result<ExchangeDTO>.Fail("Exchange expired", 409);
        if (!exchange.Post.IsActive || exchange.Post.Status != PostStatus.Active || exchange.Post.ExpiresAt <= now) return Result<ExchangeDTO>.Fail("This post isn't active anymore", 409);
        var isEnrolled1 = await db.Enrollments.AnyAsync(e => e.UserId == userId && e.ClassGroupId == exchange.Post.OfferedGroupId);
        var isEnrolled2 = await db.Enrollments.AnyAsync(e => e.UserId == exchange.ResponderId && e.ClassGroupId == exchange.ResponderGroupId);
        if (!isEnrolled1 || !isEnrolled2) return Result<ExchangeDTO>.Fail("You or Responder doesn't have offered group anymore", 409);
        if (!confirmCollision && await HasCollisionAsync(userId, exchange.ResponderGroup, exchange.Post.OfferedGroupId)) return Result<ExchangeDTO>.Fail("collision", 409);

        exchange.Status = ExchangeStatus.Accepted;
        exchange.AcceptedAt = now;
        exchange.UpdatedAt = now;
        exchange.Post.Status = PostStatus.Reserved;
        exchange.Post.UpdatedAt = now;
        await db.SaveChangesAsync();

        var result = await ToDto(db.Exchanges.Where(x => x.Id == exchange.Id)).FirstAsync();
        return Result<ExchangeDTO>.Ok(result);
    }
    public async Task<Result<ExchangeDTO>> rejectAsync(int exchangeId, int userId)
    {
        var now = DateTime.UtcNow;
        var exchange = await db.Exchanges.FirstOrDefaultAsync(e => e.Id == exchangeId && e.Post.AuthorId == userId);
        if (exchange is null) return Result<ExchangeDTO>.Fail("Exchange not found", 404);
        if (exchange.Status != ExchangeStatus.Proposed) return Result<ExchangeDTO>.Fail("This exchange is no longer pending", 409);
        exchange.Status = ExchangeStatus.Rejected;
        exchange.UpdatedAt = now;
        await db.SaveChangesAsync();
        var result = await ToDto(db.Exchanges.Where(x => x.Id == exchangeId)).FirstAsync();
        return Result<ExchangeDTO>.Ok(result);
    }
    public async Task<Result<ExchangeDTO>> cancelAsync(int exchangeId, int userId)
    {
        var now = DateTime.UtcNow;
        var exchange = await db.Exchanges.Include(e => e.Post).FirstOrDefaultAsync(e => e.Id == exchangeId && (userId == e.Post.AuthorId || userId == e.ResponderId));
        if (exchange is null) return Result<ExchangeDTO>.Fail("Exchange not found", 404);
        if (exchange.Status == ExchangeStatus.Proposed && userId == exchange.Post.AuthorId) return Result<ExchangeDTO>.Fail("You can't cancel proposed exchange, just reject it", 409);
        if (exchange.Status != ExchangeStatus.Accepted && exchange.Status != ExchangeStatus.Proposed) return Result<ExchangeDTO>.Fail("This exchange can't be canceled anymore", 409);
        if (exchange.Status == ExchangeStatus.Accepted)
        {
            exchange.Post.Status = PostStatus.Active;
            exchange.Post.UpdatedAt = now;
        }
        exchange.Status = ExchangeStatus.Cancelled;
        exchange.UpdatedAt = now;

        await db.SaveChangesAsync();
        var result = await ToDto(db.Exchanges.Where(x => x.Id == exchangeId)).FirstAsync();
        return Result<ExchangeDTO>.Ok(result);
    }
    public async Task<Result<List<ExchangeDTO>>> getMineAsync(int userId)
    {
        var list = await ToDto(db.Exchanges.Where(e => e.Post.AuthorId == userId || e.ResponderId == userId).OrderBy(e => e.Status == ExchangeStatus.Proposed || e.Status == ExchangeStatus.Accepted ? 0 : 1).ThenByDescending(e => e.CreatedAt)).ToListAsync();
        return Result<List<ExchangeDTO>>.Ok(list);
    }
    public async Task<Result<ExchangeDTO>> completeAsync(int exchangeId, int userId)
    {
        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT Id FROM exchanges WHERE Id={exchangeId} FOR UPDATE");
        var exchange = await db.Exchanges.Include(e => e.Post).FirstOrDefaultAsync(e => e.Id == exchangeId && (userId == e.Post.AuthorId || userId == e.ResponderId));
        if (exchange is null) return Result<ExchangeDTO>.Fail("Exchange not found", 404);
        if (exchange.Status != ExchangeStatus.Accepted) return Result<ExchangeDTO>.Fail("Exchange isn't accepted by both sides", 409);
        var authorEnr = await db.Enrollments.FirstOrDefaultAsync(e =>
    e.UserId == exchange.Post.AuthorId && e.ClassGroupId == exchange.Post.OfferedGroupId);
        var responderEnr = await db.Enrollments.FirstOrDefaultAsync(e =>
            e.UserId == exchange.ResponderId && e.ClassGroupId == exchange.ResponderGroupId);
        if (authorEnr is null) return Result<ExchangeDTO>.Fail("Author's enrollment doesn't exist anymore", 409);
        if (responderEnr is null) return Result<ExchangeDTO>.Fail("Responder's enrollment doesn't exist anymore", 409);
        authorEnr.ClassGroupId = exchange.ResponderGroupId;
        responderEnr.ClassGroupId = exchange.Post.OfferedGroupId;
        authorEnr.UpdatedAt = now;
        responderEnr.UpdatedAt = now;
        exchange.Status = ExchangeStatus.Completed;
        exchange.CompletedAt = now;
        exchange.UpdatedAt = now;
        exchange.Post.Status = PostStatus.Completed;
        exchange.Post.UpdatedAt = now;
        var open = new[] { ExchangeStatus.Accepted, ExchangeStatus.Proposed };
        await db.Exchanges.Where(e => e.Id != exchangeId && open.Contains(e.Status) && ((e.ResponderId == exchange.Post.AuthorId && e.ResponderGroupId == exchange.Post.OfferedGroupId) || (e.ResponderId == exchange.ResponderId && e.ResponderGroupId == exchange.ResponderGroupId))).ExecuteUpdateAsync(s => s.SetProperty(e => e.Status, ExchangeStatus.Cancelled).SetProperty(e => e.UpdatedAt, now));
        var deadPostIds = await db.Posts
        .Where(p => p.AuthorId == exchange.ResponderId &&
                    p.OfferedGroupId == exchange.ResponderGroupId &&
                    p.IsActive && p.Status == PostStatus.Active)
        .Select(p => p.Id)
        .ToListAsync();
        await db.Posts
        .Where(p => deadPostIds.Contains(p.Id))
        .ExecuteUpdateAsync(s => s
            .SetProperty(p => p.IsActive, false)
            .SetProperty(p => p.UpdatedAt, now));
        await db.Exchanges
    .Where(x => deadPostIds.Contains(x.PostId) && x.Status == ExchangeStatus.Proposed)
    .ExecuteUpdateAsync(s => s
        .SetProperty(x => x.Status, ExchangeStatus.Cancelled)
        .SetProperty(x => x.UpdatedAt, now));
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        var result = await ToDto(db.Exchanges.Where(x => x.Id == exchangeId)).FirstAsync();
        return Result<ExchangeDTO>.Ok(result);
    }
    public async Task<Result<ExchangeRequestDTO>> requestAsync(int exchangeId, int userId)
    {
        var exchange = await db.Exchanges.Where(e => e.Id == exchangeId && (userId == e.Post.AuthorId || e.ResponderId == userId)).Select(e => new { e.Status }).FirstOrDefaultAsync();
        if (exchange is null) return Result<ExchangeRequestDTO>.Fail("Exchange not found", 404);
        if (exchange.Status != ExchangeStatus.Completed && exchange.Status != ExchangeStatus.Accepted) return Result<ExchangeRequestDTO>.Fail("You can't have that", 409);
        var info = await db.Exchanges
    .Where(x => x.Id == exchangeId)
    .Select(x => new ExchangeRequestDTO(
        x.Id,
        x.Status.ToString(),
        new Course_DTO(
            x.Post.OfferedGroup.Course.Code,
            x.Post.OfferedGroup.Course.Name),
        new StudentDTO(
            x.Post.Author.FirstName,
            x.Post.Author.LastName,
            x.Post.Author.Email,
            x.Post.Author.StudentNumber),
        new GroupDTO(
            x.Post.OfferedGroup.Id,
            x.Post.OfferedGroup.ClassType.ToString(),
            x.Post.OfferedGroup.GroupNumber,
            x.Post.OfferedGroup.DayOfWeek,
            x.Post.OfferedGroup.StartTime,
            x.Post.OfferedGroup.EndTime,
            x.Post.OfferedGroup.WeekParity.ToString(),
            x.Post.OfferedGroup.Room,
            x.Post.OfferedGroup.LecturerName),
        x.Post.OfferedGroup.LecturerEmail,
        new StudentDTO(
            x.Responder.FirstName,
            x.Responder.LastName,
            x.Responder.Email,
            x.Responder.StudentNumber),
        new GroupDTO(
            x.ResponderGroup.Id,
            x.ResponderGroup.ClassType.ToString(),
            x.ResponderGroup.GroupNumber,
            x.ResponderGroup.DayOfWeek,
            x.ResponderGroup.StartTime,
            x.ResponderGroup.EndTime,
            x.ResponderGroup.WeekParity.ToString(),
            x.ResponderGroup.Room,
            x.ResponderGroup.LecturerName),
        x.ResponderGroup.LecturerEmail,
        x.AcceptedAt))
    .FirstAsync();
        return Result<ExchangeRequestDTO>.Ok(info);
    }
}

