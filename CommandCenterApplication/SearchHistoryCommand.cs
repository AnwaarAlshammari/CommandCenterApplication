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
            Printer.Frame("            Enter Search Term:               ");
            string term = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(term))

            {
                Printer.Frame("       Search Term Cannot Be Empty !        ");
                return Task.CompletedTask;
            }

            term = term.Trim();

            var results = center.CommandHistory
                .Where(c => c.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            if (results.Count == 0)
            {
                Printer.Frame($"    NO Matching Entries Found For '{term}'  ");
                return Task.CompletedTask; 
            }
            string matchText = results.Count == 1 ? "match" : "matches";
            Printer.Frame($"   The Search Results:  ({results.Count} {(matchText)} found) ");

            int index = 1;
            foreach (var r in results)
                {
                Printer.PrintLine($"{index}- {r}");
                index++;
                 }
            Printer.DashLine();
            Printer.Blank();

            return Task.CompletedTask;
        }
    }
}
