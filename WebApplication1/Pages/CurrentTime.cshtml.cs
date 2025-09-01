using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class CurrentTimeModel : PageModel
    {
        public string CurrentDateTime { get; set; } = "";
        public void OnGet()
        {
            CurrentDateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
}
