using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GameShelf_Web.Pages.Account
{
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
                string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=GameShelf;Trusted_Connection=True;";
                SqlConnection connection = new SqlConnection(connectionString);
                // 2. create sql query to insert
                string cmdText = "INSERT INTO SystemUser (SystemUserUserName, SystemUserFirstName, SystemUserLastName, SystemUserEmail, SystemUserPassword) VALUES (@UserName, @FirstName, @LastName, @Email, @Password)";
                SqlCommand command = new SqlCommand(cmdText, connection);
                command.Parameters.AddWithValue("@UserName", NewUser.UserName);
                command.Parameters.AddWithValue("@FirstName", NewUser.FirstName);
                command.Parameters.AddWithValue("@LastName", NewUser.LastName);
                command.Parameters.AddWithValue("@Email", NewUser.Email);
                command.Parameters.AddWithValue("@Password", NewUser.Password);
                // 3. execute query
                connection.Open();
                command.ExecuteNonQuery();
                // 4. close connection

                connection.Close();

                //redirect to login page
                return RedirectToPage("SignIn");
            }
            else
            {
                return Page();
                //return to registration page
            }
        }
    }
}
