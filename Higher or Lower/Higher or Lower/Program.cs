using System;

namespace Higher_or_Lower
{
    class Program
    {

        public static void Rolling()
        {
            Random rand = new Random();
            int lastRoll = rand.Next(0, 10);

            bool escape = false;
            int points = 0;




            while (escape == false)
            {
                Console.WriteLine("The number is: " + lastRoll);

                Console.WriteLine("higher or lower?");
                string answer = Console.ReadLine();
                Console.Clear();
                int roll = rand.Next(0, 10);

                if (answer == "higher" && lastRoll < roll || answer == "Higher" && lastRoll < roll)
                {
                    points++;
                    Console.WriteLine("Nice one!");
                    Console.WriteLine("New Roll: " + roll);
                    Console.WriteLine("Last Roll: " + lastRoll);
                    Console.WriteLine("Points: " + points);
                    Console.ReadKey();
                    Console.Clear();
                    lastRoll = roll;
                }

                else if (answer == "Lower" && lastRoll > roll || answer == "lower" && lastRoll > roll)
                {
                    points++;
                    Console.WriteLine("Nice one!");
                    Console.WriteLine("New Roll: " + roll);
                    Console.WriteLine("Last Roll: " + lastRoll);
                    Console.WriteLine("Points: " + points);
                    Console.ReadKey();
                    Console.Clear();
                    lastRoll = roll;
                }

                else if (roll == lastRoll)
                {
                    Console.WriteLine("You got the same numbers!");
                    Console.WriteLine("New Roll: " + roll);
                    Console.WriteLine("Last Roll: " + lastRoll);
                    Console.WriteLine("Points: " + points);
                    Console.ReadKey();
                    Console.Clear();
                    lastRoll = roll;
                }

                else if (answer == "Higher" && lastRoll > roll || answer == "higher" && lastRoll > roll)
                {
                    Console.WriteLine("Oh no! You lost!");
                    Console.WriteLine("New Roll: " + roll);
                    Console.WriteLine("Last Roll: " + lastRoll);
                    Console.WriteLine("Points: " + points);
                    Console.ReadKey();
                    Console.Clear();
                    escape = true;
                }

                else if (answer == "lower" && lastRoll < roll || answer == "lower" && lastRoll < roll)
                {
                    Console.WriteLine("Oh no! You lost!");
                    Console.WriteLine("New Roll: " + roll);
                    Console.WriteLine("Last Roll: " + lastRoll);
                    Console.WriteLine("Points: " + points);
                    Console.ReadKey();
                    Console.Clear();
                    escape = true;
                }


            }
        }

        static void Main(string[] args)
        {
            bool leave = false;
            Console.Title = ("Higher or Lower");

            Console.WriteLine("Hello! Welcome to my little game called \"Higher or Lower\"");
            Console.WriteLine("I hope you're ready");
            Console.ReadKey();
            Console.Clear();

            Rolling();

            while (leave == false)
            {
                Console.WriteLine("Retry?");
                string answer = Console.ReadLine();
                if (answer == "yes" || answer == "Yes" || answer == "y" || answer == "Y" || answer == "retry" || answer == "Retry")
                {
                    Console.Clear();
                    Rolling();
                }

                else
                    Environment.Exit(0);
            }



          
        }
    }
}
