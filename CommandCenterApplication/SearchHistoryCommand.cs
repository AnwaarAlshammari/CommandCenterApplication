using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenterApplication
{
    public class SearchHistoryCommand : ICommand
    {
        public string Name => "Search";
        public Task Execute(CommandCenter center)
        {
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("            Enter Search Term:               ");
            Console.WriteLine("---------------------------------------------");
            string term = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(term))

            {
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine("       Search Term Cannot Be Empty !        ");
                Console.WriteLine("--------------------------------------------");
                return Task.CompletedTask;
            }

            term = term.Trim();

            var results = center.CommandHistory
                .Where(c => c.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine($"    NO Matching Entries Found For '{term}'  ");
                Console.WriteLine("----------------------------------------------");
                return Task.CompletedTask; 
            }
            string matchText = results.Count == 1 ? "match" : "matches";
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine($"   The Search Results:  ({results.Count} {(matchText)} found) ");
            Console.WriteLine("----------------------------------------------");
            int index = 1;
            foreach (var r in results)
                {
                Console.WriteLine($"{index}- {r}");
                index++;
                 }
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine();

            return Task.CompletedTask;

        }
    }
}
