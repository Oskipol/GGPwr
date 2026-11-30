using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class AdminService(AppDbContext db)
{
    private static readonly ExchangeStatus[] Open = [ExchangeStatus.Proposed, ExchangeStatus.Accepted];

    public async Task<Result<PagedDTO<AdminUserDTO>>> GetUsersAsync(AdminUserFilterDTO f)
    {
        var q = db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var s = $"%{f.Search.Trim()}%";
            q = q.Where(u =>
                EF.Functions.ILike(u.Email, s) ||
                EF.Functions.ILike(u.FirstName, s) ||
                EF.Functions.ILike(u.LastName, s));
        }

        var total = await q.CountAsync();
        var items = await q
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
            .Skip((f.Page - 1) * f.PageSize)
            .Take(f.PageSize)
            .Select(u => new AdminUserDTO(
                u.Id, u.Email, u.FirstName, u.LastName, u.StudentNumber,
                u.Role.ToString(), u.IsActive, u.EmailVerifiedAt, u.CreatedAt))
            .ToListAsync();

        return Result<PagedDTO<AdminUserDTO>>.Ok(new PagedDTO<AdminUserDTO>(items, total, f.Page, f.PageSize));
    }

    public async Task<Result> BanAsync(int adminId, bool actorIsAdmin, int userId)
    {
        if (adminId == userId) return Result.Fail("You can't ban yourself", 400);

        var user = await db.Users.FindAsync(userId);
        if (user is null) return Result.Fail("User not found", 404);
        if (user.Role == UserRole.Admin) return Result.Fail("Admins can't be banned", 403);
        if (user.Role == UserRole.Moderator && !actorIsAdmin)
            return Result.Fail("Only an admin can ban a moderator", 403);
        if (!user.IsActive) return Result.Fail("User is already banned", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();

        var postIds = await db.Posts
            .Where(p => p.AuthorId == userId && p.IsActive &&
                        (p.Status == PostStatus.Active || p.Status == PostStatus.Reserved))
            .Select(p => p.Id)
            .ToListAsync();

        await db.Exchanges
            .Where(x => postIds.Contains(x.PostId) && Open.Contains(x.Status))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, ExchangeStatus.Cancelled)
                .SetProperty(x => x.UpdatedAt, now));

        await db.Posts
            .Where(p => postIds.Contains(p.Id))
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsActive, false)
                .SetProperty(p => p.UpdatedAt, now));

        var reservedPostIds = await db.Exchanges
            .Where(x => x.ResponderId == userId && x.Status == ExchangeStatus.Accepted)
            .Select(x => x.PostId)
            .ToListAsync();

        await db.Exchanges
            .Where(x => x.ResponderId == userId && Open.Contains(x.Status))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, ExchangeStatus.Cancelled)
                .SetProperty(x => x.UpdatedAt, now));

        await db.Posts
            .Where(p => reservedPostIds.Contains(p.Id) && p.Status == PostStatus.Reserved)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.Status, PostStatus.Active)
                .SetProperty(p => p.UpdatedAt, now));

        user.IsActive = false;
        user.UpdatedAt = now;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Result.Ok();
    }

    public async Task<Result> UnbanAsync(int userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null) return Result.Fail("User not found", 404);
        if (user.IsActive) return Result.Fail("User is not banned", 409);

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result> ChangeRoleAsync(int adminId, int userId, ChangeRoleDTO dto)
    {
        if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
            return Result.Fail("Unknown role", 400);
        if (adminId == userId)
            return Result.Fail("You can't change your own role", 400);

        var user = await db.Users.FindAsync(userId);
        if (user is null) return Result.Fail("User not found", 404);

        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Result.Ok();
    }

    public async Task<Result> DeletePostAsync(int postId)
    {
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == postId && p.IsActive);
        if (post is null) return Result.Fail("Post not found", 404);

        var now = DateTime.UtcNow;
        await db.Exchanges
            .Where(x => x.PostId == postId && Open.Contains(x.Status))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, ExchangeStatus.Cancelled)
                .SetProperty(x => x.UpdatedAt, now));

        post.IsActive = false;
        post.UpdatedAt = now;
        await db.SaveChangesAsync();
        return Result.Ok();
    }
}