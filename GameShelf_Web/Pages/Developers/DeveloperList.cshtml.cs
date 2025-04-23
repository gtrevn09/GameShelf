using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Developers
{
    public class DeveloperListModel : PageModel
    {
        public List<Developer> DeveloperList { get; set; } = new List<Developer>();

        [TempData]
        public string? AccessDeniedMessage { get; set; }

        public void OnGet()
        {
            PopulateDeveloperList();
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (!User.IsInRole("Admin"))
                {
                    return RedirectToPage("DeveloperList");
                }
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM Game WHERE DeveloperID = @DeveloperID";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@DeveloperID", id);
                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            AccessDeniedMessage = "Cannot delete developer — they are still linked to one or more games.";
                            return RedirectToPage("DeveloperList");
                        }
                    }

                    string sql = "DELETE FROM Developer WHERE DeveloperID = @DeveloperID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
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

        private void PopulateDeveloperList()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();

                    string sql = @"
                SELECT 
                    d.DeveloperID, 
                    d.DeveloperName, 
                    COUNT(g.GameID) AS GameCount
                FROM Developer d
                LEFT JOIN Game g ON d.DeveloperID = g.DeveloperID
                GROUP BY d.DeveloperID, d.DeveloperName
                ORDER BY COUNT(g.GameID) DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Developer developer = new Developer
                                {
                                    DeveloperID = reader.GetInt32(0),
                                    DeveloperName = reader.GetString(1),
                                    DeveloperCount = reader.GetInt32(2)
                                };
                                DeveloperList.Add(developer);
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
