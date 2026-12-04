using System;

namespace pr3_2.Models
{
    public class ProjectItem
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string StatusName { get; set; }
        public DateTime StartDate { get; set; }
        public string ManagerFullName { get; set; }
        public string ImagePath { get; set; }
        public int TotalTasksCount { get; set; }
        public int? DaysToNearestDeadline { get; set; }
    }
}
