using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3zad
{
    internal class MinStack
    {
        private Stack<int> mainStack = new Stack<int>();
        private Stack<int> minStack = new Stack<int>();

        public void Push(int x)
        {
            mainStack.Push(x);
            if (minStack.Count == 0)
                minStack.Push(x);
            else
                minStack.Push(Math.Min(x, minStack.Peek()));
        }

        public void Pop()
        {
            if (mainStack.Count == 0) throw new InvalidOperationException("Stack is empty");
            mainStack.Pop();
            minStack.Pop();
        }

        public int? Min()
        {
            if (minStack.Count == 0) return null;
            return minStack.Peek();
        }

        public bool IsEmpty()
        {
            return mainStack.Count == 0;
        }

  
        public int Top()
        {
            if (mainStack.Count == 0) throw new InvalidOperationException("Stack is empty");
            return mainStack.Peek();
        }
    }
}
