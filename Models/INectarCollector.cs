using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
        public interface INectarCollector
        {
            int CollectionEfficiency { get; }
            bool CanCollect { get; }

            int CollectNectar();
        }

}
