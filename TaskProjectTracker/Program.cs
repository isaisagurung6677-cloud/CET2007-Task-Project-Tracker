using System;
using System.Collections.Generic;
using TaskProjectTracker.Data;
using TaskProjectTracker.Services;
using TaskProjectTracker.Models;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonTaskRepository taskRepository = new JsonTaskRepository();
            TaskService taskService = new TaskService(taskRepository);
            ReportService reportService = new ReportService();

            JsonProjectRepository projectRepository =
                new JsonProjectRepository();
            ProjectService projectService =
                new ProjectService(projectRepository);

            JsonUserRepository userRepository =
                new JsonUserRepository();
            UserService userService =
                new UserService(userRepository);

            bool running = true;

            while (running)
            {
                Console.Clear();

                Console.WriteLine("=================================");
                Console.WriteLine("       TASK & PROJECT TRACKER");
                Console.WriteLine("=================================");

                Console.WriteLine("TASK MANAGEMENT");
                Console.WriteLine("1. Add New Task");
                Console.WriteLine("2. View All Tasks");
                Console.WriteLine("3. Search Task by ID");
                Console.WriteLine("4. Update Task");
                Console.WriteLine("5. Delete Task");
                Console.WriteLine("6. Generate Report");
                Console.WriteLine("7. Sort Tasks by Priority");
                Console.WriteLine("8. Sort Tasks by Deadline");

                Console.WriteLine("---------------------------------");
                Console.WriteLine("PROJECT MANAGEMENT");
                Console.WriteLine("9. Add New Project");
                Console.WriteLine("10. View All Projects");
                Console.WriteLine("11. Search Project by ID");
                Console.WriteLine("12. Update Project");
                Console.WriteLine("13. Delete Project");

                Console.WriteLine("---------------------------------");
                Console.WriteLine("USER MANAGEMENT");
                Console.WriteLine("14. Add New User");
                Console.WriteLine("15. View All Users");
                Console.WriteLine("16. Search User by ID");
                Console.WriteLine("17. Update User");
                Console.WriteLine("18. Delete User");

                Console.WriteLine("---------------------------------");
                Console.WriteLine("19. Exit");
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
                            AddProject(projectService);
                            break;

                        case "10":
                            ViewProjects(projectService);
                            break;

                        case "11":
                            SearchProject(projectService);
                            break;

                        case "12":
                            UpdateProject(projectService);
                            break;

                        case "13":
                            DeleteProject(projectService);
                            break;

                        case "14":
                            AddUser(userService);
                            break;

                        case "15":
                            ViewUsers(userService);
                            break;

                        case "16":
                            SearchUser(userService);
                            break;

                        case "17":
                            UpdateUser(userService);
                            break;

                        case "18":
                            DeleteUser(userService);
                            break;

                        case "19":
                            running = false;
                            Console.WriteLine(
                                "Thank you for using the tracker!");
                            break;

                        default:
                            Console.WriteLine(
                                "Invalid option. Choose 1-19.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine(
                        "\nPress Enter to return to the menu...");
                    Console.ReadLine();
                }
            }
        }

        // COMMON INPUT METHODS

        static int ReadInteger(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number)
                    && number > 0)
                    return number;

                Console.WriteLine(
                    "Please enter a valid positive number.");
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

                Console.WriteLine(
                    "Enter date in yyyy-MM-dd format.");
            }
        }

        static string ReadPriority()
        {
            while (true)
            {
                Console.Write(
                    "Enter Priority (Low/Medium/High): ");

                string priority = (Console.ReadLine() ?? "").Trim();

                if (priority.Equals("Low",
                    StringComparison.OrdinalIgnoreCase))
                    return "Low";

                if (priority.Equals("Medium",
                    StringComparison.OrdinalIgnoreCase))
                    return "Medium";

                if (priority.Equals("High",
                    StringComparison.OrdinalIgnoreCase))
                    return "High";

                Console.WriteLine(
                    "Please enter Low, Medium or High.");
            }
        }

        static string ReadStatus()
        {
            while (true)
            {
                Console.Write(
                    "Enter Status (To Do/In Progress/Completed): ");

                string status = (Console.ReadLine() ?? "").Trim();

                if (status.Equals("To Do",
                    StringComparison.OrdinalIgnoreCase))
                    return "To Do";

                if (status.Equals("In Progress",
                    StringComparison.OrdinalIgnoreCase))
                    return "In Progress";

                if (status.Equals("Completed",
                    StringComparison.OrdinalIgnoreCase))
                    return "Completed";

                Console.WriteLine(
                    "Please enter To Do, In Progress or Completed.");
            }
        }

        // TASK MANAGEMENT

        static void AddTask(TaskService service)
        {
            Console.WriteLine("\n========== ADD NEW TASK ==========");

            int id = ReadInteger("Enter Task ID: ");
            string title = ReadRequiredText("Enter Task Title: ");
            string description =
                ReadRequiredText("Enter Description: ");

            DateTime deadline =
                ReadDate("Enter Deadline (yyyy-MM-dd): ");

            string priority = ReadPriority();
            string status = ReadStatus();

            string assignedTo =
                ReadRequiredText("Enter Assigned To: ");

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
            task.Description =
                ReadRequiredText("Enter new description: ");

            task.Deadline =
                ReadDate("Enter new deadline (yyyy-MM-dd): ");

            task.Priority = ReadPriority();
            task.Status = ReadStatus();

            task.AssignedTo =
                ReadRequiredText("Enter new assignee: ");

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

        // PROJECT MANAGEMENT

        static void AddProject(ProjectService service)
        {
            Console.WriteLine("\n========== ADD NEW PROJECT ==========");

            int id = ReadInteger("Enter Project ID: ");

            string name =
                ReadRequiredText("Enter Project Name: ");

            string description =
                ReadRequiredText("Enter Project Description: ");

            DateTime startDate =
                ReadDate("Enter Start Date (yyyy-MM-dd): ");

            DateTime endDate =
                ReadDate("Enter End Date (yyyy-MM-dd): ");

            Project project = new Project(
                id, name, description, startDate, endDate);

            service.AddProject(project);

            Console.WriteLine("\nProject added successfully!");
        }

        static void ViewProjects(ProjectService service)
        {
            List<Project> projects = service.GetAllProjects();

            Console.WriteLine("\n========== ALL PROJECTS ==========");

            if (projects.Count == 0)
            {
                Console.WriteLine("No projects found.");
                return;
            }

            foreach (var project in projects)
            {
                DisplayProject(project);
            }
        }

        static void SearchProject(ProjectService service)
        {
            int id = ReadInteger("Enter Project ID to search: ");

            Project project = service.GetProjectById(id);

            Console.WriteLine("\n========== PROJECT FOUND ==========");

            DisplayProject(project);
        }

        static void UpdateProject(ProjectService service)
        {
            int id = ReadInteger("Enter Project ID to update: ");

            Project project = service.GetProjectById(id);

            Console.WriteLine("\nEnter updated project details:");

            project.Name =
                ReadRequiredText("Enter new project name: ");

            project.Description =
                ReadRequiredText("Enter new description: ");

            project.StartDate =
                ReadDate("Enter new start date (yyyy-MM-dd): ");

            project.EndDate =
                ReadDate("Enter new end date (yyyy-MM-dd): ");

            service.UpdateProject(project);

            Console.WriteLine("\nProject updated successfully!");
        }

        static void DeleteProject(ProjectService service)
        {
            int id = ReadInteger("Enter Project ID to delete: ");

            service.DeleteProject(id);

            Console.WriteLine("\nProject deleted successfully!");
        }

        static void DisplayProject(Project project)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Project ID: {project.Id}");
            Console.WriteLine($"Name: {project.Name}");
            Console.WriteLine($"Description: {project.Description}");
            Console.WriteLine($"Start Date: {project.StartDate:yyyy-MM-dd}");
            Console.WriteLine($"End Date: {project.EndDate:yyyy-MM-dd}");
            Console.WriteLine(
                $"Associated Task IDs: {project.TaskIds.Count}");
        }

        // USER MANAGEMENT

        static void AddUser(UserService service)
        {
            Console.WriteLine("\n========== ADD NEW USER ==========");

            int id = ReadInteger("Enter User ID: ");

            string name =
                ReadRequiredText("Enter User Name: ");

            string email =
                ReadRequiredText("Enter User Email: ");

            string role =
                ReadRequiredText("Enter User Role: ");

            User user = new User(id, name, email, role);

            service.AddUser(user);

            Console.WriteLine("\nUser added successfully!");
        }

        static void ViewUsers(UserService service)
        {
            List<User> users = service.GetAllUsers();

            Console.WriteLine("\n========== ALL USERS ==========");

            if (users.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            foreach (var user in users)
            {
                DisplayUser(user);
            }
        }

        static void SearchUser(UserService service)
        {
            int id = ReadInteger("Enter User ID to search: ");

            User user = service.GetUserById(id);

            Console.WriteLine("\n========== USER FOUND ==========");

            DisplayUser(user);
        }

        static void UpdateUser(UserService service)
        {
            int id = ReadInteger("Enter User ID to update: ");

            User user = service.GetUserById(id);

            Console.WriteLine("\nEnter updated user details:");

            user.Name =
                ReadRequiredText("Enter new name: ");

            user.Email =
                ReadRequiredText("Enter new email: ");

            user.Role =
                ReadRequiredText("Enter new role: ");

            service.UpdateUser(user);

            Console.WriteLine("\nUser updated successfully!");
        }

        static void DeleteUser(UserService service)
        {
            int id = ReadInteger("Enter User ID to delete: ");

            service.DeleteUser(id);

            Console.WriteLine("\nUser deleted successfully!");
        }

        static void DisplayUser(User user)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"User ID: {user.Id}");
            Console.WriteLine($"Name: {user.Name}");
            Console.WriteLine($"Email: {user.Email}");
            Console.WriteLine($"Role: {user.Role}");
            Console.WriteLine(
                $"Description: {user.GetRoleDescription()}");
        }
    }
}