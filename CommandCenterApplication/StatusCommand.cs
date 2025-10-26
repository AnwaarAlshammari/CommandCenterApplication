using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class StatusCommand : ICommand
    {
        public string Name => "status";
        public void Execute(CommandCenter center)
        {
            center.ShowStatus();
        }
    }
}
