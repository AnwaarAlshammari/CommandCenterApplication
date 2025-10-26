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
        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;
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

                if (input == null)
                {
                    input = "";
                }

                input = input.Trim();
                string command = input.ToLowerInvariant();

                if (command == "")
                {
                    continue;
                }
                if (command.Equals("help", StringComparison.OrdinalIgnoreCase))
                {
                    ShowHelp();
                    CommandsProcessed++;
                }
                else if (command.Equals("Set_name", StringComparison.OrdinalIgnoreCase))
                {
                    SetUserName();
                    CommandsProcessed++;
                }
                else if (command.Equals("Status", StringComparison.OrdinalIgnoreCase))
                {
                    ShowStatus();
                    CommandsProcessed++;
                }
                else if (command.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("System Shutting Down...");
                    Console.WriteLine("Thank you For Using The Command Center.");
                    IsOperational = false;
                }
                else
                {
                    Console.WriteLine("Invalid command !");
                    Console.WriteLine("Type 'Help' To See The Available Commands...");
                }
            }
        }
        private void ShowHelp()
        {
            Console.WriteLine();
            Console.WriteLine("The Available Commands:");
            Console.WriteLine("- Help");
            Console.WriteLine("- Set_name");
            Console.WriteLine("- Status");
            Console.WriteLine("- Exit");
        }
        private void SetUserName()
        {
            string newName = "";

            while (true)
            {
                Console.WriteLine("Enter a New User Name: ");
                newName = Console.ReadLine();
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
        private void ShowStatus()
        {
            Console.WriteLine();
            Console.WriteLine("----- System Status ----- ");
            Console.WriteLine("User Name: " + UserName);
            Console.WriteLine("Operational Status: " + IsOperational);
            Console.WriteLine("Commands Processed: " + CommandsProcessed);
            Console.WriteLine("---------------------------");
        }
    }
}