using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;
using System.Xml.Linq;

namespace SymulatorUlaLGC.Models
{
    public class Worker : Bee, INectarCollector, IDefender
    {
        private static Random random = new Random();

        public int CollectionEfficiency { get; private set; }
        public bool CanCollect => true;
        public int DefenseStrength => 8;
        public bool IsOnGuard { get; set; } = false;

        public Worker(string name) : base(name)
        {
            DailyHoneyConsumption = 5;
            CollectionEfficiency = random.Next(50, 201); // domyślna efektywność zbierania
        }

        public int CollectNectar()
        {
            int efficiency = WeatherService.AdjustEfficiency(CollectionEfficiency);
            return efficiency;
        }

        public void DefendHive(int attackStrength)
        {
            // logika obrony robotnicy (niezależna)
        }

        public override void DoDailyWork(Hive hive)
        {
            // Konsumpcja miodu
            hive.HoneyStored -= DailyHoneyConsumption;

            if (WeatherService.IsRainyDay)
            {
                JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "BEE_ACTION",
                    $"Robotnica (ID: {Name}): Deszcz - nie zbiera nektaru.");
                return;
            }

            int nectar = CollectNectar();
            hive.NectarCollected += nectar;

            JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "BEE_ACTION",
                $"Robotnica (ID: {Name}): Zebrała {nectar} nektaru.");
        }

        public override string GetRole() => "Robotnica";
    }
}
