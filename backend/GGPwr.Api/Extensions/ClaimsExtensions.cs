using System.Security.Claims;

public static class ClaimsExtensions
{
    public static int GetId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
}