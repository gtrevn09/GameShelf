using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using GameShelf_Business;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace GameShelf_Web.Pages.Account
{
    public class SignInModel : PageModel
    {
        [BindProperty]
        public Login LoginUser { get; set; }

        public void OnGet()
        {
            LoginUser = new Login();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection connection = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    string cmdText = @"
                        SELECT SystemUserID, SystemUserPassword, SystemUserFirstName, UserTypeID, SystemUserProfileImage 
                        FROM SystemUser 
                        WHERE SystemUserUserName = @username";

                    SqlCommand cmd = new SqlCommand(cmdText, connection);
                    cmd.Parameters.AddWithValue("@username", LoginUser.Username);

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        string passwordHash = reader.GetString(1);

                        if (AppHelper.VerifyPassword(LoginUser.Password, passwordHash))
                        {
                            int userId = reader.GetInt32(0);
                            string firstName = reader.GetString(2);
                            int userTypeId = reader.GetInt32(3);
                            string profileImagePath = reader.GetString(4);
                            string roleName = userTypeId == 1 ? "Admin" : "User";

                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Name, LoginUser.Username),
                                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                                new Claim("SystemUserID", userId.ToString()),
                                new Claim(ClaimTypes.GivenName, firstName),
                                new Claim(ClaimTypes.Role, roleName),
                                new Claim("ProfilePicturePath", profileImagePath)
                            };

                            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var principal = new ClaimsPrincipal(identity);

                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                            UpdateUserLoginTime(userId);

                            return RedirectToPage("/Account/Profile");
                        }
                        else
                        {
                            ModelState.AddModelError("LoginError", "Invalid credentials.");
                            return Page();
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("LoginError", "Invalid credentials.");
                        return Page();
                    }
                }
            }

            return Page();
        }

        private void UpdateUserLoginTime(int userId)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "UPDATE SystemUser SET LastLoginTime = @lastLoginTime WHERE SystemUserID = @userID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@lastLoginTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@userID", userId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
