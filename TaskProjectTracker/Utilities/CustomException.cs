using System;

namespace TaskProjectTracker.Utilities
{
    public class TaskNotFoundException : Exception
    {
        public TaskNotFoundException(string message)
            : base(message)
        {
        }
    }

    public class DuplicateTaskException : Exception
    {
        public DuplicateTaskException(string message)
            : base(message)
        {
        }
    }
}