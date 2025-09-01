using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ContactModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; } = "";

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Message { get; set; } = "";

        public string ThankYouMessage { get; set; } = "";

        public void OnPost()
        {
            if (!string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Message))
            {
                ThankYouMessage = $"Thank you, {Name}, for reaching out! Your message was sent!";
            }
            else
            {
                ThankYouMessage = "Please fill in all fields.";
            }
        }
    }
}
