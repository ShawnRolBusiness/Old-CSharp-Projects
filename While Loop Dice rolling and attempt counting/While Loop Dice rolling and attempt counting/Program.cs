using System;

namespace While_Loop_Dice_rolling_and_attempt_counting
{
    class Program
    {
        static void Main(string[] args)
        {
            Random numberGen = new Random();

            int roll = 0;
            int attempts = 0;

            while(roll != 6)
            {
                roll = numberGen.Next(1, 7);
                Console.WriteLine("You rolled: " + roll);
                attempts++;
            }

            Console.WriteLine("It took you " + attempts + " attempts to roll a six.");

            // waits before closing
            Console.ReadKey();
        }
    }
}
