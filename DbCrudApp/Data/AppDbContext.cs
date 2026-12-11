using DbCrudApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DbCrudApp.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>Таблица сотрудников.</summary>
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();

        employee.ToTable("employees");
        employee.HasKey(e => e.Id);

        employee.Property(e => e.Id)
            .HasColumnName("id");

        employee.Property(e => e.FirstName)
            .HasColumnName("first_name")
            .IsRequired()
            .HasMaxLength(50);

        employee.Property(e => e.LastName)
            .HasColumnName("last_name")
            .IsRequired()
            .HasMaxLength(50);

        employee.Property(e => e.Email)
            .HasColumnName("email")
            .IsRequired()
            .HasMaxLength(100);

        employee.Property(e => e.Salary)
            .HasColumnName("salary")
            .HasColumnType("numeric(18,2)");

        // Почта не должна повторяться
        employee.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("ix_employees_email");

        base.OnModelCreating(modelBuilder);
    }
}
