using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace laba2_s1
{
    public static class CollectionsDemo
    {
        public static void Run()
        {
            Flight f1 = new Flight(
                10,
                new DateOnly(2026, 1, 10),
                "Kyiv",
                "Lviv",
                new TimeOnly(8, 0),
                new TimeOnly(12, 0)
            );

            Flight f2 = new Flight(
                5,
                new DateOnly(2026, 1, 11),
                "Odesa",
                "Kyiv",
                new TimeOnly(9, 30),
                new TimeOnly(14, 0)
            );

            Console.WriteLine("\n--- Masiv ---");
            Flight[] arr = { f1, f2 };
            foreach (var f in arr)
                Console.WriteLine(f);

            Console.WriteLine("\n--- ArrayList (non-generic) ---");
            ArrayList arrayList = new ArrayList();
            arrayList.Add(f1);
            arrayList.Add(f2);

            foreach (Flight f in arrayList)
                Console.WriteLine(f);

            Console.WriteLine("\n--- List<Flight> (generic) ---");
            List<Flight> list = new List<Flight>();
            list.Add(f1);
            list.Add(f2);

            list.Remove(f1);

            foreach (var f in list)
                Console.WriteLine(f);
        }
    }
}
