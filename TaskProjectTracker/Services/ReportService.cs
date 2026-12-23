using System;
using System.Collections.Generic;
using System.Linq;
using TaskProjectTracker.Interfaces;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Services
{
    public class ReportService : IReportGenerator
    {
        public void GenerateReport(List<TaskItem> tasks)
        {
            Console.WriteLine("\n========== TASK REPORT ==========");

            if (tasks == null || tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
                return;
            }

            int completed = tasks.Count(t =>
                string.Equals(t.Status?.Trim(), "Completed",
                StringComparison.OrdinalIgnoreCase));

            int inProgress = tasks.Count(t =>
                string.Equals(t.Status?.Trim(), "In Progress",
                StringComparison.OrdinalIgnoreCase));

            int toDo = tasks.Count(t =>
                string.Equals(t.Status?.Trim(), "To Do",
                StringComparison.OrdinalIgnoreCase));

            int overdue = tasks.Count(t =>
                t.Deadline.Date < DateTime.Today &&
                !string.Equals(t.Status?.Trim(), "Completed",
                StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"Total Tasks: {tasks.Count}");
            Console.WriteLine($"Completed Tasks: {completed}");
            Console.WriteLine($"In Progress Tasks: {inProgress}");
            Console.WriteLine($"To Do Tasks: {toDo}");
            Console.WriteLine($"Overdue Tasks: {overdue}");

            Console.WriteLine("\n========== ALL TASK DETAILS ==========");

            foreach (var task in tasks)
            {
                Console.WriteLine("\n--------------------------------");
                Console.WriteLine($"Task ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Deadline: {task.Deadline:yyyy-MM-dd}");
                Console.WriteLine($"Priority: {task.Priority}");
                Console.WriteLine($"Status: {task.Status}");
                Console.WriteLine($"Assigned To: {task.AssignedTo}");
            }

            Console.WriteLine("\n====================================");
        }
    }
}