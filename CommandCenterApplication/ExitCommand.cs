using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class ExitCommand : ICommand
    {
        public string Name => "exit";
        public void Execute(CommandCenter center)
        {
            center.Shutdown();
        }
    }
}
