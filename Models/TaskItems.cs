using TaskTeamManagementPortal.Data;
using TaskTeamManagementPortal.Models;

namespace TaskTeamManagementPortal.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public TaskItemPriority Priority { get; set; } = TaskItemPriority.Medium;
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Outstanding;

        public string CreatedById { get; set; } = string.Empty;
        public ApplicationUser? CreatedBy { get; set; }
        public string AssignedToId { get; set; } = string.Empty;
        public ApplicationUser? AssignedTo {  get; set; }
    }
}