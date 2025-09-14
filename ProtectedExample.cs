using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class ProtectedExample
    {

        // Base class
        public class Person
        {
            protected int employeeID;
            protected string employeeName;
            protected string address;
        }

        // Derived class
        public class Employee : Person
        {
            public void SetEmployeeDetails(int id, string name, string addr)
            {
                employeeID = id;
                employeeName = name;
                address = addr;
            }

            public void DisplayEmployeeDetails()
            {
                Console.WriteLine($"ID: {employeeID}, Name: {employeeName}, Address: {address}");
            }
        }

        private class Program
        {
            static void Main(string[] args)
            {
                Employee emp = new Employee();
                emp.SetEmployeeDetails(224, "Gargi", "24,Pandharpur");
                emp.DisplayEmployeeDetails();
            }
        }
    }
}
