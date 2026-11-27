using Lab14Api.Data;
using Lab14Api.DTOs;
using Lab14Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab14Api.Services;

public class GradeService(AppDbContext db)
{
    public async Task<Grade> CreateAsync(CreateGradeRequest request)
    {
        var grade = new Grade { Name = request.Name, Description = request.Description };
        db.Grades.Add(grade);
        await db.SaveChangesAsync();
        return grade;
    }

    public async Task DeleteAsync(int id)
    {
        var grade = await db.Grades.FindAsync(id) ?? throw new KeyNotFoundException("Grado no encontrado.");
        if (await db.Students.AnyAsync(s => s.GradeId == id))
            throw new InvalidOperationException("No se puede eliminar un grado que tiene estudiantes.");

        db.Grades.Remove(grade);
        await db.SaveChangesAsync();
    }
}
