using System;
using System.Collections.Generic;

namespace TaskProjectTracker.Models
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public List<int> TaskIds { get; set; } = new List<int>();

        public Project()
        {
        }

        public Project(
            int id,
            string name,
            string description,
            DateTime startDate,
            DateTime endDate)
        {
            Id = id;
            Name = name;
            Description = description;
            StartDate = startDate;
            EndDate = endDate;
            TaskIds = new List<int>();
        }
    }
}