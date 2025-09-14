using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class Dictionary
    {
        static void Main(string[] args)
        {
            // Step 1: Create a Dictionary with 10 elements
            Dictionary<int, string> students = new Dictionary<int, string>()
        {
            {1,"Gargi"},
            {2,"Kiran"},
            {3,"Arjun"},
            {4,"Rutuja"},
            {5,"Vedant"},
            {6,"Anvi"},
            {7,"Jotiram"},
            {8,"Purva"},
            {9,"Raj"},
            {10,"Abhi"}
        };

            // Step 2: Display elements
            Console.WriteLine("Initial Dictionary Elements:");
            foreach (var item in students)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }

            // Step 3: Modify an element 
            Console.WriteLine("\nModifying Key 3...");
            students[3] = "Arjun";

            // Step 4: Remove specific element 
            Console.WriteLine("\nRemoving Key 5...");
            students.Remove(5);

            // Step 5: Filter element using ContainsKey
            Console.WriteLine("\nCheck if Key 8 exists:");
            if (students.ContainsKey(8))
            {
                Console.WriteLine($"Key 8 found → Value: {students[8]}");
            }
            else
            {
                Console.WriteLine("Key 8 not found.");
            }

            // Step 6: Display elements after modification/removal
            Console.WriteLine("\nDictionary after modification and removal:");
            foreach (var item in students)
            {
                Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            }

            // Step 7: Clear dictionary
            Console.WriteLine("\nClearing Dictionary...");
            students.Clear();

            Console.WriteLine($"Total elements after clearing: {students.Count}");

            Console.ReadLine();
        }
    }

}

