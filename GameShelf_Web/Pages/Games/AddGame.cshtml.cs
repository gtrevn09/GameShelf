using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GameShelf_Web.Model;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GameShelf_Business;

namespace GameShelf_Web.Pages.Games
{
    [BindProperties]
    public class AddGameModel : PageModel
    {
        public Game NewGame { get; set; }
        public List<SelectListItem> Developers { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Publishers { get; set; } = new List<SelectListItem>();

        public List <GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        public List <int> SelectedGenreIDs { get; set; } = new List<int>();

        public void OnGet()
        {
            PopulateDeveloperList();
            //PopulatePublisherList();
        }

        private void PopulateDeveloperList()
        {
            using (SqlConnection conn = new SqlConnection(AppHelper.GetDBConnectionString()))
            {
                conn.Open();
                string sql = "SELECT DeveloperID, DeveloperName FROM Developer";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var developer = new SelectListItem();
                        developer.Value = reader["DeveloperID"].ToString();
                        developer.Text = reader["DeveloperName"].ToString();
                        Developers.Add(developer);
                    }
                }
            }
        }
    }

    public class GenreInfo
    {
        public int GenreID { get; set; }
        public string GenreName { get; set; }
        public bool IsSelected { get; set; }
    }
}
