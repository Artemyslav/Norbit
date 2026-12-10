using Microsoft.EntityFrameworkCore;

namespace WorkoutTracker.Api.Models;

public class WorkoutDbContext : DbContext
{
    public WorkoutDbContext(DbContextOptions<WorkoutDbContext> options) : base(options) { }

    public DbSet<TrainingProgram> TrainingPrograms { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<Activity> Activities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainingProgram>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever(); 
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Program)
                  .WithMany(p => p.Exercises)
                  .HasForeignKey(e => e.ProgramId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Activity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever(); 
            entity.Property(e => e.Minutes).IsRequired();
            entity.Property(e => e.OriginalMinutes).IsRequired(); 
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.HasOne(e => e.Exercise)
                  .WithMany(ex => ex.Activities)
                  .HasForeignKey(e => e.ExerciseId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}