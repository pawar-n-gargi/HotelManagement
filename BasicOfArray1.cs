using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class BasicOfArray1
    {

        static void Main()
        {
            int[] arr = { 5, 10, 15, 20, 25 };

            // Assignment 1: Sum of array values
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine("Sum of array values: " + sum);

            // Assignment 2: Average value of array elements
            double average = (double)sum / arr.Length;
            Console.WriteLine("Average value of array elements: " + average);
        }
    }

}

