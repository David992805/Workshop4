using System;

namespace Workshop04
{
    //  Calculate percentage with proper input handling
    public class DebugTask
    {
        public void CalculatePercentage()
        {
            Console.Write("Enter marks: ");
            int marks;
            while (!int.TryParse(Console.ReadLine(), out marks))
            {
                Console.Write("Invalid input! Enter an integer for marks: ");
            }

            Console.Write("Enter total: ");
            int total;
            while (!int.TryParse(Console.ReadLine(), out total))
            {
                Console.Write("Invalid input! Enter an integer for total: ");
            }

            // Cast to double to prevent integer division
            double percentage = (double)marks / total * 100;

            Console.WriteLine($"Percentage: {percentage}%");
        }
    }
}
