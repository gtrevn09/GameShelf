using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Developers
{
    [Authorize(Roles = "Admin")]
    public class AddDeveloperModel : PageModel
    {
        [BindProperty]
        public Developer NewDeveloper { get; set; } = new Developer();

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
                        string sql = "INSERT INTO Developer (DeveloperName) VALUES (@DeveloperName)";
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@DeveloperName", NewDeveloper.DeveloperName);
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
    }
}
