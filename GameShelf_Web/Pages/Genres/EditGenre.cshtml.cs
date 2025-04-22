using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Genres
{
    [Authorize(Roles = "Admin")]
    public class EditGenreModel : PageModel
    {
        [BindProperty]
        public Genre CurrentGenre { get; set; } = new Genre();
        public void OnGet(int id)
        {
            PopulateGenreInfo(id);
        }

        public IActionResult OnPost(int id)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                    {
                        conn.Open();
                        string sql = "UPDATE Genre SET GenreName = @GenreName WHERE GenreID = @GenreID";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@GenreName", CurrentGenre.GenreName);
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
            return Page();
        }

        private void PopulateGenreInfo(object id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "SELECT GenreID, GenreName FROM Genre WHERE GenreID = @GenreID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@GenreID", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentGenre.GenreID = reader.GetInt32(0);
                                CurrentGenre.GenreName = reader.GetString(1);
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
