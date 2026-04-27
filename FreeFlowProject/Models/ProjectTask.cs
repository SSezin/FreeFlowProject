namespace FreeFlowProject.Models
{
    public class ProjectTask
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public int ProjectId { get; set; }
    }
}
