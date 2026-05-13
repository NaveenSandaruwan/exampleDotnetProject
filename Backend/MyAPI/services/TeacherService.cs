using MyAPI.Data;
using MyAPI.Models;

public class TeacherService
{
    private readonly AppDbContext _context;

    public TeacherService(AppDbContext context)
    {
        _context = context;
    }

    public List<Teacher> GetTeachers()
    {
        return _context.Teachers.ToList();
    }

    public void CreateTeacher(Teacher teacher)
    {
        _context.Teachers.Add(teacher);
        _context.SaveChanges();
    }

    public void DeleteTeacher(int id)
    {
        var teacher = _context.Teachers.FirstOrDefault(t => t.Id == id);
        if (teacher != null)
        {
            _context.Teachers.Remove(teacher);
            _context.SaveChanges();
        }
    }
}