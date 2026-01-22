using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace _7zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<Document> printQueue = new Queue<Document>();
            Stack<Document> printedHistory = new Stack<Document>();

            Console.WriteLine("Въведете документи във формата: име страници. За край изпишете: done");
            while (true)
            {
                string line = Console.ReadLine();
                if (line == null) break;
                line = line.Trim();
                if (line.Equals("done", StringComparison.OrdinalIgnoreCase)) break;
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;

                string name = parts[0];
                if (!int.TryParse(parts[1], out int pages)) continue;

                printQueue.Enqueue(new Document(name, pages));
            }

            Console.WriteLine("Команды: print ( отпечатване на следващия документ ), undo (върни последното отпечатано), exit");
            while (true)
            {
                string cmd = Console.ReadLine();
                if (cmd == null) break;
                cmd = cmd.Trim().ToLower();

                if (cmd == "exit") break;
                else if (cmd == "print")
                {
                    if (printQueue.Count > 0)
                    {
                        Document d = printQueue.Dequeue();
                 
                        Console.WriteLine($"Документ {d.Name} ({d.Pages} страници) отпечатан");
                        printedHistory.Push(d);
                    }
                    else
                    {
                        Console.WriteLine("Няма документи за печат");
                    }
                }
                else if (cmd == "undo")
                {
                    if (printedHistory.Count > 0)
                    {
                        Document last = printedHistory.Pop();
                       
                        printQueue.Enqueue(last);
                        Console.WriteLine($"Undo: документ {last.Name} върнат в опашката за печат");
                    }
                    else
                    {
                        Console.WriteLine("Няма отпечатани документи за Undo");
                    }
                }
                else
                {
                    Console.WriteLine("Неизвестна команда. Използвайте print, undo, или exit.");
                }

                Console.WriteLine("Текуща опашка:");
                foreach (var d in printQueue)
                {
                    Console.WriteLine($" - {d.Name} ({d.Pages} стр.)");
                }
                Console.WriteLine("История отпечатани:");
                foreach (var d in printedHistory)
                {
                    Console.WriteLine($" - {d.Name} ({d.Pages} стр.)");
                }
            }
        }
    }
}
