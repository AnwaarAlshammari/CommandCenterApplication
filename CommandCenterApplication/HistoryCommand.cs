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
                Printer.Frame("The History Is Empty");
                return Task.CompletedTask;
            }
            Printer.Frame("           The Command History:            ");

            int i = 1;
            foreach (var cmd in center.CommandHistory)
            {
                Printer.PrintLine($"{i}- {cmd}");
                i++;
            }
            Printer.Blank();
            Printer.DashLine();
            return Task.CompletedTask;

        }
    }
}
