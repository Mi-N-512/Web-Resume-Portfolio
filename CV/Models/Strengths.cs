using Microsoft.AspNetCore.Mvc;

namespace CV.Models
{
    public class Strengths : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public string s_name { get; set; } = string.Empty;
        public string s_description { get; set; } = string.Empty;
    }
}
