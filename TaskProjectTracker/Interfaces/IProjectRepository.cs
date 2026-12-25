using System.Collections.Generic;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Interfaces
{
    public interface IProjectRepository
    {
        void AddProject(Project project);

        List<Project> GetAllProjects();

        Project? GetProjectById(int id);

        void UpdateProject(Project project);

        void DeleteProject(int id);

        void SaveProjects();
    }
}
