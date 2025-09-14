using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class inheritance
    {


        // ----- Single Inheritance ----
        private class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        private class Student : Person
        {
            public void ShowStudentDetails()
            {
                Console.WriteLine($"Student Name: {Name}, Age: {Age}");
            }
        }

        // ---- Multilevel Inheritance ----
        private class Teacher : Person
        {
            public string Subject { get; set; }
        }

        private class Principal : Teacher
        {
            public void ShowPrincipalDetails()
            {
                Console.WriteLine($"Principal Name: {Name}, Age: {Age}, Subject: {Subject}");
            }
        }

        // ---- Hierarchical Inheritance -----
        private class Shape
        {
            public string Colour { get; set; }

            public void DisplayDetails()
            {
                Console.WriteLine($"Shape Color: {Colour}");
            }
        }

        private class Circle : Shape
        {
            public double Radius { get; set; }
        }

        private class Rectangle : Shape
        {
            public double Length { get; set; }
            public double Width { get; set; }
        }

        private class Program
        {
            static void Main()
            {
                // Single Inheritance
                Console.WriteLine("----- Single Inheritance -----");
                Student student = new Student { Name = "Kiran", Age = 25 };
                student.ShowStudentDetails();

                // Multilevel Inheritance
                Console.WriteLine("\n----- Multilevel Inheritance -----");
                Principal principal = new Principal { Name = "Gargi", Age = 24, Subject = "Mathematics" };
                principal.ShowPrincipalDetails();

                // Hierarchical Inheritance
                Console.WriteLine("\n----- Hierarchical Inheritance -----");
                Circle circle = new Circle { Colour = "Red", Radius = 5.5 };
                circle.DisplayDetails();

                Rectangle rectangle = new Rectangle { Colour = "Blue", Length = 10, Width = 5 };
                rectangle.DisplayDetails();
            }
        }

    }
}