using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using GameShelf_Business;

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
                    string cmdText = "SELECT SYSTEMUSERPASSWORD FROM SYSTEMUSER WHERE SYSTEMUSERUSERNAME = @username";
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
                        string passwordHash = reader.GetString(0);

                        // Verify the entered password against the stored hash
                        if (AppHelper.VerifyPassword(LoginUser.Password, passwordHash))
                        {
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
    }
}
