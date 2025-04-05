using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Model
{
    public class Game
    {
        public int GameID { get; set; }
        [Display(Name = "Game Title")]
        public string GameTitle { get; set; }
        [Display(Name = "Game Summary")]
        public string GameSummary { get; set; }
        [Display(Name = "Game Cover Image")]
        public string GameCoverImage { get; set; }
        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; }
        [Display(Name = "Developer")]
        public int DeveloperID { get; set; }
        public int PublisherID { get; set; }
    }
}
