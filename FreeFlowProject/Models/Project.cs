namespace FreeFlowProject.Models
{
    public class Project
    {
        public int Id { get; set; }
        // Yanına = string.Empty; eklendi hata almamak icin
        public string ProjectName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public DateTime Deadline { get; set; }
        public decimal Fee { get; set; }
        public string Status { get; set; } = string.Empty;

        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
