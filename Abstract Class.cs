using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class Abstract_Class
    {


        private abstract class Shape
        {
            // Abstract method 
            public abstract double CalculateArea();

            // Non-abstract method
            public virtual void Display()
            {
                Console.WriteLine("This is a shape.");
            }
        }

        // Derived class: Rectangle
        private class Rectangle : Shape
        {
            private double length;
            private double width;

            public Rectangle(double length, double width)
            {
                this.length = length;
                this.width = width;
            }

            public override double CalculateArea()
            {
                return length * width;
            }

            public override void Display()
            {
                Console.WriteLine($"Rectangle: Length = {length}, Width = {width}, Area = {CalculateArea()}");
            }
        }

        // Derived class: Circle
        private class Circle : Shape
        {
            private double radius;

            public Circle(double radius)
            {
                this.radius = radius;
            }

            public override double CalculateArea()
            {
                return Math.PI * radius * radius;
            }

            public override void Display()
            {
                Console.WriteLine($"Circle: Radius = {radius}, Area = {CalculateArea()}");
            }
        }

        private class Program
        {
            static void Main(string[] args)
            {
                Shape rect = new Rectangle(10, 5);
                Shape circ = new Circle(7);

                rect.Display();
                circ.Display();

                Console.ReadLine();
            }
        }

    }
}
