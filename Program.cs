using Wt6MinimalApi_pekarskaya.Models;
using Wt6MinimalApi_pekarskaya.Data;

var builder = WebApplication.CreateBuilder(args);

// Включаем OpenAPI (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Подключаем Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Блок 1
app.MapGet("/", () => "API работает!");
app.MapGet("/api/info", () => new
{
    Application = "Web Technologies",
    Technology = "ASP.NET Core Minimal API",
    Version = "1.0"
});

// Блок 3 (GET)
app.MapGet("/api/students", () => StudentStore.Students);

app.MapGet("/api/students/search", (string query) =>
{
    var results = StudentStore.Students.Where(s => s.FullName.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    return results;
});

app.MapGet("/api/students/{id}", (int id) =>
{
    var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
    return student is not null ? Results.Ok(student) : Results.NotFound("Студент не найден");
});

// Блок 4 (POST)
app.MapPost("/api/students", (Student newStudent) =>
{
    newStudent.Id = StudentStore.Students.Any() 
        ? StudentStore.Students.Max(s => s.Id) + 1 
        : 1;
    
    StudentStore.Students.Add(newStudent);
    
    return Results.Created($"/api/students/{newStudent.Id}", newStudent);
});

// Блок 5: PUT-запрос (изменение)
app.MapPut("/api/students/{id}", (int id, Student updatedStudent) =>
{
    var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
    if (student is null) 
        return Results.NotFound("Студент не найден");

    // Обновляем свойства
    student.FullName = updatedStudent.FullName;
    student.Group = updatedStudent.Group;
    student.AverageGrade = updatedStudent.AverageGrade;
    student.IsActive = updatedStudent.IsActive;

    return Results.Ok(student);
});

// Блок 5: DELETE-запрос (удаление)
app.MapDelete("/api/students/{id}", (int id) =>
{
    var student = StudentStore.Students.FirstOrDefault(s => s.Id == id);
    if (student is null) 
        return Results.NotFound("Студент не найден");

    StudentStore.Students.Remove(student);
    return Results.NoContent(); // Возвращает статус 204 No Content
});

app.Run();