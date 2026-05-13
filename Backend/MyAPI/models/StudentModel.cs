namespace MyAPI.Models;
using System.ComponentModel.DataAnnotations;

public class Student
{
    public Student()
    {
    }

    public Student(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    [Range(1, int.MaxValue, ErrorMessage = "Id is required.")]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int Age { get; set; }
}