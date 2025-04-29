using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class ProfileView
    {
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Profile Image")]
        public string ProfileImageURL { get; set; }

        [Display(Name = "Last Login Time")]
        public DateTime LastLoginTime { get; set; }

        public int UserTypeID { get; set; }

    }
}
