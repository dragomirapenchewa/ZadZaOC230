using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var st = new MinStack();
          
            st.Push(3);
            Console.WriteLine("Min: " + st.Min()); 
            st.Push(5);
            Console.WriteLine("Min: " + st.Min()); 
            st.Push(2);
            Console.WriteLine("Min: " + st.Min()); 
            st.Pop();
            Console.WriteLine("Min: " + st.Min()); 
            st.Push(1);
            Console.WriteLine("Min: " + st.Min()); 


            while (!st.IsEmpty())
            {
                Console.WriteLine("Pop " + st.Top());
                st.Pop();
            }

        }
    }
}
