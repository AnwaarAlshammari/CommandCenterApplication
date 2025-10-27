using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class HelpCommand : ICommand
    {
        public string Name => "Help";
        public Task Execute(CommandCenter center) 
        {
            center.ShowHelp();
            return Task.CompletedTask;
        }
    }
}
