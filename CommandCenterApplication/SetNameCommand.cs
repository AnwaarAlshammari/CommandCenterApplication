using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class SetNameCommand : ICommand
    {
        public string Name => "set_name";

        public Task Execute(CommandCenter center)
        {
            center.ChangeUserName();
            return Task.CompletedTask;

        }
    }
}
