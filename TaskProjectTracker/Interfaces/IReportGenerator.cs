using System.Collections.Generic;
using TaskItem = TaskProjectTracker.Models.Task;

namespace TaskProjectTracker.Interfaces
{
    public interface IReportGenerator
    {
        void GenerateReport(List<TaskItem> tasks);
    }
}