using System.Text.Json;
using System.Text.Json.Serialization;

public class UsosClient(HttpClient http)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    private static string E(string s) => Uri.EscapeDataString(s);

    public async Task<UsosTerm?> GetCurrentTermAsync()
    {
        var terms = await http.GetFromJsonAsync<List<UsosTerm>>("services/terms/terms_index", Json) ?? [];
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return terms.FirstOrDefault(t =>
            (t.Id.EndsWith("-Z") || t.Id.EndsWith("-L")) &&
            t.StartDate <= today && today <= t.FinishDate);
    }

    public Task<UsosCourse?> GetCourseAsync(string code) =>
        http.GetFromJsonAsync<UsosCourse>(
            $"services/courses/course?course_id={E(code)}&fields=id|name|fac_id|is_currently_conducted|terms|profile_url", Json);

    public async Task<List<int>> GetUnitIdsAsync(string code, string termId)
    {
        var edition = await http.GetFromJsonAsync<UsosCourseEdition>(
            $"services/courses/course_edition?course_id={E(code)}&term_id={E(termId)}&fields=course_units_ids", Json);
        return edition?.CourseUnitsIds ?? [];
    }

    public Task<UsosUnit?> GetUnitAsync(int unitId) =>
        http.GetFromJsonAsync<UsosUnit>(
            $"services/courses/unit?unit_id={unitId}&fields=id|classtype_id|groups[group_number|lecturers]", Json);

    public async Task<List<UsosActivity>> GetActivitiesAsync(string code, string termId, DateOnly start) =>
        await http.GetFromJsonAsync<List<UsosActivity>>(
            $"services/tt/course_edition?course_id={E(code)}&term_id={E(termId)}&start={start:yyyy-MM-dd}&days=7" +
            "&fields=start_time|end_time|unit_id|group_number|room_number|building_id", Json) ?? [];
}