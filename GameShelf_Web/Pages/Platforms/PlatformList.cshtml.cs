using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Platforms
{
    public class PlatformListModel : PageModel
    {
        public List<Platform> PlatformList { get; set; } = new List<Platform>();

        public void OnGet()
        {
            PopulatePlatformList();
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (!User.IsInRole("Admin"))
                {
                    return RedirectToPage("PlatformList");
                }
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "DELETE FROM Platform WHERE PlatformID = @PlatformID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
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

        private void PopulatePlatformList()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();

                    string sql = @"
                        SELECT 
                            p.PlatformID, 
                            p.PlatformName, 
                            COUNT(g.GameID) AS GameCount
                        FROM Platform p
                        LEFT JOIN Game g ON p.PlatformID = g.PlatformID
                        GROUP BY p.PlatformID, p.PlatformName
                        ORDER BY p.PlatformName";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Platform platform = new Platform
                                {
                                    PlatformID = reader.GetInt32(0),
                                    PlatformName = reader.GetString(1),
                                    GameCount = reader.GetInt32(2)
                                };
                                PlatformList.Add(platform);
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
