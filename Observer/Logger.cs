using System;
using System.Collections.Generic;
using System.Text;

namespace HobbyRoom
{
    public class Logger : IObserver
    {

        private Logger() { }
        private static Logger instance = new Logger();
        public static Logger GetLogger()
        {
            return instance;
        }

        List<string> log = new List<string>();
        public void Update(string message)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"  [LOG]: {message}");
            Console.ForegroundColor = prev;
            log.Add($"[LOG]: {message}");
        }

    }
}
