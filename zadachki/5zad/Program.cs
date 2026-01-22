using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> queue = new Queue<string>();

            Console.WriteLine("Въведете имена на клиенти. За завършване въведете празен ред.");

            while (true)
            {
                string line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) break;
                queue.Enqueue(line.Trim());
            }
            while (queue.Count > 0)
            {
                string customer = queue.Dequeue();
                Console.WriteLine($"{customer} обслужен" + (IsFemale(customer) ? "а" : ""));
            }

        }

        static bool IsFemale(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            char last = name[name.Length - 1];
            return last == 'a' || last == 'я' || last == 'ь';
        }
    }
}
    
