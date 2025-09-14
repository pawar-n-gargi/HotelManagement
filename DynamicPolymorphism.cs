using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class DynamicPolymorphism
    {
        private class Vehicle
        {
            public virtual void StartEngine()
            {
                Console.WriteLine("Vehicle engine is started");
            }
        }
        private class Car : Vehicle
        {
            public override void StartEngine()
            {
                Console.WriteLine("Car engine is started");
            }
        }
        private class Truck : Vehicle
        {
            public override void StartEngine()
            {
                Console.WriteLine("Truck engine is started");
            }
        }
        private class Program
        {
            static void Main(string[] args)
            {
                Vehicle myVehicle = new Vehicle();
                myVehicle.StartEngine();

                Vehicle myCar = new Car();
                myCar.StartEngine();

                Vehicle myTruck = new Truck();
                myTruck.StartEngine();
            }
        }
    }
}