using Wt6MinimalApi_pekarskaya.Models;

namespace Wt6MinimalApi_pekarskaya.Data;

public static class StudentStore
{
    public static List<Student> Students { get; } = new()
    {
        new Student { Id = 1, FullName = "Иванов Иван Иванович", Group = "УИР-2", AverageGrade = 8.75, IsActive = false },
        new Student { Id = 2, FullName = "Остапчук Фиолента Андреевна", Group = "УИР-2", AverageGrade = 9.20, IsActive = true },
        new Student { Id = 3, FullName = "Лисейчиков Денис Олегович", Group = "УИР-2", AverageGrade = 10.0, IsActive = true },
        new Student { Id = 4, FullName = "Винник Диана Денисовна", Group = "УИР-2", AverageGrade = 9.50, IsActive = true },
        new Student { Id = 5, FullName = "Аляшевич Милана Витальевна", Group = "УИР-2", AverageGrade = 8.90, IsActive = false }
    };
}