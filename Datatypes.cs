using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class Datatypes
    {

        static void Main()
        {
            // Input two numbers
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            // Subtraction
            double subtraction = num1 - num2;
            Console.WriteLine($"Subtraction: {num1} - {num2} = {subtraction}");

            // Multiplication
            double multiplication = num1 * num2;
            Console.WriteLine($"Multiplication: {num1} * {num2} = {multiplication}");

            // Division (check for divide by zero)
            if (num2 != 0)
            {
                double division = num1 / num2;
                Console.WriteLine($"Division: {num1} / {num2} = {division}");
            }
            else
            {
                Console.WriteLine("Division not possible (cannot divide by zero).");
            }
        }
    }





}

