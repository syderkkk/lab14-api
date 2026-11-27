using Lab14Api.Data;
using Lab14Api.DTOs;
using Lab14Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab14Api.Services;

public class StudentService(AppDbContext db)
{
    public async Task<Student> CreateAsync(CreateStudentRequest request)
    {
        await EnsureGradeExistsAsync(request.GradeId);
        var student = ToStudent(request, request.GradeId);
        db.Students.Add(student);
        await db.SaveChangesAsync();
        return student;
    }

    public async Task<List<Student>> CreateManyAsync(CreateStudentsByGradeRequest request)
    {
        await EnsureGradeExistsAsync(request.GradeId);
        var students = request.Students.Select(s => ToStudent(s, request.GradeId)).ToList();
        db.Students.AddRange(students);
        await db.SaveChangesAsync();
        return students;
    }

    public async Task<Student> UpdateContactAsync(UpdateContactRequest request)
    {
        var student = await FindAsync(request.StudentId);
        student.Phone = request.Phone;
        student.Email = request.Email;
        await db.SaveChangesAsync();
        return student;
    }

    public async Task<Student> UpdatePersonalDataAsync(UpdatePersonalDataRequest request)
    {
        var student = await FindAsync(request.StudentId);
        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        await db.SaveChangesAsync();
        return student;
    }

    public async Task<EnrollResponse> EnrollAsync(EnrollRequest request)
    {
        await FindAsync(request.StudentId);

        var courseIds = request.CourseIds.Distinct().ToList();
        var existing = await db.Courses.CountAsync(c => courseIds.Contains(c.CourseId));
        if (existing != courseIds.Count)
            throw new KeyNotFoundException("Uno o más cursos no existen.");

        var alreadyEnrolled = await db.Enrollments
            .Where(e => e.StudentId == request.StudentId && courseIds.Contains(e.CourseId))
            .Select(e => e.CourseId)
            .ToListAsync();
        if (alreadyEnrolled.Count > 0)
            throw new InvalidOperationException($"El estudiante ya está matriculado en los cursos: {string.Join(", ", alreadyEnrolled)}");

        var date = DateTime.Now;
        db.Enrollments.AddRange(courseIds.Select(id => new Enrollment { StudentId = request.StudentId, CourseId = id, Date = date }));
        await db.SaveChangesAsync();
        return new EnrollResponse { StudentId = request.StudentId, EnrolledCourseIds = courseIds, Date = date };
    }

    private async Task<Student> FindAsync(int id) =>
        await db.Students.FindAsync(id) ?? throw new KeyNotFoundException("Estudiante no encontrado.");

    private async Task EnsureGradeExistsAsync(int gradeId)
    {
        if (!await db.Grades.AnyAsync(g => g.GradeId == gradeId))
            throw new KeyNotFoundException("Grado no encontrado.");
    }

    private static Student ToStudent(StudentData data, int gradeId) => new()
    {
        GradeId = gradeId,
        FirstName = data.FirstName,
        LastName = data.LastName,
        Phone = data.Phone,
        Email = data.Email
    };
}
