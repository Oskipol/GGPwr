using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/courses")]
[Authorize]
public class CoursesController(CoursesService courses) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string search)
    {
        var result = await courses.GetCourseAsync(search);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("{CourseId}/groups")]
    public async Task<IActionResult> GetGroups(int CourseId)
    {
        var result = await courses.GetGroupsAsync(CourseId);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpPost("import")]
    public async Task<IActionResult> Import(ImportCourseDTO dto)
    {
        var result = await courses.ImportCourseAsync(dto.Code);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
    [HttpGet("{courseId:int}/ranking")]
    public async Task<IActionResult> GetRanking(int courseId)
    {
        var result = await courses.GetRankingAsync(courseId);
        return result.Success ? Ok(result.Value) : StatusCode(result.StatusCode, new { message = result.Error });
    }
}