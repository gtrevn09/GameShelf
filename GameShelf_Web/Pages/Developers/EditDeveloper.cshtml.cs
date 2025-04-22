using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Developers
{
    [Authorize(Roles = "Admin")]
    public class EditDeveloperModel : PageModel
    {
        [BindProperty]
        public Developer CurrentDeveloper { get; set; } = new Developer();
        public void OnGet(int id)
        {
            PopulateDeveloperInfo(id);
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
                        string sql = "UPDATE Developer SET DeveloperName = @DeveloperName WHERE DeveloperID = @DeveloperID";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@DeveloperName", CurrentDeveloper.DeveloperName);
                            cmd.Parameters.AddWithValue("@DeveloperID", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    return RedirectToPage("DeveloperList");
                }
                catch
                {
                    throw;
                }
            }
            return Page();
        }

        private void PopulateDeveloperInfo(object id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "SELECT DeveloperID, DeveloperName FROM Developer WHERE DeveloperID = @DeveloperID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@DeveloperID", id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentDeveloper.DeveloperID = reader.GetInt32(0);
                                CurrentDeveloper.DeveloperName = reader.GetString(1);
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
