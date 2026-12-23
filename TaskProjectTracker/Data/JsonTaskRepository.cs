using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaskProjectTracker.Interfaces;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Data
{
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";

        private List<TaskItem> _tasks = new List<TaskItem>();

        public JsonTaskRepository()
        {
            LoadTasks();
        }

        public void AddTask(TaskItem task)
        {
            _tasks.Add(task);
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks;
        }

        public TaskItem? GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTask(TaskItem task)
        {
            int index = _tasks.FindIndex(t => t.Id == task.Id);

            if (index == -1)
            {
                throw new InvalidOperationException("Task not found.");
            }

            _tasks[index] = task;
        }

        public void DeleteTask(int id)
        {
            TaskItem? task = GetTaskById(id);

            if (task == null)
            {
                throw new InvalidOperationException("Task not found.");
            }

            _tasks.Remove(task);
        }

        public void SaveTasks()
        {
            string json = JsonSerializer.Serialize(
                _tasks,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(_filePath, json);
        }

        private void LoadTasks()
        {
            if (!File.Exists(_filePath))
            {
                _tasks = new List<TaskItem>();
                return;
            }

            string json = File.ReadAllText(_filePath);

            _tasks = JsonSerializer.Deserialize<List<TaskItem>>(json)
                     ?? new List<TaskItem>();
        }
    }
}