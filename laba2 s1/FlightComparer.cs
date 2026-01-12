using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba2_s1
{
    public class FlightComparer : IComparer<Flight>
    {
        public int Compare(Flight x, Flight y)
        {
            return x.Number.CompareTo(y.Number);
        }
    }
}
