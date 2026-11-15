using NFSRaider.Enums;
using NFSRaider.Hash;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace NFSRaider.Raider
{
    public class FileHash
    {
        private IRaiderSender Sender { get; }
        private HashFactory HashFactory { get; }
        private string FilePath { get; }

        public FileHash(IRaiderSender sender, HashFactory hashFactory, string filePath)
        {
            Sender = sender;
            HashFactory = hashFactory;
            FilePath = filePath;
        }

        public void HashFromFile(List<RaiderResult> results, CancellationToken cancellationToken = default)
        {
            var arrayFromFile = ReadStrings();
            Sender.GenericMessageBoxDuringBruteForce("Info", $"{arrayFromFile.Distinct().Count()} unique strings identified");

            foreach (var hashString in arrayFromFile)
            {
                cancellationToken.ThrowIfCancellationRequested();
                results.Add(new RaiderResult() { Hash = HashFactory.Hash(hashString), Value = hashString, Status = HashStatus.Known, HashType = HashFactory.HashType });
            }
        }

        private string[] ReadStrings()
        {
            var listString = new List<string>();

            using (var fileStream = File.OpenRead(FilePath))
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8, true))
            {
                var line = string.Empty;

                while ((line = streamReader.ReadLine()) != null)
                {
                    listString.Add(line);
                }
            }

            return listString.ToArray();
        }
    }
}
