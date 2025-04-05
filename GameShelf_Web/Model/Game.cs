namespace GameShelf_Web.Model
{
    public class Game
    {
        public int GameID { get; set; }
        public string GameTitle { get; set; }
        public string GameSummary { get; set; }
        public string GameCoverImage { get; set; }
        public DateTime DateAdded { get; set; }
        public int DeveloperID { get; set; }
        public int PublisherID { get; set; }
    }
}
