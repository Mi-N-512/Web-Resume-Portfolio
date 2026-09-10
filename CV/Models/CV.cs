using System.Collections.Generic;

namespace CV.Models
{
    public class CVModel
    {
        public string Name { get; set; } = string.Empty;
        public string ProfessionalTitle { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string Portfolio { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;

        public List<WorkExperience> WorkExperiences { get; set; } = new();
        public List<Education> Educations { get; set; } = new();
        public List<string> TechnicalSkills { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
        public List<Strengths> Strengths { get; internal set; }
    }

    public class Project
    {
        public string ProjectName { get; set; } = string.Empty;
        public string GitHubLink { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
