using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class Operators
    {

        static void Main()
        {
            // Variable Declaration
            int g = 22;
            int k = 24;

            // Arithmetic Operators
            Console.WriteLine(" Arithmetic Operators");
            Console.WriteLine($"Addition:{g + k}");
            Console.WriteLine($"Subtraction:{g - k}");
            Console.WriteLine($"Multiplication:{g * k}");
            Console.WriteLine($"Division:{g / k}");
            Console.WriteLine($"Modulus:{g % k}");

            // Relational Operators
            Console.WriteLine(" Comparision Operators");
            Console.WriteLine($"g==k:{g == k}");
            Console.WriteLine($"g!=k:{g != k}");
            Console.WriteLine($"g<k:{g < k}");
            Console.WriteLine($"g>k:{g > k}");
            Console.WriteLine($"g<=k:{g <= k}");
            Console.WriteLine($"g>=k:{g >= k}");

            // Logical Operators
            bool x = true;
            bool y = false;
            Console.WriteLine(" Logical Operators");
            Console.WriteLine($"x && y:{x && y}");
            Console.WriteLine($"x || y:{x || y}");
            Console.WriteLine($"!x:{!x}");
        }
    }

}

