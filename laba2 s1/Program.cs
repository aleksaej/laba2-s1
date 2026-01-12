using System;


namespace laba2_s1
{
    class Program
    {
        static void Main()
        {
            CollectionsDemo.Run();

            Console.WriteLine("\n--- Binarne derevo (inorder) ---");

            BinaryTree<Flight> tree =
                new BinaryTree<Flight>(new FlightComparer());

            tree.Add(new Flight(
                10,
                new DateOnly(2026, 1, 10),
                "Kyiv",
                "Lviv",
                new TimeOnly(8, 0),
                new TimeOnly(12, 0)
            ));

            tree.Add(new Flight(
                5,
                new DateOnly(2026, 1, 11),
                "Odesa",
                "Kyiv",
                new TimeOnly(9, 30),
                new TimeOnly(14, 0)
            ));

            foreach (var f in tree)
                Console.WriteLine(f);
        }
    }

}
