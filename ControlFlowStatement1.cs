using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class ControlFlowStatement1
    {

        static void Main()
        {
            Console.Write("Enter numeric grade (0-100): ");
            int grade = Convert.ToInt32(Console.ReadLine());

            if (grade >= 90 && grade <= 100)
            {
                Console.WriteLine("Grade: A");
            }
            else if (grade >= 80)
            {
                Console.WriteLine("Grade: B");
            }
            else if (grade >= 70)
            {
                Console.WriteLine("Grade: C");
            }
            else if (grade >= 60)
            {
                Console.WriteLine("Grade: D");
            }
            else if (grade >= 0)
            {
                Console.WriteLine("Grade: F");
            }
            else
            {
                Console.WriteLine("Invalid grade entered.");
            }
        }
    }

}

