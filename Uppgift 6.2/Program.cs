
using System;
namespace Uppgift_6._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            string[] farger = {
                "Röd", "Blå", "Grön", "Gul", "Svart",
                "Vit", "Lila", "Rosa", "Orange", "Brun"
            };

            Console.WriteLine("Hur många färger vill du slumpa?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int slump = random.Next(0, farger.Length);

                Console.WriteLine("Färg " + (i + 1) + ": " + farger[slump]);
            }
        }
    }
}
