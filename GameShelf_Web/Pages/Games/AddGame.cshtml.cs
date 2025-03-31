using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;

namespace GameShelf_Web.Pages.Games
{
    public class AddGameModel : PageModel
    {
        public Game NewGame { get; set; }
        public void OnGet()
        {
        }
    }
}
