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

        [TempData]
        public string? AccessDeniedMessage { get; set; }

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

                    // Check if any games are linked to this platform
                    string checkSql = "SELECT COUNT(*) FROM Game WHERE PlatformID = @PlatformID";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@PlatformID", id);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            AccessDeniedMessage = "Cannot delete platform — it is still linked to one or more games.";
                            return RedirectToPage("PlatformList");
                        }
                    }

                    // Safe to delete
                    string deleteSql = "DELETE FROM Platform WHERE PlatformID = @PlatformID";
                    using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@PlatformID", id);
                        deleteCmd.ExecuteNonQuery();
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
                        ORDER BY COUNT(g.GameID) DESC";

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
