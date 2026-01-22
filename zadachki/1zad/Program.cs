using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1zad
{
    internal class Program
    {

        static void Main(string[] args)
        {
            string input = Console.ReadLine();

          
            Stack<char> stack = new Stack<char>();
            foreach (char c in input)
            {
                stack.Push(c);
            }

            char[] reversed = new char[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                reversed[i] = stack.Pop();
            }

            string output = new string(reversed);
            Console.WriteLine(output);
        }
    }
}
