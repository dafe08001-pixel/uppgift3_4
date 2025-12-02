using System;
namespace uppgift3_4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många minuter är din låt?");
            int min = int.Parse(Console.ReadLine());

            Console.WriteLine("Hur många sekunder är din låt?");
            int sec = int.Parse(Console.ReadLine());

            if (min > 4)
            {
                Console.WriteLine("Din låt är för lång!");
            }
            else if (min == 4 && sec > 20)
            {
                Console.WriteLine("Din låt är för lång!");
            }
            else
            {
                Console.WriteLine("Din låt är godkänd!");
            }
        }
    }
}
