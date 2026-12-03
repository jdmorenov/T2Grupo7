
using Microsoft.EntityFrameworkCore;
using T2Grupo7.Data;
using T2Grupo7.Models;

namespace T2Grupo7.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _appDbContext;

        public StudentRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<Student>> GetStudents()
        {
            return await _appDbContext.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _appDbContext.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Course>> GetAllCourses()
        {
            return await _appDbContext.Courses
                .ToListAsync();
        }

        public async Task RegisterStudent(
            Student student,
            List<int> courseIds)
        {
            using var transaction = await _appDbContext.Database
                .BeginTransactionAsync();

            try
            {
                // Insertar estudiante
                await _appDbContext.Students.AddAsync(student);

                await _appDbContext.SaveChangesAsync();

                // Insertar las asignaciones de cursos
                foreach (var courseId in courseIds)
                {
                    StudentCourse studentCourse = new StudentCourse();

                    studentCourse.StudentId = student.Id;
                    studentCourse.CourseId = courseId;

                    await _appDbContext.StudentCourses
                        .AddAsync(studentCourse);
                }

                await _appDbContext.SaveChangesAsync();

                // Confirmar transacción
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                // Revertir todos los cambios
                await transaction.RollbackAsync();

                throw;
            }
        }
    }
}
