using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class LoginDto
    {
        //public string username { get; set; } //SELECCIONAR SI EL LOGIN SERA CON EMAIL O USERNAME
        public string email { get; set; }
        public string password { get; set; }
    }

    public class GoogleLoginDto
    {
        [Required(ErrorMessage = "Campo idToken requerido")]
        public string idToken { get; set; }
    }
}
