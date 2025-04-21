using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GameShelf_Web.Pages.Genres
{
    public class AddGenreModel : PageModel
    {
        public Genre NewGenre { get; set; } = new Genre();
        public void OnGet()
        {
        }
    }
}
