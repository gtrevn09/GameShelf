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
    public class ProfileModel : PageModel
    {
        [BindProperty]
        public ProfileView UserProfile { get; set; } = new ProfileView();

        public void OnGet()
        {
            int userID = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            PopulateUserProfile(userID);
        }

        private void PopulateUserProfile(int userID)
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        SystemUserFirstName, 
                        SystemUserLastName, 
                        SystemUserUserName, 
                        SystemUserEmail, 
                        SystemUserProfileImage, 
                        LastLoginTime, 
                        UserTypeID 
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
                    UserProfile.UserName = reader.GetString(2);
                    UserProfile.Email = reader.GetString(3);
                    UserProfile.ProfileImageURL = reader.GetString(4);
                    UserProfile.LastLoginTime = reader.GetDateTime(5);
                    UserProfile.UserTypeID = reader.GetInt32(6);
                }
            }
        }
    }
}
