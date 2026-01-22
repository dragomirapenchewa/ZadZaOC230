using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7zad
{
    internal class PrintQueueWithUndo
    {
        class Document
        {
            public string Name { get; set; }
            public int Pages { get; set; }
            public Document(string name, int pages)
            {
                Name = name;
                Pages = pages;
            }
        }
    }
}
