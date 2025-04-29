using GameShelf_Business;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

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

        public async Task<IActionResult> OnPostAsync()
        {
            int userID = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // Re-fetch email since it's view-only
            string emailFromDb = string.Empty;

            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();

                using (SqlCommand getEmailCmd = new SqlCommand("SELECT SystemUserEmail FROM SystemUser WHERE SystemUserID = @userID", conn))
                {
                    getEmailCmd.Parameters.AddWithValue("@userID", userID);
                    SqlDataReader reader = getEmailCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        emailFromDb = reader.GetString(0);
                    }
                    reader.Close();
                }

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
                cmd.Parameters.AddWithValue("@Email", emailFromDb);
                cmd.Parameters.AddWithValue("@ProfileImageURL", UserProfile.ProfileImageURL);
                cmd.Parameters.AddWithValue("@UserID", userID);

                cmd.ExecuteNonQuery();
            }

            // 🔄 Refresh cookie claims (especially ProfilePicturePath)
            var identity = (ClaimsIdentity)User.Identity;
            var claims = identity.Claims.ToList();

            // Remove old profile image claim if present
            var oldImageClaim = claims.FirstOrDefault(c => c.Type == "ProfilePicturePath");
            if (oldImageClaim != null)
                claims.Remove(oldImageClaim);

            // Add updated image claim
            claims.Add(new Claim("ProfilePicturePath", UserProfile.ProfileImageURL));

            var newIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var newPrincipal = new ClaimsPrincipal(newIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, newPrincipal);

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
