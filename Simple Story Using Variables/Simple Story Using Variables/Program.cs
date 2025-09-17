using System;

namespace Simple_Story_Using_Variables
{
    class Program
    {
        static void Main(string[] args)
        {
            string name, food, creature, store;


            Console.WriteLine("What is your name?");
            name = Console.ReadLine();

            Console.WriteLine("What is your favorite food?");
            food = Console.ReadLine();

            Console.WriteLine("Name a mythical creature");
            creature = Console.ReadLine();
            
            Console.WriteLine("Give a store name");
            store = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine(name + " went to " + store + " to buy " + food + " until suddenly he was attacked by a " + creature + " and then got injured!");



            Console.ReadKey();
        }
    }
}
