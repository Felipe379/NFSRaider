using NFSRaider;
using NFSRaider.Raider;
using System.Collections.Generic;

namespace NFSRaiderTests
{
    public class FakeRaiderSender : IRaiderSender
    {
        private object LockResults { get; } = new object();
        private object LockMessages { get; } = new object();

        public List<RaiderResult> Results { get; } = new List<RaiderResult>();
        public List<(string Title, string Text)> Messages { get; } = new List<(string Title, string Text)>();
        public (long Tested, double Total) Progress { get; private set; }

        public void UpdateFormDuringBruteforce(IEnumerable<RaiderResult> results)
        {
            lock (LockResults)
            {
                Results.AddRange(results);
            }
        }

        public void GenericMessageBoxDuringBruteForce(string title, string text)
        {
            lock (LockMessages)
            {
                Messages.Add((title, text));
            }
        }

        public void UpdateProgressDuringBruteforce(long testedCandidates, double totalCandidates)
        {
            Progress = (testedCandidates, totalCandidates);
        }
    }
}
