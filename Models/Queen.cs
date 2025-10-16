using SymulatorUlaLGC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
        public class Queen : Bee, ICaretaker
        {
            private static Random random = new Random();
            public int CaretakingCapacity => 10;
            public bool IsCaretaking { get; set; } = true;

            public Queen(string name) : base(name)
            {
                DailyHoneyConsumption = 50;
            }

            public override void DoDailyWork(Hive hive)
            {
                // Składanie jaj
                int eggsLaid = random.Next(10, 51);
                hive.YoungBees += eggsLaid;

                // Opieka
                CareForYoung(hive.YoungBees);

                // Konsumpcja miodu
                hive.HoneyStored -= DailyHoneyConsumption;

                JsonLogger.LogEvent(
                    hive.GetCurrentSimulationTime(),
                    hive.Day,
                    "BEE_ACTION",
                    $"Królowa (ID: {Name}): Złożyła {eggsLaid} jaj, opiekuje się {CaretakingCapacity} młodymi."
                );
            }

            public void CareForYoung(int youngBeesCount)
            {
                // implementacja może być pusta – logika znajduje się w Hive
            }

            public override string GetRole() => "Królowa";
        }

}
