using NFSRaider.Enums;
using System.Collections.Generic;

namespace NFSRaider.Results
{
    public class ResultsFileSummary
    {
        public int Lines { get; set; }
        public int Results { get; set; }
        public int KnownStarts { get; set; }
        public Dictionary<ResultsFileSkip, int> Skipped { get; } = new Dictionary<ResultsFileSkip, int>();
    }
}
