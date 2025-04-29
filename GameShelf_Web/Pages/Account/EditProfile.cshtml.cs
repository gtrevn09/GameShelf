using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace GameShelf_Web.Pages.Account
{
    [Authorize]
    public class EditProfileModel : PageModel
    {
        [BindProperty]
        public ProfileView UserProfile { get; set; } = new ProfileView();

        public void OnGet()
        {
            int userID = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            LoadUserProfile(userID);
        }

        public IActionResult OnPost()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            int userID = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = @"
            UPDATE SystemUser 
            SET 
                SystemUserFirstName = @FirstName,
                SystemUserLastName = @LastName,
                SystemUserEmail = @Email,
                SystemUserProfileImage = @ProfileImageURL
            WHERE SystemUserID = @UserID";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirstName", UserProfile.FirstName);
                cmd.Parameters.AddWithValue("@LastName", UserProfile.LastName);
                cmd.Parameters.AddWithValue("@Email", UserProfile.Email);
                cmd.Parameters.AddWithValue("@ProfileImageURL", UserProfile.ProfileImageURL);
                cmd.Parameters.AddWithValue("@UserID", userID);

                cmd.ExecuteNonQuery();
            }

            return RedirectToPage("/Account/Profile");
        }


        private void LoadUserProfile(int userID)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = @"
                    SELECT 
                        SystemUserFirstName, 
                        SystemUserLastName, 
                        SystemUserEmail, 
                        SystemUserProfileImage
                    FROM SystemUser 
                    WHERE SystemUserID = @userID";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userID", userID);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    UserProfile.FirstName = reader.GetString(0);
                    UserProfile.LastName = reader.GetString(1);
                    UserProfile.Email = reader.GetString(2);
                    UserProfile.ProfileImageURL = reader.GetString(3);
                }
            }
        }
    }
}
