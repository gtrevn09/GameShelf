using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class User
    {
        public int UserID { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        public int UserTypeID { get; set; }
    }
}
