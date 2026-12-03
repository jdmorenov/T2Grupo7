using Microsoft.AspNetCore.Mvc;

namespace T2Grupo7.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
