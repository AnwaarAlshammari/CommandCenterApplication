using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class RunDiagnosticsCommand : ICommand
    {
    public string Name => "Diagnostics";
    public async Task Execute(CommandCenter center)
        {
            Printer.DashLine();
            Printer.PrintLine("     System Diagnostics In Prograss...     ");
            Printer.PrintLine("               Please Wait...              ");
            Printer.DashLine();

            await Task.Delay(5000);

            Printer.PrintLine("    Diagnostics Completeted Successfully.  ");
            Printer.PrintLine("       All System Are Operational.         ");
            Printer.DashLine();
            Printer.Blank();
        }
    }
}
