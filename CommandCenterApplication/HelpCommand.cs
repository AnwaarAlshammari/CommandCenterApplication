using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class HelpCommand : ICommand
    {
        public string Name => "help";
        public void Execute(CommandCenter center) 
        {
            center.ShowHelp();
        }
    }
}
