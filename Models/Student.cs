namespace Wt7MinimalApi_pekarskaya.Models;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Group { get; set; } = "";
    public double AverageGrade { get; set; }
    public bool IsActive { get; set; }
    
    // Это свойство мы добавили в Пункте 20
    public string Email { get; set; } = "";
}