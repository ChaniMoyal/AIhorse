using HorseSchool.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HorseSchool.Data;

public class HorseSchoolDbContext : DbContext
{
    public HorseSchoolDbContext(DbContextOptions<HorseSchoolDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Horse> Horses => Set<Horse>();
    public DbSet<Instructor> Instructors => Set<Instructor>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasIndex(x => x.FullName);
        });

        modelBuilder.Entity<Horse>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Instructor>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Specialty).HasMaxLength(100);
        });

        modelBuilder.Entity<Lesson>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(150);
            e.HasIndex(x => x.StartsAt);
            e.HasOne(x => x.Instructor)
                .WithMany(i => i.Lessons)
                .HasForeignKey(x => x.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Horse)
                .WithMany(h => h.Lessons)
                .HasForeignKey(x => x.HorseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Enrollment>(e =>
        {
            e.HasKey(x => x.Id);
            // מונע רישום כפול של אותו תלמיד לאותו שיעור
            e.HasIndex(x => new { x.StudentId, x.LessonId }).IsUnique();
            e.HasOne(x => x.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Lesson)
                .WithMany(l => l.Enrollments)
                .HasForeignKey(x => x.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
