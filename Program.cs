using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab02kku
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generation is me");
            string myAgeInput = Console.ReadLine();
            int myAgeint = Int32.Parse(myAgeInput);
            int myyear = 2025 - myAgeint;
            Console.WriteLine(myyear);
            if (myyear >= 2013)
            {
                Console.WriteLine("You are Alpha");
            }
            else if (myyear >= 1997 && myyear <= 2012)
            {
                Console.WriteLine("You are Gen Z");
            }
            else if (myyear >= 1981 && myyear <= 1996)
            {
                Console.WriteLine("You are Millennials");
            }
            else if (myyear <= 1980 && myyear >= 0)
            {
                Console.WriteLine("You are Baby Boomer");
            }
            else
            {
                Console.WriteLine("You are Silent Generation");
            }
        }
    }
}
