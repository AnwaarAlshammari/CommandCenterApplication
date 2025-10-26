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

        private readonly Dictionary<string, ICommand> _commands;
        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;

            _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase)
            {
                { "Help",        new HelpCommand()      },
                { "Status",      new StatusCommand()    },
                { "Set_name",    new SetNameCommand()   },
                { "Exit",        new ExitCommand()      }
            };
        }
        public void Run()
        {
            Console.WriteLine(" ==== Welcome To The Command Center ==== ");
            Console.WriteLine("  System Is Ready to Receive Your Commands :)  ");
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
                    cmd.Execute(this);
                    CommandsProcessed++;
                }
                else
                {
                    Console.WriteLine("Invalid command !");
                    Console.WriteLine("Type 'Help' To See The Available Commands...");
                }
            }
        }

        public void ShowHelp()
        {
            Console.WriteLine();
            Console.WriteLine("The Available Commands:");
            foreach (var kv in _commands)
                Console.WriteLine($" {kv.Key}");
            Console.WriteLine();
        }
        public void ChangeUserName()
        {
            while (true)
            {
                Console.WriteLine("Enter a New User Name: ");
                string newName = Console.ReadLine();
                if (string.IsNullOrEmpty(newName))
                {
                    Console.WriteLine("User Name Cannot be Empty!");
                    Console.WriteLine("Try Entering a Valid User Name Again..");
                    Console.WriteLine();
                    continue;
                }
                newName = newName.Trim();
                UserName = newName;
                Console.WriteLine("Awesome! Your User Name Has Been Successfully Updated to " + newName);
                break;
            }
        }
        public void ShowStatus()
        {
            Console.WriteLine();
            Console.WriteLine("----- System Status ----- ");
            Console.WriteLine($"User Name:   {UserName}");
            Console.WriteLine($"Operational Status:  {IsOperational}");
            Console.WriteLine($"Commands Processed:   {CommandsProcessed}");
            Console.WriteLine("---------------------------");
        }
    public void Shutdown()
        {
            Console.WriteLine("System Shutting Down...");
            Console.WriteLine("Thank you For Using The Command Center.");
            IsOperational = false;
        }
    }
}
