using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GameShelf_Business;

namespace GameShelf_Web.Pages.Games
{
    public class EditGameModel : PageModel
    {
        [BindProperty]
        public Game Game { get; set; } // Binds game details from the form

        public List<SelectListItem> Developers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Platforms { get; set; } = new List<SelectListItem>();

        public void OnGet(int GameID)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT * FROM Game WHERE GameID = @GameID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@GameID", GameID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    Game = new Game
                    {
                        GameID = GameID,
                        GameTitle = reader["GameTitle"].ToString(),
                        GameSummary = reader["GameSummary"].ToString(),
                        GameCoverImage = reader["GameCoverImage"].ToString(),
                        DeveloperID = int.Parse(reader["DeveloperID"].ToString()),
                        PublisherID = int.Parse(reader["PublisherID"].ToString()),
                        PlatformID = int.Parse(reader["PlatformID"].ToString())
                    };
                }
            }

            PopulateDeveloperList();
            PopulatePublisherList();
            PopulatePlatformList();
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "UPDATE Game SET GameTitle = @GameTitle, GameSummary = @GameSummary, GameCoverImage = @GameCoverImage, " +
                                 "DeveloperID = @DeveloperID, PublisherID = @PublisherID, PlatformID = @PlatformID WHERE GameID = @GameID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@GameID", Game.GameID);
                    cmd.Parameters.AddWithValue("@GameTitle", Game.GameTitle);
                    cmd.Parameters.AddWithValue("@GameSummary", Game.GameSummary);
                    cmd.Parameters.AddWithValue("@GameCoverImage", Game.GameCoverImage);
                    cmd.Parameters.AddWithValue("@DeveloperID", Game.DeveloperID);
                    cmd.Parameters.AddWithValue("@PublisherID", Game.PublisherID);
                    cmd.Parameters.AddWithValue("@PlatformID", Game.PlatformID);

                    cmd.ExecuteNonQuery();
                }
                return RedirectToPage("/Games/BrowseGames");
            }

            PopulateDeveloperList();
            PopulatePublisherList();
            PopulatePlatformList();
            return Page();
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
            }
        }
    }
}