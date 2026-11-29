using Microsoft.EntityFrameworkCore;
using Wt7MinimalApi_pekarskaya.Data;
using Wt7MinimalApi_pekarskaya.Models;

var builder = WebApplication.CreateBuilder(args);

// Пункт 25 и 26: Чтение строки подключения (локально или из DATABASE_URL на Render)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Если мы на Render, там будет переменная DATABASE_URL
if (Environment.GetEnvironmentVariable("DATABASE_URL") != null)
{
    var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
    var uri = new Uri(databaseUrl!);
    var userInfo = uri.UserInfo.Split(':');
    
    connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Swagger (OpenAPI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Пункт 12: Автоматическое применение миграций при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Включаем Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Блок 1 (Проверка работы)
app.MapGet("/", () => "API работает!");
app.MapGet("/api/info", () => new
{
    Application = "Web Technologies",
    Technology = "ASP.NET Core Minimal API with EF Core & PostgreSQL",
    Version = "2.0"
});

// Пункт 13: CRUD операции через EF Core

// 1. Получение списка (GET)
app.MapGet("/api/students", async (AppDbContext db) => 
    await db.Students.ToListAsync());

// 2. Поиск (GET) - должен идти до {id}
app.MapGet("/api/students/search", async (string query, AppDbContext db) =>
{
    var results = await db.Students
        .Where(s => s.FullName.ToLower().Contains(query.ToLower()))
        .ToListAsync();
    return results;
});

// 3. Получение по ID (GET)
app.MapGet("/api/students/{id}", async (int id, AppDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    return student is not null ? Results.Ok(student) : Results.NotFound("Студент не найден");
});

// 4. Создание (POST)
app.MapPost("/api/students", async (Student newStudent, AppDbContext db) =>
{
    db.Students.Add(newStudent);
    await db.SaveChangesAsync();
    return Results.Created($"/api/students/{newStudent.Id}", newStudent);
});

// 5. Изменение (PUT)
app.MapPut("/api/students/{id}", async (int id, Student updatedStudent, AppDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null) return Results.NotFound("Студент не найден");

    student.FullName = updatedStudent.FullName;
    student.Group = updatedStudent.Group;
    student.AverageGrade = updatedStudent.AverageGrade;
    student.IsActive = updatedStudent.IsActive;

    await db.SaveChangesAsync();
    return Results.Ok(student);
});

// 6. Удаление (DELETE)
app.MapDelete("/api/students/{id}", async (int id, AppDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null) return Results.NotFound("Студент не найден");

    db.Students.Remove(student);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// 7. LINQ: Сортировка (GET)
app.MapGet("/api/students/sorted", async (AppDbContext db) =>
{
    // Сортируем по убыванию среднего балла
    var sorted = await db.Students.OrderByDescending(s => s.AverageGrade).ToListAsync();
    return sorted;
});

// 8. LINQ: Выборка с условием (GET)
app.MapGet("/api/students/active", async (AppDbContext db) =>
{
    // Выбираем только активных студентов
    var activeStudents = await db.Students.Where(s => s.IsActive == true).ToListAsync();
    return activeStudents;
});

app.Run();