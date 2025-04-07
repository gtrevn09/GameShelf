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
    // Razor PageModel class for handling sign-in functionality
    public class SignInModel : PageModel
    {
        // Property to bind the login data from the form
        [BindProperty]
        public Login LoginUser { get; set; }

        // Method to handle GET requests to the Sign-In page
        public void OnGet()
        {
            // Initialize the LoginUser object when the page is first loaded
            LoginUser = new Login();
        }

        // Method to handle POST requests when the user submits the login form
        public IActionResult OnPost()
        {
            // Check if the submitted data is valid according to the model
            if (ModelState.IsValid)
            {
                // Open a connection to the database to validate the user
                using (SqlConnection connection = new SqlConnection(AppHelper.GetDBConnectionString()))
                {
                    // SQL query to retrieve the hashed password of the user from the database
                    string cmdText = "SELECT SystemUserID, SystemUserPassword, SystemUserFirstName from SystemUser where SystemUserUserName = @username";
                    SqlCommand cmd = new SqlCommand(cmdText, connection);

                    // Add the username parameter to the SQL command to prevent SQL injection
                    cmd.Parameters.AddWithValue("@username", LoginUser.Username);

                    // Open the connection to the database
                    connection.Open();

                    // Execute the SQL command and obtain a reader to read the result set
                    SqlDataReader reader = cmd.ExecuteReader();

                    // Check if the reader has any rows, meaning the user exists
                    if (reader.HasRows)
                    {
                        // Move the reader to the first row
                        reader.Read();

                        // Get the hashed password from the first column of the result set
                        string passwordHash = reader.GetString(1);

                        // Verify the entered password against the stored hash
                        if (AppHelper.VerifyPassword(LoginUser.Password, passwordHash))
                        {

                            //create a user name claim
                            Claim userNameClaim = new Claim(ClaimTypes.Name, LoginUser.Username);
                            //create userID claim
                            Claim userIDClaim = new Claim(ClaimTypes.NameIdentifier, reader.GetInt32(0).ToString());
                            //create name claim
                            Claim nameClaim = new Claim(ClaimTypes.GivenName, reader.GetString(2));

                            //create list of claims
                            List<Claim> claims = new List<Claim> { userNameClaim, userIDClaim, nameClaim };

                            //create identity
                            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                            //create claims principal
                            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                            //sign in user
                            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                            // Update the last login time in the database
                            UpdateUserLoginTime(reader.GetInt32(0));

                            // Password is correct, redirect the user to the profile page
                            return RedirectToPage("/Account/Profile");
                        }
                        else
                        {
                            // Password does not match, add an error message to the model state
                            ModelState.AddModelError("LoginError", "Invalid credentials.");
                            return Page();
                        }
                    }
                    else
                    {
                        // Username not found, add an error message to the model state
                        ModelState.AddModelError("LoginError", "Invalid credentials.");
                        return Page();
                    }
                }
            }
            else
            {
                // Return to the page if the model state is invalid (e.g., missing fields)
                return Page();
            }
        }

        //simply update time of last login
        private void UpdateUserLoginTime(int v)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "UPDATE SystemUser SET LastLoginTime = @lastLoginTime WHERE SystemUserID = @userID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@lastLoginTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@userID", v);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
