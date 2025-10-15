using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
    internal class INectarCollector
    {
        int CollectNectar();
        int CollectionEfficiency { get; }

        bool CanCollect { get; }
    }
}
