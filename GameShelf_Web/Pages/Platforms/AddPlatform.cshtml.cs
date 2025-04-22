using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Platforms
{
    [Authorize(Roles = "Admin")]
    public class AddPlatformModel : PageModel
    {
        [BindProperty]
        public Platform NewPlatform { get; set; } = new Platform();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                    {
                        conn.Open();
                        string sql = @"
                            INSERT INTO Platform (PlatformName, PlatformManufacturer, PlatformYearFounded)
                            VALUES (@PlatformName, @PlatformManufacturer, @PlatformYearFounded)";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@PlatformName", NewPlatform.PlatformName);
                            cmd.Parameters.AddWithValue("@PlatformManufacturer", "Unknown");
                            cmd.Parameters.AddWithValue("@PlatformYearFounded", 0);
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
    }
}
