using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SymulatorUlaLGC.Models
{
        public interface IDefender
        {
            int DefenseStrength { get; }
            bool IsOnGuard { get; set; }

            void DefendHive(int attackStrength);
        }

}
