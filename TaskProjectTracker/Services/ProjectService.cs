using System;
using System.Collections.Generic;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Services
{
    public class ProjectService
    {
        private readonly IProjectRepository _repository;
        private readonly Logger _logger;

        public ProjectService(IProjectRepository repository)
        {
            _repository = repository;
            _logger = new Logger();
        }

        private void ValidateProject(Project project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            if (project.Id <= 0)
                throw new ArgumentException(
                    "Project ID must be positive.");

            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException(
                    "Project name cannot be empty.");

            if (string.IsNullOrWhiteSpace(project.Description))
                throw new ArgumentException(
                    "Project description cannot be empty.");

            if (project.StartDate == default ||
                project.EndDate == default)
                throw new ArgumentException(
                    "Project dates are required.");

            if (project.EndDate < project.StartDate)
                throw new ArgumentException(
                    "End date cannot be before start date.");

            project.TaskIds ??= new List<int>();
        }

        public void AddProject(Project project)
        {
            ValidateProject(project);

            if (_repository.GetProjectById(project.Id) != null)
                throw new InvalidOperationException(
                    "Project ID already exists.");

            _repository.AddProject(project);
            _logger.Log($"Project {project.Id} added.");
        }

        public List<Project> GetAllProjects()
        {
            return _repository.GetAllProjects();
        }

        public Project GetProjectById(int id)
        {
            if (id <= 0)
                throw new ArgumentException(
                    "Project ID must be positive.");

            return _repository.GetProjectById(id)
                ?? throw new KeyNotFoundException(
                    "Project not found.");
        }

        public void UpdateProject(Project project)
        {
            ValidateProject(project);
            GetProjectById(project.Id);

            _repository.UpdateProject(project);
            _logger.Log($"Project {project.Id} updated.");
        }

        public void DeleteProject(int id)
        {
            GetProjectById(id);

            _repository.DeleteProject(id);
            _logger.Log($"Project {id} deleted.");
        }
    }
}
