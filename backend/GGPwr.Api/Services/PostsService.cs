using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class PostsService(AppDbContext db)
{
    private const int MaxActivePosts = 3;
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(14);

    public async Task<Result<PostDTO>> CreateAsync(int userId, CreatePostDTO dto)
    {
        var targetIds = dto.TargetGroupIds.Distinct().ToList();
        if (targetIds.Contains(dto.OfferedGroupId))
            return Result<PostDTO>.Fail("You can't swap a group for itself", 400);

        var offered = await db.ClassGroups
            .Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.Id == dto.OfferedGroupId);
        if (offered is null || !offered.IsActive || !offered.Course.IsActive)
            return Result<PostDTO>.Fail("Offered group not found", 404);

        var isEnrolled = await db.Enrollments
            .AnyAsync(e => e.UserId == userId && e.ClassGroupId == offered.Id);
        if (!isEnrolled)
            return Result<PostDTO>.Fail("You can only offer a group you are enrolled in", 403);

        var validTargets = await db.ClassGroups.CountAsync(g =>
            targetIds.Contains(g.Id) &&
            g.IsActive &&
            g.CourseId == offered.CourseId &&
            g.ClassType == offered.ClassType);
        if (validTargets != targetIds.Count)
            return Result<PostDTO>.Fail("Target groups must be active groups of the same course and class type", 400);

        await using var tx = await db.Database.BeginTransactionAsync();

        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT id FROM users WHERE id = {userId} FOR UPDATE");

        var openPosts = db.Posts.Where(p =>
            p.AuthorId == userId && p.IsActive &&
            (p.Status == PostStatus.Active || p.Status == PostStatus.Reserved));

        if (await openPosts.CountAsync() >= MaxActivePosts)
            return Result<PostDTO>.Fail($"You can have at most {MaxActivePosts} active posts", 409);

        if (await openPosts.AnyAsync(p => p.OfferedGroupId == offered.Id))
            return Result<PostDTO>.Fail("You already have an active post for this group", 409);

        var post = new Post
        {
            AuthorId = userId,
            OfferedGroupId = offered.Id,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Status = PostStatus.Active,
            ExpiresAt = DateTime.UtcNow.Add(Lifetime),
            TargetGroups = targetIds.Select(id => new PostTargetGroup { ClassGroupId = id }).ToList(),
        };
        db.Posts.Add(post);
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        var result = await ToDto(db.Posts.Where(p => p.Id == post.Id)).FirstAsync();
        return Result<PostDTO>.Ok(result);
    }

    private static IQueryable<PostDTO> ToDto(IQueryable<Post> q) =>
        q.Select(p => new PostDTO(
            p.Id,
            p.AuthorId,
            p.Author.FirstName + " " + p.Author.LastName,
            p.OfferedGroup.CourseId,
            p.OfferedGroup.Course.Code,
            p.OfferedGroup.Course.Name,
            new GroupDTO(
                p.OfferedGroup.Id, p.OfferedGroup.ClassType.ToString(), p.OfferedGroup.GroupNumber,
                p.OfferedGroup.DayOfWeek, p.OfferedGroup.StartTime, p.OfferedGroup.EndTime,
                p.OfferedGroup.WeekParity.ToString(), p.OfferedGroup.Room ?? "", p.OfferedGroup.LecturerName ?? ""),
            p.TargetGroups
                .OrderBy(t => t.ClassGroup.GroupNumber)
                .Select(t => new GroupDTO(
                    t.ClassGroup.Id, t.ClassGroup.ClassType.ToString(), t.ClassGroup.GroupNumber,
                    t.ClassGroup.DayOfWeek, t.ClassGroup.StartTime, t.ClassGroup.EndTime,
                    t.ClassGroup.WeekParity.ToString(), t.ClassGroup.Room ?? "", t.ClassGroup.LecturerName ?? ""))
                .ToList(),
            p.Description,
            p.Status.ToString(),
            p.ExpiresAt,
            p.CreatedAt));
    public async Task<Result<PagedDTO<PostDTO>>> GetListAsync(int userId, PostFilterDTO f)
    {
        var now = DateTime.UtcNow;
        var q = db.Posts.Where(p =>
            p.IsActive &&
            p.Status == PostStatus.Active &&
            p.ExpiresAt > now &&
            p.AuthorId != userId &&
            p.OfferedGroup.Course.IsActive);

        if (f.CourseId is not null)
            q = q.Where(p => p.OfferedGroup.CourseId == f.CourseId);

        if (!string.IsNullOrWhiteSpace(f.ClassType))
        {
            if (!Enum.TryParse<ClassType>(f.ClassType, true, out var type))
                return Result<PagedDTO<PostDTO>>.Fail("Unknown class type", 400);
            q = q.Where(p => p.OfferedGroup.ClassType == type);
        }

        if (f.Day is not null)
            q = q.Where(p => p.OfferedGroup.DayOfWeek == f.Day);

        var total = await q.CountAsync();
        var items = await ToDto(q
                .OrderByDescending(p => p.CreatedAt)
                .Skip((f.Page - 1) * f.PageSize)
                .Take(f.PageSize))
            .ToListAsync();

        return Result<PagedDTO<PostDTO>>.Ok(new PagedDTO<PostDTO>(items, total, f.Page, f.PageSize));
    }
    public async Task<Result<PostDTO>> GetByIdAsync(int postId)
    {
        var post = await ToDto(db.Posts.Where(p => p.Id == postId && p.IsActive))
            .FirstOrDefaultAsync();
        return post is null
            ? Result<PostDTO>.Fail("Post not found", 404)
            : Result<PostDTO>.Ok(post);
    }

    public async Task<Result<List<PostDTO>>> GetMineAsync(int userId)
    {
        var list = await ToDto(db.Posts
                .Where(p => p.AuthorId == userId && p.IsActive)
                .OrderBy(p => p.Status == PostStatus.Active || p.Status == PostStatus.Reserved ? 0 : 1)
                .ThenByDescending(p => p.CreatedAt))
            .ToListAsync();
        return Result<List<PostDTO>>.Ok(list);
    }
    private async Task<bool> TargetsValidAsync(ClassGroup offered, List<int> targetIds) =>
        !targetIds.Contains(offered.Id) &&
        await db.ClassGroups.CountAsync(g =>
            targetIds.Contains(g.Id) &&
            g.IsActive &&
            g.CourseId == offered.CourseId &&
            g.ClassType == offered.ClassType) == targetIds.Count;
    public async Task<Result<PostDTO>> UpdateAsync(int userId, int postId, UpdatePostDTO dto)
    {
        var post = await db.Posts
            .Include(p => p.OfferedGroup)
            .Include(p => p.TargetGroups)
            .FirstOrDefaultAsync(p => p.Id == postId && p.AuthorId == userId && p.IsActive);
        if (post is null)
            return Result<PostDTO>.Fail("Post not found", 404);

        if (post.Status != PostStatus.Active)
            return Result<PostDTO>.Fail("Only active posts can be edited", 409);

        var newIds = dto.TargetGroupIds.Distinct().ToList();
        if (!await TargetsValidAsync(post.OfferedGroup, newIds))
            return Result<PostDTO>.Fail("Target groups must be other active groups of the same course and class type", 400);

        var oldIds = post.TargetGroups.Select(t => t.ClassGroupId).ToList();
        var removedIds = oldIds.Except(newIds).ToList();

        if (removedIds.Count > 0)
        {
            var blocked = await db.Exchanges.AnyAsync(x =>
                x.PostId == post.Id &&
                x.Status == ExchangeStatus.Proposed &&
                removedIds.Contains(x.ResponderGroupId));
            if (blocked)
                return Result<PostDTO>.Fail("Someone proposed an exchange for a group you're removing. Reject it first", 409);
        }

        foreach (var t in post.TargetGroups.Where(t => removedIds.Contains(t.ClassGroupId)).ToList())
            post.TargetGroups.Remove(t);
        foreach (var id in newIds.Except(oldIds))
            post.TargetGroups.Add(new PostTargetGroup { ClassGroupId = id });

        post.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        post.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        var result = await ToDto(db.Posts.Where(p => p.Id == post.Id)).FirstAsync();
        return Result<PostDTO>.Ok(result);
    }
    public async Task<Result> DeleteAsync(int userId, int postId)
    {
        var post = await db.Posts
            .FirstOrDefaultAsync(p => p.Id == postId && p.AuthorId == userId && p.IsActive);
        if (post is null)
            return Result.Fail("Post not found", 404);

        if (post.Status == PostStatus.Reserved)
            return Result.Fail("This post has an accepted exchange. Cancel the exchange first", 409);

        var now = DateTime.UtcNow;
        var pending = await db.Exchanges
            .Where(x => x.PostId == post.Id && x.Status == ExchangeStatus.Proposed)
            .ToListAsync();
        foreach (var x in pending)
        {
            x.Status = ExchangeStatus.Cancelled;
            x.UpdatedAt = now;
        }

        post.IsActive = false;
        post.UpdatedAt = now;
        await db.SaveChangesAsync();
        return Result.Ok();
    }
    public async Task<Result<List<PostDTO>>> GetMatchesAsync(int userId, int postId)
    {
        var mine = await db.Posts
            .Where(p => p.Id == postId && p.AuthorId == userId && p.IsActive)
            .Select(p => new
            {
                p.Status,
                p.OfferedGroupId,
                TargetIds = p.TargetGroups.Select(t => t.ClassGroupId).ToList(),
            })
            .FirstOrDefaultAsync();
        if (mine is null)
            return Result<List<PostDTO>>.Fail("Post not found", 404);

        if (mine.Status != PostStatus.Active)
            return Result<List<PostDTO>>.Ok([]);

        var now = DateTime.UtcNow;
        var matches = await ToDto(db.Posts
                .Where(b =>
                    b.IsActive &&
                    b.Status == PostStatus.Active &&
                    b.ExpiresAt > now &&
                    b.AuthorId != userId &&
                    mine.TargetIds.Contains(b.OfferedGroupId) &&
                    b.TargetGroups.Any(t => t.ClassGroupId == mine.OfferedGroupId))
                .OrderBy(b => b.CreatedAt)
                .Take(20))
            .ToListAsync();

        return Result<List<PostDTO>>.Ok(matches);
    }
}