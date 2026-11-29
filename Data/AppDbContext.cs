using Microsoft.EntityFrameworkCore;
using Wt7MinimalApi_pekarskaya.Models;

namespace Wt7MinimalApi_pekarskaya.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }

    // Пункт 23: Начальные данные
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Иванов Иван Иванович", Group = "УИР-2", AverageGrade = 8.75, IsActive = true, Email = "ivanov@example.com" },
            new Student { Id = 2, FullName = "Петрова Анна Сергеевна", Group = "УИР-3", AverageGrade = 9.20, IsActive = true, Email = "petrova@example.com" },
            new Student { Id = 3, FullName = "Сидоров Олег Дмитриевич", Group = "УИР-2", AverageGrade = 7.50, IsActive = false, Email = "sidorov@example.com" }
        );
    }
}