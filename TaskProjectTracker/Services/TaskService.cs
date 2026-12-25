using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Utilities;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;
        private readonly Logger _logger;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;

            string logFile = Path.Combine(
                Path.GetTempPath(),
                $"TaskProjectTracker_{Guid.NewGuid()}.log"
            );

            _logger = new Logger(logFile);
        }

        private void ValidateTask(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            if (task.Id <= 0)
                throw new ArgumentException("Task ID must be positive.");

            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title cannot be empty.");

            if (string.IsNullOrWhiteSpace(task.Description))
                throw new ArgumentException("Task description cannot be empty.");

            if (string.IsNullOrWhiteSpace(task.AssignedTo))
                throw new ArgumentException("Assignee cannot be empty.");

            string[] validPriorities = { "Low", "Medium", "High" };

            if (!validPriorities.Contains(task.Priority,
                StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Priority must be Low, Medium or High.");

            string[] validStatuses = { "To Do", "In Progress", "Completed" };

            if (!validStatuses.Contains(task.Status,
                StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Status must be To Do, In Progress or Completed.");
        }

        public void AddTask(TaskItem task)
        {
            ValidateTask(task);

            if (_repository.GetTaskById(task.Id) != null)
                throw new DuplicateTaskException("Task ID already exists.");

            _repository.AddTask(task);
            _repository.SaveTasks();
            _logger.Log($"Task {task.Id} added.");
        }

        public List<TaskItem> GetAllTasks()
        {
            return _repository.GetAllTasks();
        }

        public TaskItem GetTaskById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Task ID must be positive.");

            return _repository.GetTaskById(id)
                ?? throw new TaskNotFoundException("Task not found.");
        }

        public void UpdateTask(TaskItem task)
        {
            ValidateTask(task);
            GetTaskById(task.Id);

            _repository.UpdateTask(task);
            _repository.SaveTasks();
            _logger.Log($"Task {task.Id} updated.");
        }

        public void DeleteTask(int id)
        {
            GetTaskById(id);

            _repository.DeleteTask(id);
            _repository.SaveTasks();
            _logger.Log($"Task {id} deleted.");
        }

        public List<TaskItem> SortTasksByPriority()
        {
            return _repository.GetAllTasks()
                .OrderBy(t =>
                    t.Priority.Equals("High", StringComparison.OrdinalIgnoreCase) ? 1 :
                    t.Priority.Equals("Medium", StringComparison.OrdinalIgnoreCase) ? 2 :
                    t.Priority.Equals("Low", StringComparison.OrdinalIgnoreCase) ? 3 : 4)
                .ToList();
        }

        public List<TaskItem> SortTasksByDeadline()
        {
            return _repository.GetAllTasks()
                .OrderBy(t => t.Deadline)
                .ToList();
        }
    }
}