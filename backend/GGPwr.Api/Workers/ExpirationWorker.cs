using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class ExpirationWorker(IServiceScopeFactory scopes, ILogger<ExpirationWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan UnverifiedLifetime = TimeSpan.FromDays(7);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            try
            {
                await RunOnceAsync(ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                logger.LogError(ex, "Expiration worker failed");
            }
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var expiredExchanges = await db.Exchanges
            .Where(x => x.Status == ExchangeStatus.Proposed && x.DecisionDeadline <= now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, ExchangeStatus.Expired)
                .SetProperty(x => x.UpdatedAt, now), ct);

        var expiredPostIds = await db.Posts
            .Where(p => p.IsActive && p.Status == PostStatus.Active && p.ExpiresAt <= now)
            .Select(p => p.Id)
            .ToListAsync(ct);

        if (expiredPostIds.Count > 0)
        {
            await db.Exchanges
                .Where(x => expiredPostIds.Contains(x.PostId) && x.Status == ExchangeStatus.Proposed)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Status, ExchangeStatus.Expired)
                    .SetProperty(x => x.UpdatedAt, now), ct);

            await db.Posts
                .Where(p => expiredPostIds.Contains(p.Id))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.Status, PostStatus.Expired)
                    .SetProperty(p => p.UpdatedAt, now), ct);
        }


        var limit = now - UnverifiedLifetime;
        var deletedUsers = await db.Users
            .Where(u => u.EmailVerifiedAt == null && u.CreatedAt < limit)
            .ExecuteDeleteAsync(ct);

        if (expiredExchanges + expiredPostIds.Count + deletedUsers > 0)
            logger.LogInformation(
                "Expired {Exchanges} exchanges, {Posts} posts; deleted {Users} unverified users",
                expiredExchanges, expiredPostIds.Count, deletedUsers);
    }
}