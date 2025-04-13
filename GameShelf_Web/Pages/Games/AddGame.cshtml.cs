using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GameShelf_Business;
using Microsoft.AspNetCore.Authorization;

namespace GameShelf_Web.Pages.Games
{
    [Authorize]
    [BindProperties]
    public class AddGameModel : PageModel
    {
        // Holds the data for the new game being added
        public Game NewGame { get; set; }

        // Lists to populate the drop-down menus for developers, publishers, and platforms
        public List<SelectListItem> Developers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Platforms { get; set; } = new List<SelectListItem>(); // Added Platforms dropdown

        // List of available genres and a list of selected genre IDs
        public List<GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        public List<int> SelectedGenreIDs { get; set; } = new List<int>();

        // Populates drop-down lists when the page is first loaded
        public void OnGet()
        {
            PopulateDeveloperList();
            PopulatePublisherList();
            PopulateGenreList();
            PopulatePlatformList(); // Populate Platforms list
        }

        // Handles the submission of the Add Game form
        public IActionResult OnPost()
        {
            // Checks if the form data is valid before proceeding
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    // SQL query to insert the game data and retrieve the newly inserted game ID
                    string sql = "INSERT INTO Game (GameTitle, GameSummary, GameCoverImage, DateAdded, DeveloperID, PublisherID, PlatformID) " +
                                 "VALUES (@GameTitle, @GameSummary, @GameCoverImage, @DateAdded, @DeveloperID, @PublisherID, @PlatformID); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Binding user input to SQL command parameters to prevent SQL injection
                    cmd.Parameters.AddWithValue("@GameTitle", NewGame.GameTitle);
                    cmd.Parameters.AddWithValue("@GameSummary", NewGame.GameSummary);
                    cmd.Parameters.AddWithValue("@GameCoverImage", NewGame.GameCoverImage);
                    cmd.Parameters.AddWithValue("@DateAdded", DateTime.Now);
                    cmd.Parameters.AddWithValue("@DeveloperID", NewGame.DeveloperID);
                    cmd.Parameters.AddWithValue("@PublisherID", NewGame.PublisherID);
                    cmd.Parameters.AddWithValue("@PlatformID", NewGame.PlatformID); // Added PlatformID parameter

                    int gameID = int.Parse(cmd.ExecuteScalar().ToString());

                    // Loop through each selected genre ID and add a record linking the game to its genres
                    for (int i = 0; i < SelectedGenreIDs.Count; i++)
                    {
                        string sqlGenre = "INSERT INTO GameGenre (GameID, GenreID) VALUES (@GameID, @GenreID)";
                        SqlCommand cmdGenre = new SqlCommand(sqlGenre, conn);
                        cmdGenre.Parameters.AddWithValue("@GameID", gameID);
                        cmdGenre.Parameters.AddWithValue("@GenreID", SelectedGenreIDs[i]);
                        cmdGenre.ExecuteNonQuery();
                    }
                }
                // Redirects to the BrowseGames page upon successful submission
                return RedirectToPage("/Games/BrowseGames");
            }
            else
            {
                // Reloads the drop-down lists if the form submission fails validation
                PopulateDeveloperList();
                PopulatePublisherList();
                PopulateGenreList();
                PopulatePlatformList(); // Ensure Platforms list is reloaded
                return Page();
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
                        var developer = new SelectListItem();
                        developer.Value = reader["DeveloperID"].ToString();
                        developer.Text = reader["DeveloperName"].ToString();
                        Developers.Add(developer);
                    }
                    // Adds a default option to prompt the user to select a developer
                    var defaultDeveloper = new SelectListItem();
                    defaultDeveloper.Value = "0";
                    defaultDeveloper.Text = "-Select a Developer-";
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
                        var publisher = new SelectListItem();
                        publisher.Value = reader["PublisherID"].ToString();
                        publisher.Text = reader["PublisherName"].ToString();
                        Publishers.Add(publisher);
                    }
                    // Adds a default option to prompt the user to select a publisher
                    var defaultPublisher = new SelectListItem();
                    defaultPublisher.Value = "0";
                    defaultPublisher.Text = "-Select a Publisher-";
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
                        var genre = new GenreInfo();
                        genre.GenreID = int.Parse(reader["GenreID"].ToString());
                        genre.GenreName = reader["GenreName"].ToString();
                        genre.IsSelected = false;
                        Genres.Add(genre);
                    }
                }
            }
        }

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
                        var platform = new SelectListItem();
                        platform.Value = reader["PlatformID"].ToString();
                        platform.Text = reader["PlatformName"].ToString();
                        Platforms.Add(platform);
                    }
                    // Adds a default option to prompt the user to select a platform
                    var defaultPlatform = new SelectListItem();
                    defaultPlatform.Value = "0";
                    defaultPlatform.Text = "-Select a Platform-";
                    Platforms.Insert(0, defaultPlatform);
                }
            }
        }
    }

    // Represents genre
    public class GenreInfo
    {
        public int GenreID { get; set; }
        public string GenreName { get; set; }
        public bool IsSelected { get; set; }
    }
}