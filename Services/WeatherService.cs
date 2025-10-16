using System;

namespace SymulatorUlaLGC.Services
{
    public static class WeatherService
    {
        private static Random random = new Random();
        public static bool IsRainyDay { get; private set; } = false;
        public static bool IsPerfectDay { get; private set; } = false;

        public static void GenerateWeather()
        {
            double chance = random.NextDouble();

            IsRainyDay = chance < 0.10;       // 10% szansy na deszcz
            IsPerfectDay = chance > 0.90;     // 10% szansy na idealne warunki
        }

        public static int AdjustEfficiency(int baseEfficiency)
        {
            if (IsRainyDay) return 0;
            if (IsPerfectDay) return (int)(baseEfficiency * 1.5);

            double multiplier = 0.5 + random.NextDouble(); // 50% - 150%
            return (int)(baseEfficiency * multiplier);
        }
    }
}
