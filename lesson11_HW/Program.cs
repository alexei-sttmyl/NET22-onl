using System;

namespace lesson11_HW
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var p1 = new ComparablePair<int, int>(1, 10);
            var p2 = new ComparablePair<int, int>(1, 20);
            var p3 = new ComparablePair<int, int>(2, 5);

            Console.WriteLine(p1.CompareTo(p2));
            Console.WriteLine(p2.CompareTo(p1));
            Console.WriteLine(p1.CompareTo(p3));

            var s1 = new ComparablePair<string, string>("apple", "a");
            var s2 = new ComparablePair<string, string>("apple", "b");

            Console.WriteLine(s1.CompareTo(s2));
        }
    }
}