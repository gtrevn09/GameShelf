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

        public List <GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        public List <int> SelectedGenreIDs { get; set; } = new List<int>();

        public void OnGet()
        {
            PopulateDeveloperList();
            PopulatePublisherList();
            PopulateGenreList();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "INSERT INTO Game (GameTitle, GameSummary, GameCoverImage, DateAdded, DeveloperID, PublisherID) " +
                                 "VALUES (@GameTitle, @GameSummary, @GameCoverImage, @DateAdded, @DeveloperID, @PublisherID); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@GameTitle", NewGame.GameTitle);
                    cmd.Parameters.AddWithValue("@GameSummary", NewGame.GameSummary);
                    cmd.Parameters.AddWithValue("@GameCoverImage", NewGame.GameCoverImage);
                    cmd.Parameters.AddWithValue("@DateAdded", DateTime.Now);
                    cmd.Parameters.AddWithValue("@DeveloperID", NewGame.DeveloperID);
                    cmd.Parameters.AddWithValue("@PublisherID", NewGame.PublisherID);
                    int rowsAffected = cmd.ExecuteNonQuery();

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
                PopulateDeveloperList();
                PopulatePublisherList();
                PopulateGenreList();
                return Page();
            }
        }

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
                    var defaultDeveloper = new SelectListItem();
                    defaultDeveloper.Value = "0";
                    defaultDeveloper.Text = "-Select a Developer-";
                    Developers.Insert(0, defaultDeveloper);
                }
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
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var publisher = new SelectListItem();
                        publisher.Value = reader["PublisherID"].ToString();
                        publisher.Text = reader["PublisherName"].ToString();
                        Publishers.Add(publisher);
                    }
                    var defaultPublisher = new SelectListItem();
                    defaultPublisher.Value = "0";
                    defaultPublisher.Text = "-Select a Publisher-";
                    Publishers.Insert(0, defaultPublisher);
                }
            }
        }
    }

    //public void onPost()
    //    {

    //    }

    public class GenreInfo
    {
        public int GenreID { get; set; }
        public string GenreName { get; set; }
        public bool IsSelected { get; set; }
    }
}
