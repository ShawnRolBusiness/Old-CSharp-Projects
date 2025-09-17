using System;

namespace Speed_Dating_with_Aliens
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Press enter to move on to the next text");
            Console.ReadKey();
            Console.Clear();



            Console.Title = "Light Year Dating";

            Console.WriteLine("Hello welcome to the speed dating app");
            Console.ReadKey();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Light Year Dating");
            Console.ReadKey();

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Do you want to meet an alien? (Answer with a Yes or No)");

            string answer = Console.ReadLine();

            Console.Clear();

            if (answer == "Yes" || answer == "Y" || answer == "Ye" || answer == "Yep" || answer == "Sure" || answer == "Of Course" || answer == "yes")
            {
                MeetAlien();
            }

            else
            {
                Environment.Exit(0);
            }

            

            Console.WriteLine("Do you want to meet another alien? (Answer with a Yes or No)");
            answer = Console.ReadLine();
            Console.Clear();

            if (answer == "Yes" || answer == "Y" || answer == "Ye" || answer == "Yep" || answer == "Sure" || answer == "Of Course" || answer == "yes")
            {
                Question(answer);
            }

            else
            {
                Environment.Exit(0);
            }
            
        }

        static void Question(string answer)
        {
            while (answer == "Yes" || answer == "Y" || answer == "Ye" || answer == "Yep" || answer == "Sure" || answer == "Of Course" || answer == "yes")
            {
                MeetAlien();

                Console.WriteLine("Do you want to meet another alien? (Answer with a Yes or No)");
                answer = Console.ReadLine();
                Console.Clear();

                if (answer == "no" || answer == "No")
                {
                    Environment.Exit(0);
                }
            }





        }


        static void MeetAlien()
        {
            string[] alien = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" }; // 26
            string[] race = { "Sangheili", "Unggoy", "Kig-Yar", "Jiralhanae", "Lekgolo", "Yanme'e", "San'Shyuum", "Huragok" }; // 8

            Random numberGen = new Random();

            string planet = race[numberGen.Next(0, 9)];
            string name = alien[numberGen.Next(0, 27)] + "-" + numberGen.Next(10, 9999);
            int age = numberGen.Next(10, 500);

            Console.WriteLine("Hi, I'm " + name);
            Console.ReadKey();

            Console.WriteLine("I'm " + age + " light years old");
            Console.ReadKey();

            Console.WriteLine("I'm from the planet " + planet);
            Console.ReadKey();
            Console.Clear();
            

        }
    }
}
