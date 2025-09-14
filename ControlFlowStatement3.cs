using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class ControlFlowStatement3
    {


        private class LoopingStatements
        {
            static void Main()
            {
                // Assignment 1: Switch Statement
                Console.WriteLine(" Food Menu ");
                Console.WriteLine("1. Burger - Rs. 120");
                Console.WriteLine("2. Pizza - Rs. 250");
                Console.WriteLine("3. Salad - Rs. 80");
                Console.Write("Enter your choice (1-3): ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("You selected Burger. Price: Rs.40");
                        break;
                    case 2:
                        Console.WriteLine("You selected Pizza. Price: Rs.50");
                        break;
                    case 3:
                        Console.WriteLine("You selected Salad. Price: Rs.60");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                // Assignment 2: Loops
                Console.WriteLine("\n=== For Loop ===");
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"Student {i} is present.");
                }

                Console.WriteLine("\n=== While Loop ===");
                int j = 1;
                while (j <= 10)
                {
                    Console.WriteLine($"Student {j} is present.");
                    j++;
                }

                Console.WriteLine("\n=== Do While Loop ===");
                int k = 1;
                do
                {
                    Console.WriteLine($"Student {k} is present.");
                    k++;
                }
                while (k <= 10);
            }
        }

    }
}
