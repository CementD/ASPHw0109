using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class TemperatureConverterModel : PageModel
    {
        [BindProperty]

        public double Celsius { get; set; }
        public double Fahrenheit { get; set; }
        public void OnGet()
        {
        }

        public void OnPost()
        {
            if (Celsius != null)
            {
                Fahrenheit = (Celsius * 9 / 5) + 32;
            }
            else
            {
                Fahrenheit = 0;
            }
        }
    }
}
