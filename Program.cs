using SymulatorUlaLGC.Models;

class Program
{
    static void Main()
    {
        var hive = new Hive();

        // Inicjalizacja
        hive.AddBee(new Queen("Q001"));
        for (int i = 1; i <= 40; i++) hive.AddBee(new Worker($"W{i:000}"));
        for (int i = 1; i <= 8; i++) hive.AddBee(new Drone($"D{i:000}"));
        for (int i = 1; i <= 5; i++) hive.AddBee(new Guard($"G{i:000}"));

        hive.HoneyStored = 500;
        hive.YoungBees = 20;

        // Symulacja 30 dni
        while (hive.Day <= 30)
        {
            hive.PassDay();
        }

        Console.WriteLine("Gratulacje! Ul przetrwał 30 dni.");
    }
}
