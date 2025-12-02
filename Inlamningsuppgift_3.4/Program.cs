using System;
namespace Uppgift_3._4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ange hur lång din låt är i minuter: ");
            int minuter = int.Parse(Console.ReadLine());
            Console.Write("Ange hur lång din låt är i sekunder: ");
            int sekunder = int.Parse(Console.ReadLine());
            int Totalsek = minuter * 60 + sekunder;
            int minutminstgräns = 2 * 60 + 45;
            int minutmaxgräns = 4 * 60 + 20;
            if (Totalsek >= minutminstgräns && Totalsek <= minutmaxgräns)
            {
                Console.WriteLine("Din låt får spelas på radiostationen.");
            }
            else
            {
                Console.WriteLine("Din låt får tyvärr inte spelas på radiostationen.");
            }
        }
    }
}
