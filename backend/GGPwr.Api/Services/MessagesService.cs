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
    public async Task<Result<List<MessageDTO>>> GetMessagesHistoryAsync(int postId, int? receiceiverId, int userId)
    {
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == postId);
        if (post == null) return Result<List<MessageDTO>>.Fail("Post not found", 404);
        var message = await db.Messages.Where(m => m.PostId == postId && ((m.SenderId == userId && m.ReceiverId == receiceiverId) || (m.SenderId == receiceiverId && m.ReceiverId == userId)))
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDTO(m.Id, m.PostId, m.SenderId, m.ReceiverId, m.Content, m.CreatedAt, m.ReadAt))
            .ToListAsync();
        return Result<List<MessageDTO>>.Ok(message);
    }
    public async Task<Result<int>> MarkReadAsync(MarkReadDTO dto, int userId)
    {
        var post = await db.Posts.FirstOrDefaultAsync(p => p.Id == dto.PostId);
        if (post is null) return Result<int>.Fail("Post not found", 404);

        int otherId;
        if (userId == post.AuthorId)
        {
            if (dto.OtherUserId is null) return Result<int>.Fail("OtherUserId is required", 400);
            otherId = dto.OtherUserId.Value;
        }
        else
        {
            otherId = post.AuthorId;
        }

        await db.Messages
            .Where(m => m.PostId == post.Id && m.ReceiverId == userId && m.SenderId == otherId && m.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadAt, DateTime.UtcNow));

        return Result<int>.Ok(otherId);
    }

    public async Task<Result<List<ConversationDTO>>> GetConversationsAsync(int userId)
    {
        var convs = await db.Messages
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .GroupBy(m => new { m.PostId, OtherId = m.SenderId == userId ? m.ReceiverId : m.SenderId })
            .Select(g => new
            {
                g.Key.PostId,
                g.Key.OtherId,
                LastId = g.Max(m => m.Id),
                Unread = g.Count(m => m.ReceiverId == userId && m.ReadAt == null),
            })
            .ToListAsync();

        var lastIds = convs.Select(c => c.LastId).ToList();
        var details = await db.Messages
            .Where(m => lastIds.Contains(m.Id))
            .Select(m => new
            {
                m.Id,
                m.Content,
                m.CreatedAt,
                m.SenderId,
                m.Post.AuthorId,
                CourseCode = m.Post.OfferedGroup.Course.Code,
                CourseName = m.Post.OfferedGroup.Course.Name,
                ClassType = m.Post.OfferedGroup.ClassType.ToString(),
                m.Post.OfferedGroup.GroupNumber,
                OtherName = m.SenderId == userId
                    ? m.Receiver.FirstName + " " + m.Receiver.LastName
                    : m.Sender.FirstName + " " + m.Sender.LastName,
            })
            .ToDictionaryAsync(x => x.Id);

        var list = convs
            .Select(c =>
            {
                var d = details[c.LastId];
                return new ConversationDTO(
                    c.PostId, d.CourseCode, d.CourseName, d.ClassType, d.GroupNumber,
                    d.AuthorId == userId,
                    new PersonDTO(c.OtherId, d.OtherName),
                    d.Content, d.CreatedAt, d.SenderId == userId, c.Unread);
            })
            .OrderByDescending(c => c.LastMessageAt)
            .ToList();

        return Result<List<ConversationDTO>>.Ok(list);
    }

}