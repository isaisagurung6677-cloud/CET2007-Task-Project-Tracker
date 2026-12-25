using System;
using System.IO;

namespace TaskProjectTracker.Utilities
{
    public class Logger
    {
        private readonly string _filePath;

        public Logger(string filePath = "activity_log.txt")
        {
            _filePath = filePath;
        }

        public void Log(string message)
        {
            string logMessage =
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";

            lock (_filePath)
            {
                File.AppendAllText(_filePath, logMessage);
            }
        }
    }
}