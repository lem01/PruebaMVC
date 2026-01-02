using System.ComponentModel.DataAnnotations;
namespace PruebaMVC.Models
{
    public class LoginViewModel2
    {
        [Required(ErrorMessage = "El correo no puede estar vacío")]
        [EmailAddress(ErrorMessage = "Debe escribir un correo válido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El campo contraseña es requerido")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


    }
}
