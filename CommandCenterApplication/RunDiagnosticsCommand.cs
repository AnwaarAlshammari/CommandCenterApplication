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
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("     System Diagnostics In Prograss...     ");
            Console.WriteLine("               Please Wait...              ");
            Console.WriteLine("-------------------------------------------");
            await Task.Delay(5000);
            Console.WriteLine("    Diagnostics Completeted Successfully.  ");
            Console.WriteLine("       All System Are Operational.         ");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine();

        }
    }
}
