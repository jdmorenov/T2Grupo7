
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using T2Grupo7.Models;
using T2Grupo7.Services;
using T2Grupo7.ViewModels;

namespace T2Grupo7.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService studentService;

        public StudentController(IStudentService studentService)
        {
            this.studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await studentService.GetAllStudents();

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCourses();

            return View(new StudentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            if (model.SelectedCourseIds == null ||
                model.SelectedCourseIds.Count == 0)
            {
                ModelState.AddModelError(
                    "SelectedCourseIds",
                    "Debe seleccionar al menos un curso.");
            }

            if (!ModelState.IsValid)
            {
                await LoadCourses();
                return View(model);
            }

            try
            {
                Student student = new Student();

                student.Name = model.Name;
                student.DateOfBirth = model.DateOfBirth!.Value;
                student.Email = model.Email;

                await studentService.RegisterStudent(
                    student,
                    model.SelectedCourseIds.Distinct().ToList());

                TempData["Mensaje"] =
                    "Estudiante registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "Error al registrar el estudiante. " +
                    "Verifique que el correo no esté registrado " +
                    "y que los cursos sean válidos.");

                await LoadCourses();

                return View(model);
            }
        }

        private async Task LoadCourses()
        {
            var courses = await studentService.GetAllCourses();

            ViewBag.Courses = courses.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
        }
    }
}
