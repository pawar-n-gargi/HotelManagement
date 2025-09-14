using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class BasicsOfArray
    {
        static void Main()
        {
            int[] arr = { 5, 10, 15, 20, 25, 30, 35 };

            // 1) Print alternate elements
            Console.WriteLine("Alternate elements in the array:");
            for (int i = 0; i < arr.Length; i += 2)
            {
                Console.WriteLine(arr[i] + " ");
            }
            Console.WriteLine();

            // 2) Print number of elements
            Console.WriteLine("\nNumber of elements in the array: " + arr.Length);

            // 3) Find smallest number
            int smallest = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < smallest)
                    smallest = arr[i];
            }
            Console.WriteLine("\nSmallest number in the array: " + smallest);

            // 4) Find largest number
            int largest = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > largest)
                    largest = arr[i];
            }
            Console.WriteLine("\nLargest number in the array: " + largest);
        }
    }

}

