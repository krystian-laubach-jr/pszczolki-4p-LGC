using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;
using System.IO;
using System.Text.Json;

namespace SymulatorUlaLGC.Services
{
    public static class FileService
    {
        private static readonly string saveFile = "hive_state.json";

        public static void SaveHive(Hive hive)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    IncludeFields = true
                };

                string json = JsonSerializer.Serialize(hive, options);
                File.WriteAllText(saveFile, json);

                JsonLogger.LogEvent(DateTime.Now, hive.Day, "SAVE", "Zapisano stan ula do pliku.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas zapisu: {ex.Message}");
            }
        }

        public static Hive LoadHive()
        {
            try
            {
                if (!File.Exists(saveFile))
                {
                    Console.WriteLine("Brak zapisanego stanu ula.");
                    return null;
                }

                string json = File.ReadAllText(saveFile);
                var options = new JsonSerializerOptions
                {
                    IncludeFields = true
                };
                Hive hive = JsonSerializer.Deserialize<Hive>(json, options);
                JsonLogger.LogEvent(DateTime.Now, hive.Day, "LOAD", "Wczytano stan ula z pliku.");
                return hive;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas odczytu: {ex.Message}");
                return null;
            }
        }
    }
}
