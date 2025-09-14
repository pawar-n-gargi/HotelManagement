using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal interface GenericCollection
    {

        static void Main(string[] args)
        {
            // HASHSET Example
            HashSet<int> set1 = new HashSet<int>() { 1, 2, 3, 4, 5 };
            HashSet<int> set2 = new HashSet<int>() { 4, 5, 6, 7 };

            Console.WriteLine("Initial HashSet (set1):");
            foreach (var item in set1)
            {
                Console.Write(item + " ");
            }

            // Insert (Add)
            set1.Add(6);
            Console.WriteLine("\n\nAfter Adding 6:");
            foreach (var item in set1)
            {
                Console.Write(item + " ");
            }

            // Remove
            set1.Remove(2);
            Console.WriteLine("\n\nAfter Removing 2:");
            foreach (var item in set1)
            {
                Console.Write(item + " ");
            }

            // UnionWith
            set1.UnionWith(set2);
            Console.WriteLine("\n\nAfter UnionWith set2:");
            foreach (var item in set1)
            {
                Console.Write(item + " ");
            }

            // IntersectionWith
            set1.IntersectWith(set2);
            Console.WriteLine("\n\nAfter IntersectWith set2:");
            foreach (var item in set1)
            {
                Console.Write(item + " ");
            }

            Console.WriteLine("\n\n===");

        }
    }
}