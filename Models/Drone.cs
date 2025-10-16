using SymulatorUlaLGC.Models;
using SymulatorUlaLGC.Services;
using System;
using System.Xml.Linq;

namespace SymulatorUlaLGC.Models
{
    public class Drone : Bee, ICaretaker
    {
        public int CaretakingCapacity => 10;
        public bool IsCaretaking { get; set; } = true;

        public Drone(string name) : base(name)
        {
            DailyHoneyConsumption = 8;
        }

        public void CareForYoung(int youngBeesCount)
        {
            // logika wewnątrz Hive
        }

        public override void DoDailyWork(Hive hive)
        {
            hive.HoneyStored -= DailyHoneyConsumption;

            JsonLogger.LogEvent(hive.GetCurrentSimulationTime(), hive.Day, "BEE_ACTION",
                $"Truteń (ID: {Name}): Opiekuje się {CaretakingCapacity} młodymi, spożył 8 miodu.");
        }

        public override string GetRole() => "Truteń";
    }
}

