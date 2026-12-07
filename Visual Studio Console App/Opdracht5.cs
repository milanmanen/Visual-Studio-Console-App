using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Visual_Studio_Console_App
{
    internal class Opdracht5
    {
        private List<int> _numbers = new List<int>();

        public void Start()
        {
            int tafel;
            int keer;

            Console.WriteLine("Opdracht 5!");

            Console.WriteLine("Welke tafel wil je berekenen?");
            while (!int.TryParse(Console.ReadLine(), out tafel))
            {
                Console.WriteLine("Dat is geen geldig getal! Vul opnieuw je getal in:");
            }
            Console.WriteLine("en tot hoeveel?");
            while (!int.TryParse(Console.ReadLine(), out keer))
            {
                Console.WriteLine("Dat is geen geldig getal! Vul opnieuw je getal in:");
            }

            for (int i = 1; i <= keer; i++)
            {
                _numbers.Add(i * tafel);
            }

            foreach (int number in _numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
