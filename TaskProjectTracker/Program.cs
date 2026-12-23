using System;
using System.Collections.Generic;
using TaskProjectTracker.Data;
using TaskProjectTracker.Services;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonTaskRepository repository = new JsonTaskRepository();
            TaskService taskService = new TaskService(repository);
            ReportService reportService = new ReportService();

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("       TASK & PROJECT TRACKER");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add New Task");
                Console.WriteLine("2. View All Tasks");
                Console.WriteLine("3. Search Task by ID");
                Console.WriteLine("4. Update Task");
                Console.WriteLine("5. Delete Task");
                Console.WriteLine("6. Generate Report");
                Console.WriteLine("7. Sort Tasks by Priority");
                Console.WriteLine("8. Sort Tasks by Deadline");
                Console.WriteLine("9. Exit");
                Console.WriteLine("=================================");

                Console.Write("Choose an option: ");
                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddTask(taskService);
                            break;

                        case "2":
                            ViewTasks(taskService);
                            break;

                        case "3":
                            SearchTask(taskService);
                            break;

                        case "4":
                            UpdateTask(taskService);
                            break;

                        case "5":
                            DeleteTask(taskService);
                            break;

                        case "6":
                            reportService.GenerateReport(
                                taskService.GetAllTasks());
                            break;

                        case "7":
                            DisplaySortedTasks(
                                taskService.SortTasksByPriority());
                            break;

                        case "8":
                            DisplaySortedTasks(
                                taskService.SortTasksByDeadline());
                            break;

                        case "9":
                            running = false;
                            Console.WriteLine("Thank you for using the tracker!");
                            break;

                        default:
                            Console.WriteLine("Invalid option. Choose 1-9.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                }
            }
        }

        static int ReadInteger(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                    return number;

                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        static string ReadRequiredText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();

                Console.WriteLine("This field cannot be empty.");
            }
        }

        static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine() ?? "";

                if (DateTime.TryParseExact(
                    value,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Enter date in yyyy-MM-dd format.");
            }
        }

        static string ReadPriority()
        {
            while (true)
            {
                Console.Write("Enter Priority (Low/Medium/High): ");
                string priority = (Console.ReadLine() ?? "").Trim();

                if (priority.Equals("Low", StringComparison.OrdinalIgnoreCase))
                    return "Low";

                if (priority.Equals("Medium", StringComparison.OrdinalIgnoreCase))
                    return "Medium";

                if (priority.Equals("High", StringComparison.OrdinalIgnoreCase))
                    return "High";

                Console.WriteLine("Please enter Low, Medium or High.");
            }
        }

        static string ReadStatus()
        {
            while (true)
            {
                Console.Write("Enter Status (To Do/In Progress/Completed): ");
                string status = (Console.ReadLine() ?? "").Trim();

                if (status.Equals("To Do", StringComparison.OrdinalIgnoreCase))
                    return "To Do";

                if (status.Equals("In Progress", StringComparison.OrdinalIgnoreCase))
                    return "In Progress";

                if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                    return "Completed";

                Console.WriteLine("Please enter To Do, In Progress or Completed.");
            }
        }

        static void AddTask(TaskService service)
        {
            Console.WriteLine("\n========== ADD NEW TASK ==========");

            int id = ReadInteger("Enter Task ID: ");
            string title = ReadRequiredText("Enter Task Title: ");
            string description = ReadRequiredText("Enter Description: ");
            DateTime deadline = ReadDate("Enter Deadline (yyyy-MM-dd): ");
            string priority = ReadPriority();
            string status = ReadStatus();
            string assignedTo = ReadRequiredText("Enter Assigned To: ");

            TaskItem task = new TaskItem(
                id, title, description, deadline,
                priority, status, assignedTo);

            service.AddTask(task);

            Console.WriteLine("\nTask added successfully!");
        }

        static void ViewTasks(TaskService service)
        {
            List<TaskItem> tasks = service.GetAllTasks();

            Console.WriteLine("\n========== ALL TASKS ==========");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (var task in tasks)
            {
                Console.WriteLine("---------------------------------");
                Console.WriteLine($"ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Deadline: {task.Deadline:yyyy-MM-dd}");
                Console.WriteLine($"Priority: {task.Priority}");
                Console.WriteLine($"Status: {task.Status}");
                Console.WriteLine($"Assigned To: {task.AssignedTo}");
            }
        }

        static void SearchTask(TaskService service)
        {
            int id = ReadInteger("Enter Task ID to search: ");
            TaskItem task = service.GetTaskById(id);

            Console.WriteLine("\n========== TASK FOUND ==========");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Deadline: {task.Deadline:yyyy-MM-dd}");
            Console.WriteLine($"Priority: {task.Priority}");
            Console.WriteLine($"Status: {task.Status}");
            Console.WriteLine($"Assigned To: {task.AssignedTo}");
        }

        static void UpdateTask(TaskService service)
        {
            int id = ReadInteger("Enter Task ID to update: ");
            TaskItem task = service.GetTaskById(id);

            Console.WriteLine("\nEnter the updated task details:");

            task.Title = ReadRequiredText("Enter new title: ");
            task.Description = ReadRequiredText("Enter new description: ");
            task.Deadline = ReadDate("Enter new deadline (yyyy-MM-dd): ");
            task.Priority = ReadPriority();
            task.Status = ReadStatus();
            task.AssignedTo = ReadRequiredText("Enter new assignee: ");

            service.UpdateTask(task);

            Console.WriteLine("\nTask updated successfully!");
        }

        static void DeleteTask(TaskService service)
        {
            int id = ReadInteger("Enter Task ID to delete: ");

            service.DeleteTask(id);

            Console.WriteLine("\nTask deleted successfully!");
        }

        static void DisplaySortedTasks(List<TaskItem> tasks)
        {
            Console.WriteLine("\n========== SORTED TASKS ==========");

            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks available.");
                return;
            }

            foreach (var task in tasks)
            {
                Console.WriteLine("--------------------------------");
                Console.WriteLine($"ID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Priority: {task.Priority}");
                Console.WriteLine($"Deadline: {task.Deadline:yyyy-MM-dd}");
                Console.WriteLine($"Status: {task.Status}");
            }
        }
    }
}