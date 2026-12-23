using System;
using System.IO;

namespace TaskProjectTracker.Utilities
{
    public class Logger
    {
        private readonly string _filePath = "activity_log.txt";

        public void Log(string message)
        {
            string entry = $"{DateTime.Now}: {message}";

            File.AppendAllText(
                _filePath,
                entry + Environment.NewLine);
        }
    }
}