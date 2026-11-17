using NFSRaider.Enums;
using NFSRaider.Hash;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Raider
{
    public class FileHash
    {
        private IRaiderSender Sender { get; }
        private HashFactory HashFactory { get; }
        private string FilePath { get; }
        private bool RemoveDuplicates { get; }
        private int ProcessorCount { get; }

        public FileHash(IRaiderSender sender, HashFactory hashFactory, string filePath, bool removeDuplicates, int processorCount)
        {
            Sender = sender;
            HashFactory = hashFactory;
            FilePath = filePath;
            RemoveDuplicates = removeDuplicates;
            ProcessorCount = processorCount;
        }

        public void HashFromFile(List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            var arrayFromFile = ReadStrings();
            var uniqueCount = RemoveDuplicates ? arrayFromFile.Count : new HashSet<string>(arrayFromFile).Count;
            Sender.GenericMessageBoxDuringBruteForce("Info", $"{uniqueCount} unique strings identified");

            var hashed = new RaiderResult[arrayFromFile.Count];

            Parallel.For(0, hashed.Length, new ParallelOptions { CancellationToken = cancellationToken, MaxDegreeOfParallelism = ProcessorCount }, i =>
            {
                var hashString = arrayFromFile[i];
                hashed[i] = new RaiderResult() { Hash = HashFactory.Hash(hashString), Value = hashString, Status = HashStatus.Known, HashType = HashFactory.HashType };
            });

            results.AddRange(hashed);
        }

        private List<string> ReadStrings()
        {
            var listString = new List<string>();
            var seen = RemoveDuplicates ? new HashSet<string>() : null;

            using (var fileStream = File.OpenRead(FilePath))
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, true))
            {
                var line = string.Empty;

                while ((line = streamReader.ReadLine()) != null)
                {
                    if (!string.IsNullOrEmpty(line) && (seen == null || seen.Add(line)))
                        listString.Add(line);
                }
            }

            return listString;
        }
    }
}
