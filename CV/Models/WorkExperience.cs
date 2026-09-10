using Microsoft.AspNetCore.Mvc;

namespace CV.Models
{
    public class WorkExperience : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
        public List<string> Responsibilities { get; set; } = new();


    }
}
