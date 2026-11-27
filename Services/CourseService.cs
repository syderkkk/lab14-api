using Lab14Api.Data;
using Lab14Api.DTOs;
using Lab14Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab14Api.Services;

public class CourseService(AppDbContext db)
{
    public async Task<Course> CreateAsync(CreateCourseRequest request)
    {
        var course = new Course { Name = request.Name, Credit = request.Credit };
        db.Courses.Add(course);
        await db.SaveChangesAsync();
        return course;
    }

    public Task DeleteAsync(int id) => DeleteManyAsync([id]);

    public async Task DeleteManyAsync(List<int> ids)
    {
        ids = ids.Distinct().ToList();
        var courses = await db.Courses.Where(c => ids.Contains(c.CourseId)).ToListAsync();
        if (courses.Count != ids.Count)
            throw new KeyNotFoundException($"Cursos no encontrados: {string.Join(", ", ids.Except(courses.Select(c => c.CourseId)))}");

        db.Courses.RemoveRange(courses);
        await db.SaveChangesAsync();
    }
}
