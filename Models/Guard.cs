using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
    public class Guard : Bee, IDefender
    {
        public int DefenseStrength => 15;
        public bool IsOnGuard { get; set; } = true;

        public Guard(string name) : base(name)
        {
            DailyHoneyConsumption = 7;
        }

        public void DefendHive(int attackStrength)
        {
            // logika bezpośrednio w Hive
        }

        public override void DoDailyWork(Hive hive)
        {
            hive.HoneyStored -= DailyHoneyConsumption;

            JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "BEE_ACTION",
                $"Strażniczka (ID: {Name}): Na warcie, siła obrony: {DefenseStrength}.");
        }

        public override string GetRole() => "Strażniczka";
    }
}
