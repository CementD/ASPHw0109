using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class QuotesModel : PageModel
    {
        private static readonly string[] Quotes =
        {
            "Секрет успіху — це почати.",
            "Вчитися ніколи не пізно.",
            "Кожна помилка — це крок до перемоги.",
            "Сьогодні — найкращий день, щоб почати.",
            "Мрій масштабно, працюй наполегливо."
        };
        public string RandomQuote { get; set; } = "";
        public void OnGet()
        {
            Random random = new Random();
            RandomQuote = Quotes[random.Next(Quotes.Length)];
        }
    }
}
