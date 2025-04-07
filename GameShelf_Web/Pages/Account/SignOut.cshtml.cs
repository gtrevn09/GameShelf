using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameShelf_Web.Pages.Account
{
    public class SignOutModel : PageModel
    {
        public void OnGet()
        {
            //Deletes the authentication cookie and redirects to the sign-in page
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Redirect("/Account/SignIn");
        }
    }
}
