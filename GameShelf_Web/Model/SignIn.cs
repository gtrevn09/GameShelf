using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class SignIn
    {
        
        [Display(Name = "Username")]
        public string Username { get; set; }

        
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
