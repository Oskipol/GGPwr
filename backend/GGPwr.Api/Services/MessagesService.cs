using GGPwr.Api.Data;
using Microsoft.EntityFrameworkCore;

public class MessagesService(AppDbContext db)
{
    public async Task<Result<MessageDTO>> SendMessageAsync(MessageDTO message, int UserId)
    {
        var messageData=await db.messages.FirstOrDefaultAsync(m => m.PostId == message.PostId&&(m.SenderId==UserId||m.ReceiverId==UserId)&&(m.SenderId==message.ReceiverId||m.ReceiverId==message.ReceiverId));
        if (messageData is null)
        {
            var post = await db.posts.FirstOrDefaultAsync(p => p.Id == message.PostId);
            if (post is null) return Result<MessageDTO>.Fail("Post not found", 404);
            if(post.Status==PostStatus.Expired||!post.IsActive||post.ExpiresAt < DateTime.UtcNows) return Result<MessageDTO>.Fail("Post is closed", 409);
            if(userId==post.AuthorId) return Result<MessageDTO>.Fail("You cannot send a message to your own post", 409);
        }
        var newMessage = new Message
        {
            PostId = message.PostId,
            SenderId = UserId,
            ReceiverId = message.ReceiverId,
            Content = message.Content,
            Timestamp = DateTime.UtcNow
        };
        db.messages.Add(newMessage);
        await db.SaveChangesAsync();
        return Result<MessageDTO>.Ok(new MessageDTO(newMessage.PostId, newMessage.ReceiverId, newMessage.Content, newMessage.Timestamp));
    }
    

}