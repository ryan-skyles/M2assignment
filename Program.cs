using M2assignment;
using System;
using System.Threading.Tasks;

internal class Program
{
    private static void Main(string[] args)
    {
        DiceRoll dr = new DiceRoll();
        int rolls;

        System.Console.WriteLine("Welcome to the dice throwing simulator!");
        System.Console.WriteLine("How many dice rolls would you like to simulate?");

        rolls = int.Parse(System.Console.ReadLine());

        System.Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        System.Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.\r\n");
        System.Console.WriteLine($"Total number of rolls = {rolls}");

        dr.RollDice(rolls);

        int[] results = dr.RollDice(rolls);

        for (int i = 0; i < results.Length; i++)
        {
            int diceTotal = i + 2;
            double percentage = (double)results[i] / rolls * 100;
            int stars = (int)Math.Round(percentage);

            string starline = new string('*', stars);
            System.Console.WriteLine($"{diceTotal}: {starline}");
        }

        System.Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}