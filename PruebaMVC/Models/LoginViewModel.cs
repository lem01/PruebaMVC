using System.ComponentModel.DataAnnotations;
namespace PruebaMVC.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido")]
        public string Email { get; set; }

        [Required(ErrorMessage ="La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        //[Required(ErrorMessage  = "El teléfono es requerido")]
        //[DataType(DataType.PhoneNumber)]
        //public string PhoneNumber { get; set; }

        //[Required(ErrorMessage = "El campo contraseña es requerido")]
        //[DataType(DataType.Password)]
        //public string Password2;


        //[Required(ErrorMessage = "Campo requerido")]
        //[DataType(DataType.Password)]
        //public string Password3 { get; set; }


    }
}
