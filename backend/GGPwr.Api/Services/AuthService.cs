


using GGPwr.Api.Data;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }
    public async Task<Results> Register(RegisterDTO dto)
    {
        if (_db.Users.Any(u => u.Email == dto.Email))
            if (!dto.Email.EndsWith("@student.pwr.edu.pl"))
    }
}