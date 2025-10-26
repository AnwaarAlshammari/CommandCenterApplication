using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace CommandCenterApplication
{
    public class Program
    {
        static void Main(string[] args)
        {
            CommandCenter center = new CommandCenter();
            center.Run();
        }
    }
}
