using Microsoft.AspNetCore.Mvc;

namespace CV.Models
{
    public class Education : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public string Degree { get; set; } = string.Empty;
        public string Institution { get; set; } = string.Empty;
        public string YearCompleted { get; set; } = string.Empty;
    }
}
