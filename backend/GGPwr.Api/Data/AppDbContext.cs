using Microsoft.EntityFrameworkCore;
namespace GGPwr.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<PostTargetGroup> PostTargetGroups => Set<PostTargetGroup>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Exchange> Exchanges => Set<Exchange>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<ClassGroup> ClassGroups => Set<ClassGroup>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<User>(e =>
        {
            e.Property(u => u.StudentNumber).HasMaxLength(6);
            e.Property(u => u.CreatedAt).HasDefaultValueSql("now()");
            e.Property(u => u.UpdatedAt).HasDefaultValueSql("now()");
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.StudentNumber).IsUnique();
            e.HasIndex(u => u.GoogleId).IsUnique();
            e.HasIndex(u => u.PasswordResetTokenHash).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_users_email", "email LIKE '%@student.pwr.edu.pl'");
            });
        });
        mb.Entity<Course>(e =>
        {
            e.Property(c => c.Code).HasMaxLength(40);
            e.Property(c => c.Term).HasMaxLength(12);
            e.Property(c => c.Faculty).HasMaxLength(20);
            e.Property(c => c.CreatedAt).HasDefaultValueSql("now()");
            e.Property(c => c.UpdatedAt).HasDefaultValueSql("now()");
            e.HasIndex(c => new { c.Code, c.Term }).IsUnique();
        });
        mb.Entity<ClassGroup>(e =>
        {
            e.Property(c => c.ClassType).HasMaxLength(1);
            e.Property(c => c.CreatedAt).HasDefaultValueSql("now()");
            e.Property(c => c.UpdatedAt).HasDefaultValueSql("now()");
            e.Property(c => c.WeekParity).HasConversion<string>().HasMaxLength(4);
            e.Property(c => c.ClassType).HasConversion<string>().HasMaxLength(1);
            e.Property(c => c.Room).HasMaxLength(20);
            e.HasOne(g => g.Course).WithMany(c => c.ClassGroups).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(c => new { c.CourseId, c.ClassType, c.GroupNumber }).IsUnique();

            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_day_of_week", "day_of_week>0 AND day_of_week<8");
                t.HasCheckConstraint("ck_class_groups_time", "start_time<end_time");
            });
        });
        mb.Entity<Enrollment>(e =>
        {
            e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
            e.HasIndex(x => new { x.UserId, x.ClassGroupId }).IsUnique();
            e.HasOne(x => x.ClassGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(6);
        });
        mb.Entity<Post>(e =>
        {
            e.HasOne(p => p.Author).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(p => p.OfferedGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.Property(p => p.Description).HasMaxLength(1000);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(10);
            e.Property(p => p.CreatedAt).HasDefaultValueSql("now()");
            e.Property(p => p.UpdatedAt).HasDefaultValueSql("now()");
            e.HasIndex(p => new { p.AuthorId, p.OfferedGroupId }).IsUnique().HasFilter("status IN ('Active', 'Reserved') AND is_active");
            e.HasIndex(p => new { p.Status, p.ExpiresAt });
        });
        mb.Entity<PostTargetGroup>(e =>
        {
            e.HasKey(t => new { t.PostId, t.ClassGroupId });
            e.HasIndex(t => t.ClassGroupId);
            e.Property(t => t.CreatedAt).HasDefaultValueSql("now()");
            e.HasOne(p => p.ClassGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<Exchange>(e =>
{
    e.Property(x => x.Status).HasConversion<string>().HasMaxLength(10);
    e.Property(x => x.DecisionDeadline).HasDefaultValueSql("now() + interval '48 hours'");
    e.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
    e.Property(x => x.UpdatedAt).HasDefaultValueSql("now()");
    e.HasOne(x => x.Post).WithMany().OnDelete(DeleteBehavior.Restrict);
    e.HasOne(x => x.Responder).WithMany().OnDelete(DeleteBehavior.Restrict);
    e.HasOne(x => x.ResponderGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
    e.HasIndex(x => x.PostId).IsUnique().HasFilter("status IN ('Proposed', 'Accepted')");
    e.HasIndex(x => x.ResponderId);
    e.ToTable(t =>
    {
        t.HasCheckConstraint("ck_exchanges_accepted", "status <> 'Accepted' OR accepted_at IS NOT NULL");
        t.HasCheckConstraint("ck_exchanges_completed", "status <> 'Completed' OR completed_at IS NOT NULL");
    });
});

        mb.Entity<Message>(e =>
        {
            e.Property(m => m.Content).HasMaxLength(2000);
            e.Property(m => m.CreatedAt).HasDefaultValueSql("now()");
            e.HasOne(m => m.Sender).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Receiver).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Post).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(m => new { m.PostId, m.CreatedAt });
            e.HasIndex(m => new { m.ReceiverId, m.ReadAt });
            e.ToTable(t => t.HasCheckConstraint("ck_messages_not_self", "sender_id <> receiver_id"));

        });
    }
}