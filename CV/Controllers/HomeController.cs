using Microsoft.AspNetCore.Mvc;
using CV.Models;
using System.Collections.Generic;

namespace CV.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var cvModel = new CVModel
            {
                Name = "Sample Developer",
                ProfessionalTitle = "Sample content",
                Email = "person@example.invalid",
                Phone = "Not provided",
                Location = "Example City",
                LinkedIn = "https://example.invalid",
                Portfolio = "https://example.invalid",
                Summary = "Sample content" +
                          "Sample content" +
                          "Sample content" +
                          "Sample content" +
                          "Sample content",

                WorkExperiences = new List<WorkExperience>(),

                Educations = new List<Education>
                {
                    new Education
                    {
                        Degree = "Sample content",
                        Institution = "Sample content",
                        YearCompleted = "Sample content"
                    },
                    new Education
                    {
                        Degree = "Sample content",
                        Institution = "Sample content",
                        YearCompleted = "Sample content"
                    }
                },

                TechnicalSkills = new List<string>
                {
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content",
                    "Sample content"
                },


                Projects = new List<Project>(),

                Strengths = new List<Strengths>
                {
                    new Strengths { s_name = "Sample content", s_description = "Sample content" },
                    new Strengths { s_name = "Sample content", s_description = "Sample content" },
                    new Strengths { s_name = "Sample content", s_description = "Sample content" },
                    new Strengths { s_name = "Sample content", s_description = "Sample content" }
                }
            };

            return View(cvModel); // Pass the populated model to the view
        }
    }
}

/*code assested by chatGPT and codeium*/