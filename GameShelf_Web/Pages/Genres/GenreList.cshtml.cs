using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Genres
{
    public class GenreListModel : PageModel
    {
        public List<Genre> GenreList { get; set; } = new List<Genre>();

        [TempData]
        public string? AccessDeniedMessage { get; set; }

        public void OnGet()
        {
            PopulateGenreList();
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (!User.IsInRole("Admin"))
                {
                    return RedirectToPage("/Genres/GenreList");
                }

                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM GameGenre WHERE GenreID = @GenreID";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@GenreID", id);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            AccessDeniedMessage = "Cannot delete genre — it is still linked to one or more games.";
                            return RedirectToPage("GenreList");
                        }
                    }

                    string sql = "DELETE FROM Genre WHERE GenreID = @GenreID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@GenreID", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToPage("GenreList");
            }
            catch
            {
                throw;
            }
        }

        private void PopulateGenreList()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();

                    string sql = @"
                        SELECT 
                            g.GenreID, 
                            g.GenreName, 
                            COUNT(gg.GameID) AS GameCount
                        FROM Genre g
                        LEFT JOIN GameGenre gg ON g.GenreID = gg.GenreID
                        GROUP BY g.GenreID, g.GenreName
                        ORDER BY COUNT(gg.GameID) DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Genre genre = new Genre
                                {
                                    GenreID = reader.GetInt32(0),
                                    GenreName = reader.GetString(1),
                                    GameCount = reader.GetInt32(2)
                                };
                                GenreList.Add(genre);
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
