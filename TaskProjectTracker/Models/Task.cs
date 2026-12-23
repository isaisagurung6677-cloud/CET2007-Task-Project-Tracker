using System;

namespace TaskProjectTracker.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Deadline { get; set; }
        public string Priority { get; set; } = "";
        public string Status { get; set; } = "";
        public string AssignedTo { get; set; } = "";

        public Task()
        {
        }

        public Task(
            int id,
            string title,
            string description,
            DateTime deadline,
            string priority,
            string status,
            string assignedTo)
        {
            Id = id;
            Title = title;
            Description = description;
            Deadline = deadline;
            Priority = priority;
            Status = status;
            AssignedTo = assignedTo;
        }
    }
}