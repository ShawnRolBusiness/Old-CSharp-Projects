using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            double firstQuarter, secondQuarter, thirdQuarter, fourthQuarter;



            Console.Write("Enter First Quarter : ");
            firstQuarter = Convert.ToDouble(Console.ReadLine());

            if (firstQuarter > 100)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            else if (firstQuarter < 0)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            Console.Write("Enter Second Quarter : ");
            secondQuarter = Convert.ToDouble(Console.ReadLine());

            if (secondQuarter > 100)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            else if (secondQuarter < 0)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            Console.Write("Enter Third Quarter : ");
            thirdQuarter = Convert.ToDouble(Console.ReadLine());

            if (thirdQuarter > 100)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            else if (thirdQuarter < 0)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            Console.Write("Enter Fourth Quarter : ");
            fourthQuarter = Convert.ToDouble(Console.ReadLine());

            if (fourthQuarter > 100)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            else if (fourthQuarter < 0)
            {
                Console.WriteLine("ERROR" + "\n" + "The number must be within 0-100");
                Console.ReadKey();
                Environment.Exit(0);
            }

            double average = (firstQuarter + secondQuarter + thirdQuarter + fourthQuarter) / 4;

            Console.WriteLine("Average : " + Math.Round(average));
            Console.Write("Remarks : ");

            if (average == 100)
            {
                Console.Write("ARE YOU A GENIUS?!?!?!"); // ;P
            }

            else if (average >= 90)
            {
                Console.Write("Excellent");
            }

            else if (average >= 86)
            {
                Console.Write("Very Good");
            }

            else if (average >= 81)
            {
                Console.Write("Good");
            }

            else if (average >= 75)
            {
                Console.Write("Fair");
            }

            else
            {
                Console.Write("Failed");
            }

            Console.ReadKey();
        }
    }
}
