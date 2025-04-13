using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class Game
    {
        public int GameID { get; set; }

        [Display(Name = "Game Title")]
        [Required(ErrorMessage = "Game Title is required.")]
        public string GameTitle { get; set; }

        [Display(Name = "Game Summary")]
        [Required(ErrorMessage = "Game Summary is required.")]
        public string GameSummary { get; set; }

        [Display(Name = "Game Cover Image")]
        [Required(ErrorMessage = "Game Cover Image is required.")]
        public string GameCoverImage { get; set; }

        public DateTime DateAdded { get; set; }

        [Display(Name = "Developer")]
        [Required(ErrorMessage = "Developer is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a developer.")]
        public int DeveloperID { get; set; }

        [Display(Name = "Publisher")]
        [Required(ErrorMessage = "Publisher is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a publisher.")]
        public int PublisherID { get; set; }

        [Display(Name = "Platform")]
        [Required(ErrorMessage = "Platform is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a platform.")]
        public int PlatformID { get; set; } // PlatformID added here
    }
}