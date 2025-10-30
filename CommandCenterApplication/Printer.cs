using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class Printer
    {
        public static void DashLine()
        {
            Console.WriteLine("-------------------------------------------");
        }
        public static void Blank()
        {
            Console.WriteLine();
        }
        public static void Frame(string line)
        {
            DashLine();
            Console.WriteLine(line);
            DashLine();
        }
        public static void Error(string message)
        {
            DashLine();
            Console.WriteLine(message);
            Console.WriteLine("Type 'Help' To See All The Available Commands.");
            DashLine();
        }
        public static void KeyValue(string key, object value)
        {
            Console.WriteLine($"{key}: {value}");
        }
        public static void PrintInLine(string text)
        {
            Console.WriteLine(text);
        }
        public static void PrintLine(string text = "")
        {
            Console.WriteLine(text);
        }
    }
}
