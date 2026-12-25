using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Data
{
    public class JsonProjectRepository : IProjectRepository
    {
        private readonly string _filePath;
        private List<Project> _projects;

        public JsonProjectRepository()
        {
            _filePath = "projects.json";
            _projects = LoadProjects();
        }

        private List<Project> LoadProjects()
        {
            if (!File.Exists(_filePath))
            {
                return new List<Project>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<Project>>(json)
                   ?? new List<Project>();
        }

        public void SaveProjects()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(_projects, options);
            File.WriteAllText(_filePath, json);
        }

        public void AddProject(Project project)
        {
            _projects.Add(project);
            SaveProjects();
        }

        public List<Project> GetAllProjects()
        {
            return _projects;
        }

        public Project? GetProjectById(int id)
        {
            return _projects.FirstOrDefault(p => p.Id == id);
        }

        public void UpdateProject(Project project)
        {
            Project? existingProject = GetProjectById(project.Id);

            if (existingProject != null)
            {
                int index = _projects.IndexOf(existingProject);
                _projects[index] = project;
                SaveProjects();
            }
        }

        public void DeleteProject(int id)
        {
            Project? project = GetProjectById(id);

            if (project != null)
            {
                _projects.Remove(project);
                SaveProjects();
            }
        }
    }
}