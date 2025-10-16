using System;

namespace SymulatorUlaLGC.Utils
{
    public static class ConsoleHelper
    {
        public static void PrintDayHeader(int day)
        {
            Console.WriteLine();
            Console.WriteLine($"=== DZIEŃ {day} ===");
            Console.WriteLine();
        }

        public static void PressEnterToContinue()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Naciśnij Enter, aby kontynuować...");
            Console.ResetColor();
            Console.ReadLine();
        }

        public static void PrintSummary(string summary)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(summary);
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("BŁĄD: " + message);
            Console.ResetColor();
        }
    }
}
