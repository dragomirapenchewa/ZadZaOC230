using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6zad
{
    internal class Program
    {
        public static int LastRemaining(int n, int k)
            {
                Queue<int> q = new Queue<int>();
                for (int i = 1; i <= n; i++) q.Enqueue(i);

                while (q.Count > 1)
                {
                  
                    for (int i = 1; i < k; i++)
                    {
                        int x = q.Dequeue();
                        q.Enqueue(x);
                    }
                
                    int eliminated = q.Dequeue();
                  
                }

                return q.Dequeue(); 
            }
        static void Main(string[] args)
        {
        
                Console.WriteLine("Въведете: брой деца n и стъпка k (пример: 5 2)");
                var parts = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts == null || parts.Length < 2)
                {
                    Console.WriteLine("Несъвместим вход");
                    return;
                }

                int n = int.Parse(parts[0]);
                int k = int.Parse(parts[1]);

                int last = LastRemaining(n, k);
                Console.WriteLine($"Последното оставащо дете е: {last}");
            
        }
    }
}
