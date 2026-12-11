using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Api.Models;

namespace WorkoutTracker.Api.Data;

/// <summary>
/// контекст базы данных
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<TrainingProgram> Programs => Set<TrainingProgram>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // при удалении программы удаляем и ее упражнения
        modelBuilder.Entity<TrainingProgram>()
            .HasMany(p => p.Exercises)
            .WithOne(e => e.Program)
            .HasForeignKey(e => e.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        // упражнение нельзя удалить если на него ссылаются активности
        modelBuilder.Entity<Activity>()
            .HasOne(a => a.Exercise)
            .WithMany()
            .HasForeignKey(a => a.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        // по дате часто ищем, пусть будет индекс
        modelBuilder.Entity<Activity>()
            .HasIndex(a => a.Date);
    }
}