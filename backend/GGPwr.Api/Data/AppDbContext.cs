using Microsoft.EntityFrameworkCore;
namespace GGPwr.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext>options):base(options){}
    public DbSet<User> Users=>Set<User>();
    public DbSet<PostTargetGroup> PostTargetGroups=>Set<PostTargetGroup>();
    public DbSet<Post> Posts=>Set<Post>();
    public DbSet<Message> Messages=>Set<Message>();
    public DbSet<Exchange> Exchanges=>Set<Exchange>();
    public DbSet<Enrollment> Enrollments=>Set<Enrollment>();
    public DbSet<Course> Courses=>Set<Course>();
    public DbSet<ClassGroup> ClassGroups=>Set<ClassGroup>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
           e.Property(u=>u.StudentNumber).HasMaxLength(6); 
           e.Property(u=>u.CreatedAt).HasDefaultValueSql("now()");
           e.Property(u=>u.UpdatedAt).HasDefaultValueSql("now()");
           e.Property(u=>u.Role).HasConversion<string>().HasMaxLength(10);
           e.HasIndex(u=>u.Email).IsUnique();
           e.HasIndex(u=>u.StudentNumber).IsUnique();
           e.HasIndex(u=>u.GoogleId).IsUnique();
           e.HasIndex(u=>u.PasswordResetTokenHash).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_users_email", "email LIKE '%@student.pwr.edu.pl'");
            });
        });
        mb.Entity<Course>(e =>
        {
           e.Property(c=>c.Code).HasMaxLength(40);
           e.Property(c=>c.Term).HasMaxLength(12);
           e.Property(c=>c.Faculty).HasMaxLength(20);
           e.Property(c=>c.CreatedAt).HasDefaultValueSql("now()");
           e.Property(c=>c.UpdatedAt).HasDefaultValueSql("now()"); 
           e.HasIndex(c=>new{c.Code, c.Term}).IsUnique();
        });
        mb.Entity<ClassGroup>(e =>
        {
            
        });
    }
}