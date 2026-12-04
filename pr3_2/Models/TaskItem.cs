using System;

namespace pr3_2.Models
{
    public class TaskItem
    {
        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int PriorityId { get; set; }
        public string PriorityName { get; set; }
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; }
        public int AssigneeId { get; set; }
        public string AssigneeFullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime DueDate { get; set; }
    }
}
