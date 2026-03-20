using System;
using System.Collections.Generic;

namespace HobbyRoom
{
    public class Audit : IObserver
    {
        private Audit() { }
        private static Audit instance = new Audit();
        public static Audit GetAudit() => instance;

        private List<string> auditLog = new List<string>();

        public void Update(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string prefix = IsSecurityEvent(message) ? "SECURITY" : "INFO";
            string entry = $"[{timestamp}] [{prefix}]: {message}";

            var prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"  [AUDIT] {entry}");
            Console.ForegroundColor = prev;
            auditLog.Add(entry);
        }

        private bool IsSecurityEvent(string message)
        {
            return message.Contains("account", StringComparison.OrdinalIgnoreCase)
                || message.Contains("turned on", StringComparison.OrdinalIgnoreCase)
                || message.Contains("turned off", StringComparison.OrdinalIgnoreCase);
        }
    }
}
