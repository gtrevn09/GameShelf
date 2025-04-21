using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class Developer
    {
        public int DeveloperID { get; set; }
        public int DeveloperCount { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Developer name cannot exceed 50 characters.")]
        [Display(Name = "Developer Name")]
        public string DeveloperName { get; set; } = string.Empty;
    }
}
