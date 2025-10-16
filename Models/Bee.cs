using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
        public abstract class Bee
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public int DailyHoneyConsumption { get; protected set; }
            public bool IsAlive { get; set; } = true;

            public Bee(string name)
            {
                Name = name;
            }

            public abstract void DoDailyWork(Hive hive);
            public abstract string GetRole();
        }

}
