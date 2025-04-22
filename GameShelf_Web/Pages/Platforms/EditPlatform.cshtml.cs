using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Platforms
{
    [Authorize(Roles = "Admin")]
    public class EditPlatformModel : PageModel
    {
        [BindProperty]
        public Platform CurrentPlatform { get; set; } = new Platform();

        public void OnGet(int id)
        {
            PopulatePlatformInfo(id);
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
                        string sql = "UPDATE Platform SET PlatformName = @PlatformName WHERE PlatformID = @PlatformID";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@PlatformName", CurrentPlatform.PlatformName);
                            cmd.Parameters.AddWithValue("@PlatformID", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    return RedirectToPage("PlatformList");
                }
                catch
                {
                    throw;
                }
            }
            return Page();
        }

        private void PopulatePlatformInfo(object id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "SELECT PlatformID, PlatformName FROM Platform WHERE PlatformID = @PlatformID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@PlatformID", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentPlatform.PlatformID = reader.GetInt32(0);
                                CurrentPlatform.PlatformName = reader.GetString(1);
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
