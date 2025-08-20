using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggerWithDI
{
    public class FileLogger : ILogger
    {
        public void Log(string message)
        {
            // Writing to a simple text file
            string filePath = "log.txt";
            try
            {
                using (var writer = new System.IO.StreamWriter(filePath, true))
                {
                    writer.WriteLine($"{DateTime.Now}: {message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log message to file: {ex.Message}");
            }

        }
    }
}
