using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class CommandCenter
    {
        public string UserName { get; private set; }
        public bool IsOperational { get; private set; }
        public int CommandsProcessed { get; private set; }

        private readonly List<string> _commandHistory = new List<string>();
        public IReadOnlyList<string> CommandHistory => _commandHistory;

        private readonly Dictionary<string, ICommand> _commands;
        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;

            _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                { "Help",             new HelpCommand()             },
                { "Status",           new StatusCommand()           },
                { "Set_name",         new SetNameCommand()          },
                { "Exit",             new ExitCommand()             },
                //Part 4
                { "History",          new HistoryCommand()          },
                { "SearchHistory",    new SearchHistoryCommand( )   },
                { "Diagnostics",      new RunDiagnosticsCommand()   },

            };
        }
        public async Task RunAsync()
        {
            Printer.Blank();
            Printer.PrintLine("====== Welcome To The Command Center ====== ");
            Printer.PrintLine(" System Is Ready to Receive Your Commands :)  ");
            Printer.PrintLine("============================================");
            Printer.Blank();
            Printer.PrintLine("Type 'Help' To See All The Available Commands.");

            while (IsOperational)
            {
                Printer.PrintInLine($"{UserName}> ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input)) 
                    continue;

                string key = input.Trim();

                if (_commands.TryGetValue(key, out ICommand cmd))
                {
                    await cmd.Execute(this);
                    CommandsProcessed++;
                    _commandHistory.Add(key);
                }
                else
                {
                    Console.WriteLine("---------------------------------------------");
                    Console.WriteLine("             Invalid command !");
                    Console.WriteLine("  Type 'Help' To See The Available Commands. ");
                    Console.WriteLine("---------------------------------------------");

                }
            }
        }

        public void ShowHelp()
        {
            Printer.Frame("            The Available Commands:          ");

            foreach (var kv in _commands)
            Console.WriteLine($" - {kv.Key}");
            Printer.DashLine();
            Printer.Blank();
        }
        public void ChangeUserName()
        {
            while (true)
            {
                Printer.Frame("           Enter a New Username:           ");
                string newName = Console.ReadLine();

                if (string.IsNullOrEmpty(newName))
                {
                    Printer.PrintLine("        Username Cannot Be Empty!              ");
                    Printer.PrintLine("    Try Entering a Valid Username Again..      ");
                    Printer.Blank();
                    continue;
                }
                newName = newName.Trim(); 
                UserName = newName;
                Printer.Blank();
                Printer.Frame($" Your Username Has Been Updated To: {newName}");
                break;
            }
        }
        public void ShowStatus()
        {
            Printer.Frame("           The System Status:  ");
            Printer.KeyValue("Username", UserName);
            Printer.KeyValue("Operational Status", IsOperational);
            Printer.KeyValue("Commands Processed", CommandsProcessed);
            Printer.DashLine();
            Printer.Blank();
        }
        public void Shutdown()
        {
            Printer.Frame("           System Shutting Down...            ");
            Printer.PrintLine("  Thank you For Using The Command Center :) ");
            Printer.PrintLine();
            IsOperational = false;
        }
    }
}
