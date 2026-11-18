using NFSRaider.Raider;
using System.Collections.Generic;
using System.IO;

namespace NFSRaider.Cli
{
    public class ConsoleRaiderSender : IRaiderSender
    {
        private readonly ResultsWriter _results;
        private readonly TextWriter _messages;

        public ConsoleRaiderSender(ResultsWriter results, TextWriter messages)
        {
            _results = results;
            _messages = messages;
        }

        public void UpdateFormDuringBruteforce(IEnumerable<RaiderResult> results)
        {
            _results.Write(results);
        }

        public void GenericMessageBoxDuringBruteForce(string title, string text)
        {
            _messages.WriteLine($"[{title}] {text}");
        }

        public void UpdateProgressDuringBruteforce(long testedCandidates, double totalCandidates)
        {
        }
    }
}
