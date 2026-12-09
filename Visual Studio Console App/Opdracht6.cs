using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Visual_Studio_Console_App
{
    internal class Opdracht6
    {
        public void Start()
        {
            Console.WriteLine("Opdracht 6!");

            int maximum;
            int pogingen = 0;
            int guess;

            Console.WriteLine("Guess the random number but first choose a maximum number.");
            while (!int.TryParse(Console.ReadLine(), out maximum) || maximum < 1)
            {
                Console.WriteLine("That isnt a valid number! Try again:");
            }

            Random random = new Random();
            int getal = random.Next(1, maximum + 1);
            
            Console.WriteLine("alright now guess the number");

            while (!int.TryParse(Console.ReadLine(), out guess) || guess != getal)
            {
                Console.WriteLine("That is wrong! Try again:");

                if(guess < getal)
                {   
                    Console.WriteLine("Hint: the number is higher.");
                }
                else
                {
                    Console.WriteLine("Hint: the number is lower.");
                }

                pogingen++;
                Console.WriteLine("Attempt: " + pogingen);
            }
            Console.WriteLine("You win!");
        }
    }
}
