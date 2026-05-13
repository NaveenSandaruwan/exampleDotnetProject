namespace MyAPI.Models;

public class Teacher
{
    public Teacher()
    {
    }

    public Teacher(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}