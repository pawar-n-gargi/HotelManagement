using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class Enum
    {

        // Define enum for months of the year
        private enum Year
        {
            January,
            February,
            March,
            April,
            May,
            June,
            July,
            August,
            September,
            October,
            November,
            December
        }

        static void Main()
        {
            // Example: change this value to test
            Year month = Year.January;

            if (month == Year.January)
            {
                Console.WriteLine($"{month} is the starting month of the year.");
            }
            else if (month == Year.December)
            {
                Console.WriteLine($"{month} is the ending month of the year.");
            }
            else
            {
                Console.WriteLine($"{month} is a middle month of the year.");
            }
        }
    }


}

