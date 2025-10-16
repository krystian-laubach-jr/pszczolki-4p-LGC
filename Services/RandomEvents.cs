using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;

namespace SymulatorUlaLGC.Services
{
    public static class RandomEvents
    {
        private static Random random = new Random();

        public static void Process(Hive hive)
        {
            WeatherService.GenerateWeather();

            double chance = random.NextDouble();

            if (chance < 0.02)
            {
                // Atak szerszeni
                int attackPower = random.Next(150, 251);
                hive.DefendAgainstAttack(attackPower);
            }
            else if (chance < 0.04)
            {
                hive.NectarCollected += 500;
                JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "EVENT",
                    "Znaleziono dodatkowe źródło nektaru (+500)!");
            }
            else if (chance < 0.06)
            {
                hive.YoungBees = (int)(hive.YoungBees * 0.5);
                JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "EVENT",
                    "Choroba młodych - przeżywalność spadła o 50%!");
            }
            else if (WeatherService.IsRainyDay)
            {
                JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "POGODA",
                    "Deszczowy dzień - brak zbierania nektaru.");
            }
            else if (WeatherService.IsPerfectDay)
            {
                JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "POGODA",
                    "Idealne warunki pogodowe - efektywność +50%.");
            }
        }
    }
}
