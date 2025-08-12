using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace foreachloop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[] { 10, 20, 30, 40, 50 };
            Console.WriteLine("Array elements are:");
            foreach(int i in num)
            {
                Console.WriteLine(i);
            }
            string[] message = new string[] { "Please", " get", " recharge", " to your", " Mobile" };
            Console.WriteLine("Message delivered is:");
            foreach(string i in message)
            {
                Console.Write(i);
            }
        }
    }
}
