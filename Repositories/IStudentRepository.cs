
using T2Grupo7.Models;

namespace T2Grupo7.Repositories
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetStudents();

        Task<Student?> GetStudentById(int id);

        Task<List<Course>> GetAllCourses();

        Task RegisterStudent(Student student, List<int> courseIds);
    }
}
