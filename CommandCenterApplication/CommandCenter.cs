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
            Console.WriteLine();
            Console.WriteLine("====== Welcome To The Command Center ====== ");
            Console.WriteLine(" System Is Ready to Receive Your Commands :)  ");
            Console.WriteLine("============================================");
            Console.WriteLine();
            Console.WriteLine("Type 'Help' To See All The Available Commands.");

            while (IsOperational)
            {
                Console.Write($"{UserName}> ");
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
            Console.WriteLine();
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("         The Available Commands:           ");
            Console.WriteLine("-------------------------------------------");


            foreach (var kv in _commands)
                Console.WriteLine($" - {kv.Key}");
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("-------------------------------------------");

            Console.WriteLine();
        }
        public void ChangeUserName()
        {
            while (true)
            {
                Console.WriteLine("-------------------------------------------");
                Console.WriteLine("           Enter a New Username:           ");
                Console.WriteLine("-------------------------------------------");
                string newName = Console.ReadLine();
                if (string.IsNullOrEmpty(newName))
                {
                    Console.WriteLine("-------------------------------------------");
                    Console.WriteLine("        Username Cannot Be Empty!");
                    Console.WriteLine("    Try Entering a Valid Username Again..  ");
                    continue;
                }
                newName = newName.Trim();
                UserName = newName;
                Console.WriteLine();
                Console.WriteLine("---------------------------------------------------------------------");
                Console.WriteLine("       Awesome! Your Username Has Been Successfully Updated to       ");
                Console.WriteLine("                           '" + newName + "'");
                Console.WriteLine("---------------------------------------------------------------------");

                break;
            }
        }
        public void ShowStatus()
        {
            Console.WriteLine();
            Console.WriteLine("--------------------------- ");
            Console.WriteLine("----- System Status ------- ");
            Console.WriteLine("--------------------------- ");
            Console.WriteLine($"Username:   {UserName}");
            Console.WriteLine($"Operational Status:  {IsOperational}");
            Console.WriteLine($"Commands Processed:   {CommandsProcessed}");
            Console.WriteLine("---------------------------");
            Console.WriteLine("--------------------------- ");

        }
        public void Shutdown()
        {
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("           System Shutting Down...            ");
            Console.WriteLine("    Thank you For Using The Command Center :) ");
            Console.WriteLine("----------------------------------------------");

            IsOperational = false;
        }
    }
}
