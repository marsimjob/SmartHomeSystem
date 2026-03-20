using System;

namespace HobbyRoom
{
    public class Dashboard : IObserver
    {
        private Dashboard() { }
        private static Dashboard instance = new Dashboard();
        public static Dashboard GetDashboard() => instance;

        public void Update(string message)
        {
            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [DASHBOARD]: {message}");
            Console.ForegroundColor = prev;
        }
    }
}
