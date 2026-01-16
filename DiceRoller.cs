using System;

namespace DotNetDice
{
    class DiceRoller
    {
        private Random random;
        
        public DiceRoller()
        {
            random = new Random();
        }
        
        public int[] RollDice(int numberOfRolls)
        {
            // Array to store counts for sums 2-12 (index 0 = sum of 2, index 10 = sum of 12)
            int[] rollCounts = new int[11];
            
            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = random.Next(1, 7); // Roll first die (1-6)
                int die2 = random.Next(1, 7); // Roll second die (1-6)
                int sum = die1 + die2;
                
                rollCounts[sum - 2]++; // Increment count for this sum
            }
            
            return rollCounts;
        }
    }
}
