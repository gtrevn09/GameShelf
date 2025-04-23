using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace GameShelf_Web.Model
{
    public class Platform
    {
        public int PlatformID { get; set; }
        public int GameCount { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Platform name cannot exceed 50 characters.")]
        [Display(Name = "Platform Name")]
        public string PlatformName { get; set; } = string.Empty;
    }
}
