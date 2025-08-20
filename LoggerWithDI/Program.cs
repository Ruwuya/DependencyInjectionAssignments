namespace LoggerWithDI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Create an instance of ConsoleLogger
            ILogger consoleLogger = new ConsoleLogger();
            // Log a message to the console
            consoleLogger.Log("This is a message to the console logger.");

            // Create an instance of FileLogger
            ILogger fileLogger = new FileLogger(); // Path: LoggerWithDI/Bin/Debug/net8.0/log.txt
            // Log a message to the file
            fileLogger.Log("This is a message to the file logger.");

        }
    }
}
