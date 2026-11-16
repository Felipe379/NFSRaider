using System.Collections.Generic;

namespace NFSRaider.Raider
{
    public interface IRaiderSender
    {
        void UpdateFormDuringBruteforce(IEnumerable<RaiderResult> results);
        void GenericMessageBoxDuringBruteForce(string title, string text);
        void UpdateProgressDuringBruteforce(long testedCandidates, double totalCandidates);
    }
}
