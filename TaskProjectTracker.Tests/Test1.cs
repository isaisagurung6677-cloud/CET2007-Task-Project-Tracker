using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Tests
{
    [TestClass]
    [DoNotParallelize]
    public class TaskServiceTests
    {
        private class TestTaskRepository : ITaskRepository
        {
            private readonly List<TaskItem> _tasks = new List<TaskItem>();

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
                TaskItem? existing = GetTaskById(task.Id);

                if (existing != null)
                {
                    int index = _tasks.IndexOf(existing);
                    _tasks[index] = task;
                }
            }

            public void DeleteTask(int id)
            {
                TaskItem? task = GetTaskById(id);

                if (task != null)
                    _tasks.Remove(task);
            }

            public void SaveTasks()
            {
                // No file storage needed for these unit tests.
            }
        }

        private TaskService CreateService()
        {
            ITaskRepository repository = new TestTaskRepository();
            return new TaskService(repository);
        }

        private TaskItem CreateTestTask(int id)
        {
            return new TaskItem(
                id,
                "Test Task",
                "Testing task functionality",
                DateTime.Today.AddDays(7),
                "High",
                "To Do",
                "Alex"
            );
        }

        [TestMethod]
        public void AddTask_ValidTask_TaskIsAdded()
        {
            TaskService service = CreateService();

            service.AddTask(CreateTestTask(101));

            Assert.AreEqual(1, service.GetAllTasks().Count);
        }

        [TestMethod]
        public void GetTaskById_ExistingTask_ReturnsTask()
        {
            TaskService service = CreateService();

            service.AddTask(CreateTestTask(102));

            TaskItem result = service.GetTaskById(102);

            Assert.AreEqual("Test Task", result.Title);
        }

        [TestMethod]
        public void AddTask_DuplicateId_ThrowsException()
        {
            TaskService service = CreateService();

            service.AddTask(CreateTestTask(103));

            bool exceptionThrown = false;

            try
            {
                service.AddTask(CreateTestTask(103));
            }
            catch (DuplicateTaskException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown,
                "Adding a duplicate task ID should throw an exception.");
        }

        [TestMethod]
        public void UpdateTask_ValidTask_UpdatesTask()
        {
            TaskService service = CreateService();

            TaskItem task = CreateTestTask(104);

            service.AddTask(task);

            task.Title = "Updated Test Task";

            service.UpdateTask(task);

            Assert.AreEqual(
                "Updated Test Task",
                service.GetTaskById(104).Title
            );
        }

        [TestMethod]
        public void DeleteTask_ExistingTask_RemovesTask()
        {
            TaskService service = CreateService();

            service.AddTask(CreateTestTask(105));

            service.DeleteTask(105);

            Assert.IsFalse(
                service.GetAllTasks().Any(t => t.Id == 105)
            );
        }
    }
}