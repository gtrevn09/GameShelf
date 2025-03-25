using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using System.ComponentModel.DataAnnotations;

namespace GameShelf_Web.Pages.Account
{
    public class SignInModel : PageModel
    {
        public SignIn Input { get; set; }

        public void OnGet()
        {
        }
    }
}
