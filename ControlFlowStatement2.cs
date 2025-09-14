using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class ControlFlowStatement2
    {

        static void Main()
        {
            // Assignment 2: For Each Loop
            Console.WriteLine("=== Mobile Brand List ===");
            string[] brands = { "Apple", "Samsung", "Nokia", "OnePlus", "Vivo", "Oppo", "Realme", "Sony", "Huawei", "Motorola" };
            foreach (string brand in brands)
            {
                Console.WriteLine(brand);
            }

            Console.WriteLine("\n=== Break Statement ===");
            int sum = 0;
            while (true)
            {
                Console.WriteLine("Enter a number:");
                int num = Convert.ToInt32(Console.ReadLine());

                if (num < 0)
                    break;

                sum += num;
            }
            Console.WriteLine($"Sum of entered numbers: {sum}");

            Console.WriteLine("\n=== Continue Statement ===");
            for (int i = 1; i <= 20; i++)
            {
                if (i % 3 == 0)
                    continue;

                Console.WriteLine(i + " ");
            }
            Console.WriteLine();

            Console.WriteLine("\n=== Go-To Statement ===");
        Start:
            Console.WriteLine("Enter your age (0 - 120): ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 0 || age > 120)
            {
                Console.WriteLine("Invalid age! Try again.");
                goto Start;
            }
            Console.WriteLine($"Valid age entered: {age}");
        }
    }

}
