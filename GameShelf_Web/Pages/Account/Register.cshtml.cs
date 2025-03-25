using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameShelf_Web.Pages.Account
{
    public class RegisterModel : PageModel
    {
        public Registration NewUser { get; set; }
        public void OnGet()
        {
            NewUser = new Registration();
            
        }

        public void OnPost()
        {

        }
    }
}
