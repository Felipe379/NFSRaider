using NFSRaider.Enums;
using NFSRaider.Hash;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NFSRaider.Raider
{
    public class Hash
    {
        private HashFactory HashFactory { get; }
        private IRaiderSender Sender { get; }
        private string TxtStrings { get; }

        public HashSet<string> Strings { get; set; }

        public Hash(IRaiderSender sender, HashFactory hashFactory, string txtStrings)
        {
            Sender = sender;
            HashFactory = hashFactory;
            TxtStrings = txtStrings;
        }

        private void SplitStrings()
        {
            var strings = TxtStrings.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            Strings = new HashSet<string>(strings);

            Sender.GenericMessageBoxDuringBruteForce("Info", $"{Strings.Count} unique strings identified");
        }

        public void HashStrings(CancellationToken cancellationToken)
        {
            SplitStrings();

            var results = new List<RaiderResult>();

            try
            {
                foreach (var item in Strings)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    results.Add(new RaiderResult { Hash = HashFactory.Hash(item), Value = item, Status = HashStatus.Known, HashType = HashFactory.HashType });
                }
            }
            finally
            {
                if (results.Any())
                {
                    Sender.UpdateFormDuringBruteforce(results);
                }
            }
        }
    }
}
