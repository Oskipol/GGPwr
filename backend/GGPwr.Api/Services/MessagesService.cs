using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class MessagesService(AppDbContext db)
{
    public async Task<Result<MessageDTO>> SendMessageAsync(SendMessageDTO message, int userId)
    {
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == message.PostId && p.IsActive);
        if (post == null) return Result<MessageDTO>.Fail("Post not found", 404);
        if (post.Status == PostStatus.Completed || post.Status == PostStatus.Expired || post.ExpiresAt <= DateTime.UtcNow)
            return Result<MessageDTO>.Fail("This post is closed", 409);

        var content = message.Content.Trim();
        if (content.Length == 0) return Result<MessageDTO>.Fail("Message can't be empty", 400);
        var receiver = post.AuthorId;
        if (userId == post.AuthorId)
        {
            if (message.ReceiverId is null) return Result<MessageDTO>.Fail("You can't send a message", 400);
            var wroteToMe = await db.Messages.AnyAsync(m =>
    m.PostId == post.Id && m.SenderId == message.ReceiverId && m.ReceiverId == userId);
            if (!wroteToMe) return Result<MessageDTO>.Fail("You can only reply to users who wrote to you", 403);
            receiver = message.ReceiverId.Value;
        }

        var newMessage = new Message
        {
            PostId = message.PostId,
            SenderId = userId,
            ReceiverId = receiver,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };
        db.Messages.Add(newMessage);
        await db.SaveChangesAsync();
        return Result<MessageDTO>.Ok(new MessageDTO(newMessage.Id, newMessage.PostId, newMessage.SenderId, newMessage.ReceiverId, newMessage.Content, newMessage.CreatedAt, newMessage.ReadAt));
    }
    public async Task<Result<List<MessageDTO>>> GetMessagesHistoryAsync(int postId, int receiceiverId, int userId)
    {
        var now = DateTime.UtcNow;
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == postId && p.IsActive);
        if (post == null) return Result<List<MessageDTO>>.Fail("Post not found", 404);
        if (post.Status == PostStatus.Expired || post.ExpiresAt <= now) return Result<List<MessageDTO>>.Fail("This post is closed", 409);
        var message = await db.Messages.Where(m => m.PostId == postId && ((m.SenderId == userId && m.ReceiverId == receiceiverId) || (m.SenderId == receiceiverId && m.ReceiverId == userId)))
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDTO(m.Id, m.PostId, m.SenderId, m.ReceiverId, m.Content, m.CreatedAt, m.ReadAt))
            .ToListAsync();
        return Result<List<MessageDTO>>.Ok(message);
    }

}