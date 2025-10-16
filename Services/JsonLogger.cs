using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SymulatorUlaLGC.Services
{
    public static class JsonLogger
    {
        private static readonly string logFilePath = "bee_hive_log.txt";
        private static readonly string jsonLogFilePath = "bee_hive_log.json";
        private static List<LogEntry> logs = new List<LogEntry>();

        public static void LogEvent(DateTime time, int day, string eventType, string description,
            string beeId = null, string role = null, Dictionary<string, object> data = null)
        {
            string logLine = $"[{time:yyyy-MM-dd HH:mm:ss}] {description}";
            Console.WriteLine(logLine);
            File.AppendAllText(logFilePath, logLine + Environment.NewLine);

            logs.Add(new LogEntry
            {
                SimulationTime = time,
                Day = day,
                EventType = eventType,
                Description = description,
                BeeId = beeId,
                BeeRole = role,
                Data = data ?? new Dictionary<string, object>()
            });
        }

        public static void SaveJsonLog()
        {
            string json = JsonSerializer.Serialize(logs, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonLogFilePath, json);
        }
    }

    public class LogEntry
    {
        public DateTime SimulationTime { get; set; }
        public int Day { get; set; }
        public string EventType { get; set; }
        public string Description { get; set; }
        public string BeeId { get; set; }
        public string BeeRole { get; set; }
        public Dictionary<string, object> Data { get; set; }
    }
}
