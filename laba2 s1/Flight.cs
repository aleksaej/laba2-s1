using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba2_s1
{

    public class Flight : IComparable<Flight>
    {
        public int Number { get; set; }
        public DateOnly Date { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public TimeOnly Departure { get; set; }
        public TimeOnly Arrival { get; set; }

        public Flight(int number, DateOnly date, string from, string to,
                      TimeOnly dep, TimeOnly arr)
        {
            Number = number;
            Date = date;
            From = from;
            To = to;
            Departure = dep;
            Arrival = arr;
        }

        public TimeSpan Duration()
        {
            DateTime dep = Date.ToDateTime(Departure);
            DateTime arr = Date.ToDateTime(Arrival);

            if (Arrival < Departure)
                arr = arr.AddDays(1);

            return arr - dep;
        }

        public int CompareTo(Flight other)
        {
            return Number.CompareTo(other.Number);
        }

        public override string ToString()
        {
            return $"Reis {Number}: {From} -> {To}, {Departure}-{Arrival}";
        }
    }

}
