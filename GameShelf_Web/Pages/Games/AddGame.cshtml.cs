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
        public Game NewGame { get; set; }

        public List<SelectListItem> Developers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Platforms { get; set; } = new List<SelectListItem>();

        public List<GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        public List<int> SelectedGenreIDs { get; set; } = new List<int>();

        public void OnGet()
        {
            PopulateDeveloperList();
            PopulatePublisherList();
            PopulateGenreList();
            PopulatePlatformList();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "INSERT INTO Game (GameTitle, GameSummary, GameCoverImage, DateAdded, DeveloperID, PublisherID, PlatformID) " +
                                 "VALUES (@GameTitle, @GameSummary, @GameCoverImage, @DateAdded, @DeveloperID, @PublisherID, @PlatformID); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@GameTitle", NewGame.GameTitle);
                    cmd.Parameters.AddWithValue("@GameSummary", NewGame.GameSummary);
                    cmd.Parameters.AddWithValue("@GameCoverImage", NewGame.GameCoverImage);
                    cmd.Parameters.AddWithValue("@DateAdded", DateTime.Now);
                    cmd.Parameters.AddWithValue("@DeveloperID", NewGame.DeveloperID);
                    cmd.Parameters.AddWithValue("@PublisherID", NewGame.PublisherID);
                    cmd.Parameters.AddWithValue("@PlatformID", NewGame.PlatformID);

                    int gameID = int.Parse(cmd.ExecuteScalar().ToString());

                    for (int i = 0; i < SelectedGenreIDs.Count; i++)
                    {
                        string sqlGenre = "INSERT INTO GameGenre (GameID, GenreID) VALUES (@GameID, @GenreID)";
                        SqlCommand cmdGenre = new SqlCommand(sqlGenre, conn);
                        cmdGenre.Parameters.AddWithValue("@GameID", gameID);
                        cmdGenre.Parameters.AddWithValue("@GenreID", SelectedGenreIDs[i]);
                        cmdGenre.ExecuteNonQuery();
                    }
                }
                return RedirectToPage("/Games/BrowseGames");
            }
            else
            {
                // Always repopulate dropdowns and checkboxes after failed post
                PopulateDeveloperList();
                PopulatePublisherList();
                PopulateGenreList();
                PopulatePlatformList();
                return Page();
            }
        }

        private void PopulateDeveloperList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT DeveloperID, DeveloperName FROM Developer";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Developers.Add(new SelectListItem
                    {
                        Value = reader["DeveloperID"].ToString(),
                        Text = reader["DeveloperName"].ToString()
                    });
                }

                Developers.Insert(0, new SelectListItem
                {
                    Value = "0",
                    Text = "-Select a Developer-"
                });
            }
        }

        private void PopulatePublisherList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT PublisherID, PublisherName FROM Publisher";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Publishers.Add(new SelectListItem
                    {
                        Value = reader["PublisherID"].ToString(),
                        Text = reader["PublisherName"].ToString()
                    });
                }

                Publishers.Insert(0, new SelectListItem
                {
                    Value = "0",
                    Text = "-Select a Publisher-"
                });
            }
        }

        private void PopulateGenreList()
        {
            Genres = new List<GenreInfo>(); // Ensure fresh list every time

            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT GenreID, GenreName FROM Genre";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Genres.Add(new GenreInfo
                    {
                        GenreID = int.Parse(reader["GenreID"].ToString()),
                        GenreName = reader["GenreName"].ToString(),
                        IsSelected = false
                    });
                }
            }
        }

        private void PopulatePlatformList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT PlatformID, PlatformName FROM Platform";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Platforms.Add(new SelectListItem
                    {
                        Value = reader["PlatformID"].ToString(),
                        Text = reader["PlatformName"].ToString()
                    });
                }

                Platforms.Insert(0, new SelectListItem
                {
                    Value = "0",
                    Text = "-Select a Platform-"
                });
            }
        }
    }

    public class GenreInfo
    {
        public int GenreID { get; set; }
        public string GenreName { get; set; }
        public bool IsSelected { get; set; }
    }
}
