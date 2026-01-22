using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2zad
{
    internal class Program
    {
          static bool AreBracketsBalanced(string s)
        {
                Stack<char> stack = new Stack<char>();
                foreach (char c in s)
                {
                    if (c == '(' || c == '{' || c == '[')
                    {
                        stack.Push(c);
                    }
                    else if (c == ')' || c == '}' || c == ']')
                    {
                        if (stack.Count == 0) return false;

                        char open = stack.Pop();
                        if (!IsMatching(open, c)) return false;
                    }
         
                }
                return stack.Count == 0;
        }

            static bool IsMatching(char open, char close)
            {
                return (open == '(' && close == ')') ||
                       (open == '{' && close == '}') ||
                       (open == '[' && close == ']');
            }

            static void Main()
            {
                string input = Console.ReadLine();
                bool ok = AreBracketsBalanced(input);
                Console.WriteLine(ok ? "true" : "false");
            }
        
    }
}
