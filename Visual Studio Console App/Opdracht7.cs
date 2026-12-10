using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Visual_Studio_Console_App
{
    internal class Opdracht7
    {
        public void Start()
        {
            Console.WriteLine("Opdracht 7!");

            int een = 0;
            int twee = 0;
            int drie = 0;
            int vier = 0;
            int vijf = 0;
            int zes = 0;
            int hoogste = een;
            int hoogsteGetal = 1;
            Random random = new Random();
            for (int i = 0; i < 100; i++)
            {
                int ogen = random.Next(1, 7);
                if (ogen == 1)
                {
                    een++;
                }
                else if (ogen == 2)
                {
                    twee++;
                }
                else if (ogen == 3)
                {
                    drie++;
                }
                else if (ogen == 4)
                {
                    vier++;
                }
                else if (ogen == 5)
                {
                    vijf++;
                }
                else if (ogen == 6)
                {
                    zes++;
                }
            }
            Console.WriteLine("1 came up: " + een + "times" + "that is" + (een / 100.0 * 100) + "%" + "of the dice throws");
            Console.WriteLine("2 came up: " + twee + " times, that is " + (twee / 100.0 * 100) + "% of the dice throws");
            Console.WriteLine("3 came up: " + drie + " times, that is " + (drie / 100.0 * 100) + "% of the dice throws");
            Console.WriteLine("4 came up: " + vier + " times, that is " + (vier / 100.0 * 100) + "% of the dice throws");
            Console.WriteLine("5 came up: " + vijf + " times, that is " + (vijf / 100.0 * 100) + "% of the dice throws");
            Console.WriteLine("6 came up: " + zes + " times, that is " + (zes / 100.0 * 100) + "% of the dice throws");

            if (twee > hoogste)
            {
                hoogste = twee;
                hoogsteGetal = 2;
            }

            if (drie > hoogste)
            {
                hoogste = drie;
                hoogsteGetal = 3;
            }

            if (vier > hoogste)
            {
                hoogste = vier;
                hoogsteGetal = 4;
            }

            if (vijf > hoogste)
            {
                hoogste = vijf;
                hoogsteGetal = 5;
            }

            if (zes > hoogste)
            {
                hoogste = zes;
                hoogsteGetal = 6;
            }

            Console.WriteLine("Number " + hoogsteGetal + " was thrown the most: " + hoogste + " times.");
        }
    }
}
