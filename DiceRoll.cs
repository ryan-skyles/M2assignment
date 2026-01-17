using System;
using System.Collections.Generic;
using System.Text;

namespace M2assignment
{
    internal class DiceRoll
    {
        public int[] RollDice(int rolls) // RollDice method to return an array
        {
            int[] results = new int[11]; // creates an array of 12 places 
            Random rand = new Random(); // calls Random number class

            for (int i = 0; i < rolls; i++) //iterates through and counts the amount of rolls 
            {
                int die1 = rand.Next(1, 7); // first dice roll
                int die2 = rand.Next(1, 7); // second dice roll

                int total = die1 + die2; // total of both dice rolls 
                results[total - 2]++; // sets the number to the correct arrary place
            }
            return results;
        }
            
        
    }
}
