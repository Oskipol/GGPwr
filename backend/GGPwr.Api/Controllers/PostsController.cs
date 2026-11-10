using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/posts")]
[Authorize]
public class PostsController(PostsService posts) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePostDTO dto)
    {
        var result = await posts.CreateAsync(User.GetId(), dto);
        return result.Success
            ? StatusCode(201, result.Value)
            : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PostFilterDTO filter)
    {
        var result = await posts.GetListAsync(User.GetId(), filter);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await posts.GetByIdAsync(id);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMine()
    {
        var result = await posts.GetMineAsync(User.GetId());
        return Ok(result.Value);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePostDTO dto)
    {
        var result = await posts.UpdateAsync(User.GetId(), id, dto);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await posts.DeleteAsync(User.GetId(), id);
        return result.Success ? NoContent() : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("{id:int}/matches")]
    public async Task<IActionResult> GetMatches(int id)
    {
        var result = await posts.GetMatchesAsync(User.GetId(), id);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
}