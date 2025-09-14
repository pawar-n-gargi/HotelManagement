using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Batch16Oops
{
    internal class internalExample
    {


        public class InternalDemo
        {
            internal void ShowInternalMessage()
            {
                Console.WriteLine("This is an internal method!");
            }
        }

        private class TestInternal
        {
            static void Main(string[] args)
            {
                InternalDemo demo = new InternalDemo();
                demo.ShowInternalMessage();
            }
        }
    }

}

