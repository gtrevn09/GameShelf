using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Games
{
    [Authorize]
    [BindProperties]
    public class EditGameModel : PageModel
    {
        // Holds the data for the game being edited
        public Game CurrentGame { get; set; }

        // Lists to populate the drop-down menus for developers, publishers, and platforms
        public List<SelectListItem> Developers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Platforms { get; set; } = new List<SelectListItem>(); // Added Platforms dropdown

        // List of available genres and a list of selected genre IDs
        public List<GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        public List<int> SelectedGenreIDs { get; set; } = new List<int>();

        public void OnGet(int id)
        {
            // Populate lists
            PopulateGameDetails(id);
            PopulateDeveloperList();
            PopulatePublisherList();
            PopulatePlatformList();
            SelectedGenreIDs = PopulateSelectedGenreIDS(id);
            PopulateGenreList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                // Repopulate lists so the page reloads correctly if model state is invalid
                PopulateDeveloperList();
                PopulatePublisherList();
                PopulatePlatformList();
                PopulateGenreList();
                return Page();
            }

            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();

                // Update game table when edits are made
                string updateSql = @"UPDATE Game SET 
                                        GameTitle = @GameTitle,
                                        GameSummary = @GameSummary,
                                        GameCoverImage = @GameCoverImage,
                                        DeveloperID = @DeveloperID,
                                        PublisherID = @PublisherID,
                                        PlatformID = @PlatformID
                                     WHERE GameID = @GameID";

                SqlCommand updateCmd = new SqlCommand(updateSql, conn);
                updateCmd.Parameters.AddWithValue("@GameID", CurrentGame.GameID);
                updateCmd.Parameters.AddWithValue("@GameTitle", CurrentGame.GameTitle);
                updateCmd.Parameters.AddWithValue("@GameSummary", CurrentGame.GameSummary);
                updateCmd.Parameters.AddWithValue("@GameCoverImage", CurrentGame.GameCoverImage);
                updateCmd.Parameters.AddWithValue("@DeveloperID", CurrentGame.DeveloperID);
                updateCmd.Parameters.AddWithValue("@PublisherID", CurrentGame.PublisherID);
                updateCmd.Parameters.AddWithValue("@PlatformID", CurrentGame.PlatformID);
                updateCmd.ExecuteNonQuery();

                // Delete old genres
                SqlCommand deleteGenresCmd = new SqlCommand("DELETE FROM GameGenre WHERE GameID = @GameID", conn);
                deleteGenresCmd.Parameters.AddWithValue("@GameID", CurrentGame.GameID);
                deleteGenresCmd.ExecuteNonQuery();

                // Insert new genres
                foreach (int genreID in SelectedGenreIDs)
                {
                    SqlCommand insertGenreCmd = new SqlCommand("INSERT INTO GameGenre (GameID, GenreID) VALUES (@GameID, @GenreID)", conn);
                    insertGenreCmd.Parameters.AddWithValue("@GameID", CurrentGame.GameID);
                    insertGenreCmd.Parameters.AddWithValue("@GenreID", genreID);
                    insertGenreCmd.ExecuteNonQuery();
                }
            }

            return RedirectToPage("/Games/BrowseGames");
        }

        private List<int> PopulateSelectedGenreIDS(int id)
        {
            List<int> selectedGenreIDs = new List<int>();
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                string query = "SELECT GenreID FROM GameGenre WHERE GameID = @GameID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GameID", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        selectedGenreIDs.Add(reader.GetInt32(0));
                    }
                }
            }
            return selectedGenreIDs;
        }

        private void PopulateGameDetails(int id)
        {
            using (SqlConnection connection = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                string query = "SELECT GameID, GameTitle, GameSummary, GameCoverImage, DeveloperID, PublisherID, PlatformID " +
                               "FROM Game WHERE GameID = @GameID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@GameID", id);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        CurrentGame = new Game
                        {
                            GameID = reader.GetInt32(0),
                            GameTitle = reader.GetString(1),
                            GameSummary = reader.GetString(2),
                            GameCoverImage = reader.GetString(3),
                            DeveloperID = reader.GetInt32(4),
                            PublisherID = reader.GetInt32(5),
                            PlatformID = reader.GetInt32(6)
                        };
                    }
                }
            }
        }

        // Retrieves the list of developers from the database and populates the Developers list
        private void PopulateDeveloperList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT DeveloperID, DeveloperName FROM Developer";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var developer = new SelectListItem
                        {
                            Value = reader["DeveloperID"].ToString(),
                            Text = reader["DeveloperName"].ToString()
                        };
                        Developers.Add(developer);
                    }
                    // Adds a default option to prompt the user to select a developer
                    var defaultDeveloper = new SelectListItem
                    {
                        Value = "0",
                        Text = "-Select a Developer-"
                    };
                    Developers.Insert(0, defaultDeveloper);
                }
            }
        }

        // Retrieves the list of publishers from the database and populates the Publishers list
        private void PopulatePublisherList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT PublisherID, PublisherName FROM Publisher";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var publisher = new SelectListItem
                        {
                            Value = reader["PublisherID"].ToString(),
                            Text = reader["PublisherName"].ToString()
                        };
                        Publishers.Add(publisher);
                    }
                    // Adds a default option to prompt the user to select a publisher
                    var defaultPublisher = new SelectListItem
                    {
                        Value = "0",
                        Text = "-Select a Publisher-"
                    };
                    Publishers.Insert(0, defaultPublisher);
                }
            }
        }

        // Retrieves a list of genres from the database and populates the Genres list
        private void PopulateGenreList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT GenreID, GenreName FROM Genre";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var genre = new GenreInfo
                        {
                            GenreID = int.Parse(reader["GenreID"].ToString()),
                            GenreName = reader["GenreName"].ToString()
                        };
                        Genres.Add(genre);
                        if (SelectedGenreIDs.Contains(genre.GenreID))
                        {
                            genre.IsSelected = true; // Mark the genre as selected if it exists in the selected IDs
                        }
                        else
                        {
                            genre.IsSelected = false; // Mark the genre as not selected
                        }
                    }
                }
            }
        } // Correctly added closing bracket for PopulateGenreList

        // Retrieves the list of platforms from the database and populates the Platforms list
        private void PopulatePlatformList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT PlatformID, PlatformName FROM Platform";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var platform = new SelectListItem
                        {
                            Value = reader["PlatformID"].ToString(),
                            Text = reader["PlatformName"].ToString()
                        };
                        Platforms.Add(platform);
                    }
                    // Adds a default option to prompt the user to select a platform
                    var defaultPlatform = new SelectListItem
                    {
                        Value = "0",
                        Text = "-Select a Platform-"
                    };
                    Platforms.Insert(0, defaultPlatform);
                }
            }
        }
    }
}
