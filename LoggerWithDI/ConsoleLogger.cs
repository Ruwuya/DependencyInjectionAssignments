using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggerWithDI
{
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            // Writing to the console
            Console.WriteLine($"Log: {message}");
        }
    }
}
