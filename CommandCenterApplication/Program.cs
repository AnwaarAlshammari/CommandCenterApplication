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
            //Variables 
            string userName = "Guest";
            bool isOperational = true;
            int commandsProcessed = 0;

            Console.WriteLine(" ==== Welcome To The Command Center ==== ");
            Console.WriteLine("  System Is Ready to Receive Your Commands :)  ");
            Console.WriteLine();
            Console.WriteLine("Type 'Help' To See All The Available Commands.");

            while (isOperational)
            {
                Console.Write($"{userName}> ");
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
                    commandsProcessed++;
                }
                else if (command.Equals("Set_name", StringComparison.OrdinalIgnoreCase))
                {
                    string newName = SetUserName();

                    if (newName != "")
                    {
                        userName = newName;
                        commandsProcessed++;
                    }                
                }

                else if (command.Equals("Status", StringComparison.OrdinalIgnoreCase))
                {
                    ShowStatus(userName, isOperational, commandsProcessed);
                    commandsProcessed++;
                }

                else if (command.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("System Shutting Down...");
                    Console.WriteLine("Thank you For Using The Command Center.");

                    isOperational = false;
                }
                else
                {
                    Console.WriteLine("Invalid command !");
                    Console.WriteLine("Type 'Help' To See The Available Commands...");
                }
            }
        }

        //The Methods
        public static void ShowHelp()
        {
            Console.WriteLine();
            Console.WriteLine("The Available Commands:");
            Console.WriteLine("- Help");
            Console.WriteLine("- Set_name");
            Console.WriteLine("- Status");
            Console.WriteLine("- Exit");
        }

        public static string SetUserName()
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
                }
                else
                {
                    Console.WriteLine("Awesome! Your User Name Has Been Successfully Updated to " + newName);
                    return newName;
                }

            }

        }
        public static void ShowStatus(string userName, bool isOperational, int commandsProcessed)
        {
            Console.WriteLine();
            Console.WriteLine("----- System Status ----- ");
            Console.WriteLine("User Name: " + userName);
            Console.WriteLine("Operational Status: " + isOperational);
            Console.WriteLine("Commands Processed: " + commandsProcessed);
            Console.WriteLine("---------------------------");
        }
    }
}

