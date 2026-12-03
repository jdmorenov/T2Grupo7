
using T2Grupo7.Models;

namespace T2Grupo7.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllStudents();

        Task<Student?> GetStudentById(int id);

        Task<List<Course>> GetAllCourses();

        Task RegisterStudent(Student student, List<int> courseIds);
    }
}
