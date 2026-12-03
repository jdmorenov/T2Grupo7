
using System.ComponentModel.DataAnnotations;

namespace T2Grupo7.ViewModels
{
    public class StudentViewModel
    {
        [Required(ErrorMessage = "Ingrese el nombre")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la fecha de nacimiento")]
        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Ingrese el correo electrónico")]
        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione al menos un curso")]
        [MinLength(1, ErrorMessage = "Seleccione al menos un curso")]
        public List<int> SelectedCourseIds { get; set; } = new();
    }
}
