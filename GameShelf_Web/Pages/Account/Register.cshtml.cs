using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient; //sql
using GameShelf_Business;
namespace GameShelf_Web.Pages.Account
{
    // testing
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public Registration NewUser { get; set; }
        public void OnGet()
        {
            NewUser = new Registration();
        }

        public IActionResult OnPost()
        {
            //validate user input
            if (ModelState.IsValid)
            {
                //save user to database
                // 1. create connection to database
            

                using (SqlConnection connection = new SqlConnection(AppHelper.GetDBConnectionString())) // conntection
                {
                    // 2. create sql query to insert
                    string cmdText = "INSERT INTO SystemUser (SystemUserUserName, SystemUserFirstName, SystemUserLastName, SystemUserEmail, SystemUserPassword, SystemUserProfileImage, UserTypeID) VALUES (@UserName, @FirstName, @LastName, @Email, @Password, @ProfileImage, 2)";
                    SqlCommand command = new SqlCommand(cmdText, connection); // build connection
                    command.Parameters.AddWithValue("@UserName", NewUser.UserName);
                    command.Parameters.AddWithValue("@FirstName", NewUser.FirstName);
                    command.Parameters.AddWithValue("@LastName", NewUser.LastName);
                    command.Parameters.AddWithValue("@Email", NewUser.Email);
                    command.Parameters.AddWithValue("@Password", AppHelper.GeneratePasswordHash(NewUser.Password));
                    command.Parameters.AddWithValue("@ProfileImage", "/NewFolder1/Sample_User_Icon.png");
                    // 3. execute query
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                //redirect to login page
                return RedirectToPage("/Account/SignIn");
            }
            else
            {
                return Page();
                //return to registration page
            }
        }
    }
}
