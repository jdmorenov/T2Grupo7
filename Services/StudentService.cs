
using T2Grupo7.Models;
using T2Grupo7.Repositories;

namespace T2Grupo7.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        public async Task<List<Student>> GetAllStudents()
        {
            return await studentRepository.GetStudents();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await studentRepository.GetStudentById(id);
        }

        public async Task<List<Course>> GetAllCourses()
        {
            return await studentRepository.GetAllCourses();
        }

        public async Task RegisterStudent(
            Student student,
            List<int> courseIds)
        {
            await studentRepository.RegisterStudent(student, courseIds);
        }
    }
}
