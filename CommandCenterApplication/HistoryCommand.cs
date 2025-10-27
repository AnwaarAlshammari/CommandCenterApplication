using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class HistoryCommand : ICommand
    {
        public string Name => "History";

        public Task Execute(CommandCenter center)
        {
            if (center.CommandHistory.Count == 0)
            {
                Console.WriteLine("The History Is Empty");
                return Task.CompletedTask;
            }
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("           The Command History:            ");
            Console.WriteLine("-------------------------------------------");

            int i = 1;
            foreach (var cmd in center.CommandHistory)
            {
                Console.WriteLine($"{i}- {cmd}");
                i++;
            }
            Console.WriteLine();
            Console.WriteLine("-------------------------------------------");
            return Task.CompletedTask;

        }
    }
}
