using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class RandomNumberModel : PageModel
    {
        public int RandomNumber { get; set; }
        public void OnGet()
        {
            Random random = new Random();
            RandomNumber = random.Next(1, 101);
        }
    }
}
