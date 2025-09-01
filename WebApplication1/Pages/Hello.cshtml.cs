using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class HelloModel : PageModel
    {
        [BindProperty]
        public string UserName { get; set; } = "";
        public string Message { get; set; } = "";
        public string CurrentTime { get; set; } = "";
        public void OnGet()
        {
            CurrentTime = DateTime.Now.ToString("F");
        }

        public void OnPost()
        {
            if (!string.IsNullOrWhiteSpace(UserName))
            {
                Message = $"Hello, {UserName}!";
            }
            else
            {
                Message = "Please enter your name.";
            }
        }
    }
}
