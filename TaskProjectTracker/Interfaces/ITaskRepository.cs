using System.Collections.Generic;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Interfaces
{
    public interface ITaskRepository
    {
        void AddTask(TaskItem task);
        List<TaskItem> GetAllTasks();
        TaskItem? GetTaskById(int id);
        void UpdateTask(TaskItem task);
        void DeleteTask(int id);
        void SaveTasks();
    }
}