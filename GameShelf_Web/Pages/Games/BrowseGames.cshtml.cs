using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Games
{
    [Authorize]
    public class BrowseGamesModel : PageModel
    {
        public List<GameView> GameList { get; set; } = new List<GameView>();

        public void OnGet()
        {
            PopulateGameList();
        }

        private void PopulateGameList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                Console.WriteLine("Connected to DB: " + conn.DataSource + " / " + conn.Database);
                // Joining tables to get all the information about the game
                string cmdText = "SELECT g.GameID, g.GameTitle, g.GameSummary AS GameDescription, g.GameCoverImage, " +
                                 "p.PublisherName, d.DeveloperName, pl.PlatformName, pl.PlatformID " + // Added PlatformID
                                 "FROM Game AS g " +
                                 "JOIN Developer AS d ON g.DeveloperID = d.DeveloperID " +
                                 "JOIN Publisher AS p ON g.PublisherID = p.PublisherID " +
                                 "JOIN Platform AS pl ON g.PlatformID = pl.PlatformID";

                SqlCommand cmd = new SqlCommand(cmdText, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        // Create a new game object and populate it with the data from the reader
                        GameView game = new GameView
                        {
                            GameID = reader.GetInt32(0),
                            GameTitle = reader.GetString(1),
                            GameDescription = reader.GetString(2),
                            GameCoverImage = reader.GetString(3),
                            DeveloperName = reader.GetString(4),
                            PublisherName = reader.GetString(5),
                            PlatformName = reader.GetString(6),
                            PlatformID = reader.GetInt32(7), 
                            GenreNames = PopulateGameGenres(reader.GetInt32(0)) // Call the method to get genres
                        };
                        GameList.Add(game);
                    }
                }
            }
        }

        // Method responsible for populating the game genres
        private List<string> PopulateGameGenres(int GameID)
        {
            List<string> genres = new List<string>();
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                string cmdText = "SELECT ge.GenreName FROM Genre AS ge " +
                                 "JOIN GameGenre AS gg ON ge.GenreID = gg.GenreID " +
                                 "WHERE gg.GameID = @GameID";

                SqlCommand cmd = new SqlCommand(cmdText, conn);
                cmd.Parameters.AddWithValue("@GameID", GameID);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        genres.Add(reader.GetString(0));
                    }
                }
                return genres; // Return the genres
            }
        }

        public IActionResult OnPostDelete(int GameID)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();

                // Step 1: Remove linked genres first
                string deleteGenres = "DELETE FROM GameGenre WHERE GameID = @GameID";
                using (SqlCommand cmd1 = new SqlCommand(deleteGenres, conn))
                {
                    cmd1.Parameters.AddWithValue("@GameID", GameID);
                    cmd1.ExecuteNonQuery();
                }

                // Step 2: Now delete the game itself
                string deleteGame = "DELETE FROM Game WHERE GameID = @GameID";
                using (SqlCommand cmd2 = new SqlCommand(deleteGame, conn))
                {
                    cmd2.Parameters.AddWithValue("@GameID", GameID);
                    cmd2.ExecuteNonQuery();
                }
            }

            PopulateGameList(); // optional if you don't rely on RedirectToPage
            return RedirectToPage("BrowseGames");
        }

    }
}