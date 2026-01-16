using System;

namespace DotNetDice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");
            int numberOfRolls = int.Parse(Console.ReadLine());
            
            // Create an instance of DiceRoller and get the results
            DiceRoller roller = new DiceRoller();
            int[] results = roller.RollDice(numberOfRolls);
            
            // Display the results
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.");
            
            // Display histogram
            for (int i = 0; i < results.Length; i++)
            {
                int sum = i + 2; // Since index 0 represents sum of 2
                int percentage = (int)Math.Round((double)results[i] / numberOfRolls * 100);
                Console.Write($"{sum}: ");
                for (int j = 0; j < percentage; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }
    }
}
