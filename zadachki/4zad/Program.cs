using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> stack = new Stack<string>();
            Console.WriteLine("Въведете редове. За Undo напишете: undo. За приключване: exit.");

            while (true)
            {
                string line = Console.ReadLine();

                if (line == null) break;

                if (line.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (line.Equals("undo", StringComparison.OrdinalIgnoreCase))
                {
                    if (stack.Count > 0)
                    {
                        stack.Pop();
                    }
                    else
                    {
                        Console.WriteLine("(няма действие за undo)");
                    }
                }
                else
                {

                    stack.Push(line);
                }


                Console.WriteLine("Текущ текст (от началото):");
                Console.WriteLine(string.Join(Environment.NewLine, stack.ToArray()));
                Console.WriteLine("----");
            }
        }
    }
}
