using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class ProfileView
    {
        [Required(ErrorMessage = "First Name is required.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "User Name")]
        public string UserName { get; set; } 

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Profile Image")]
        public string ProfileImageURL { get; set; }

        [Display(Name = "Last Login Time")]
        public DateTime LastLoginTime { get; set; }

        public int UserTypeID { get; set; } 
    }
}
