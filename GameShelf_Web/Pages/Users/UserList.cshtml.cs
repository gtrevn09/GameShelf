using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using GameShelf_Business;

namespace GameShelf_Web.Pages.Users
{
    [Authorize(Roles = "Admin")]
    public class UserListModel : PageModel
    {
        public List<User> UserList { get; set; } = new List<User>();
        public int CurrentUserID { get; set; }

        [TempData]
        public string? AccessDeniedMessage { get; set; }

        public void OnGet()
        {
            CurrentUserID = int.Parse(User.FindFirst("SystemUserID")?.Value ?? "0");
            PopulateUserList();
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (!User.IsInRole("Admin"))
                {
                    AccessDeniedMessage = "Access denied.";
                    return RedirectToPage("/Users/UserList");
                }

                int currentUserId = int.Parse(User.FindFirst("SystemUserID")?.Value ?? "0");
                if (id == currentUserId)
                {
                    AccessDeniedMessage = "You cannot delete yourself.";
                    return RedirectToPage("/Users/UserList");
                }

                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = "DELETE FROM SystemUser WHERE SystemUserID = @UserID";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToPage("/Users/UserList");
            }
            catch
            {
                throw;
            }
        }

        private void PopulateUserList()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    conn.Open();
                    string sql = @"
                        SELECT SystemUserID, SystemUserUserName, UserTypeID
                        FROM SystemUser
                        ORDER BY SystemUserUserName ASC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                User user = new User
                                {
                                    UserID = reader.GetInt32(0),
                                    UserName = reader.GetString(1),
                                    UserTypeID = reader.GetInt32(2)
                                };
                                UserList.Add(user);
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
