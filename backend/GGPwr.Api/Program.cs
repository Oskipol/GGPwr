using System.Security.Claims;
using System.Text;
using GGPwr.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDataProtection();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<SmtpMailSender>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CoursesService>();
builder.Services.AddScoped<EnrollmentsService>();
builder.Services.AddScoped<PostsService>();
builder.Services.AddScoped<ExchangeService>();
builder.Services.AddScoped<MessagesService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddHostedService<ExpirationWorker>();
builder.Services.AddSignalR();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default"))
     .UseSnakeCaseNamingConvention());

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("No Jwt:Key");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        };
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                ctx.Token = ctx.Request.Cookies["access_token"];
                return Task.CompletedTask;
            },
            OnTokenValidated = async ctx =>
            {
                var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var id = int.Parse(ctx.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var user = await db.Users.FindAsync(id);
                var role = ctx.Principal.FindFirstValue(ClaimTypes.Role);
                if (user is null || !user.IsActive || user.Role.ToString() != role)
                    ctx.Fail("Account is inactive or its role has changed");
            },
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpClient<UsosClient>(c =>
{
    c.BaseAddress = new Uri("https://apps.usos.pwr.edu.pl/");
    c.Timeout = TimeSpan.FromSeconds(20);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            db.Database.Migrate();
            break;
        }
        catch (Npgsql.NpgsqlException) when (attempt < 12)
        {
            app.Logger.LogWarning("Database not ready (attempt {Attempt}/12), retrying in 5 s", attempt);
            Thread.Sleep(TimeSpan.FromSeconds(5));
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/api/openapi/{documentName}.json");
    app.MapScalarApiReference("/api/docs", o => o
        .WithOpenApiRoutePattern("/api/openapi/{documentName}.json")
        .AddServer(builder.Configuration["App:BaseUrl"]!));
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<MessagesHub>("/api/hubs/messages");

app.Run();