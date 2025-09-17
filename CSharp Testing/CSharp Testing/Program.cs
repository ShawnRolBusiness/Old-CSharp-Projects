using System;

namespace CSharp_Testing
{
    class Program
    {
        static void Main(string[] args)
        {
            // Changes Appearance of the terminal.

            Console.Title = "Sky";
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WindowHeight = 40;

            // Writes line/text and starts a conversation.

            Console.WriteLine("A guy named...");

            Console.ReadLine();

            Console.WriteLine("...went to the Grocery store called...");

            Console.ReadLine();

            Console.WriteLine("... they went to go buy...");

            Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("... but Sadly they sold out.");

            Console.ReadKey();
        }
    }
}
