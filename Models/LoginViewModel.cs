using System.ComponentModel.DataAnnotations;
namespace TareasMVC.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    [EmailAddress(ErrorMessage = "El campo debe ser un correo electronico valido")]
   public string Email { get; set; } 
   [Required(ErrorMessage = "El campo {0} es obligatorio")]
   [DataType(DataType.Password)]
   public string Password { get; set; }

   [Display(Name = "Recurdame")]
   public bool Recuerdame {get; set;}
}
