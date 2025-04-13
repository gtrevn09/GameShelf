namespace GameShelf_Web.Model
{
    //similiar to game model but used for a better display of games
    //this is the model for the display
    public class GameView
    {
        public int GameID { get; set; } 
        public string GameTitle { get; set; }
        public string GameDescription { get; set; }
        public string GameCoverImage { get; set; }
        public string DeveloperName { get; set; }
        public string PublisherName { get; set; } 
        public string PlatformName { get; set; }
        public int PlatformID { get; set; }
        public List<string> GenreNames { get; set; } = new List<string>();
    }
}
