using NFSRaider;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Raider;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace NFSRaiderTests
{
    public class FileHashTests
    {
        [Theory]
        [InlineData(true, new[] { "a", "b" })]
        [InlineData(false, new[] { "a", "b", "a" })]
        public void ShouldHashLinesFromFile(bool removeDuplicates, string[] expected)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(file, new[] { "a", "", "b", "a" });

                var hashFactory = HashFactory.GetHashType(HashType.Bin);
                var results = new List<RaiderResult>();
                new FileHash(new FakeRaiderSender(), hashFactory, file, removeDuplicates, 1).HashFromFile(results);

                Assert.Equal(expected, results.Select(r => r.Value));
                Assert.All(results, r => Assert.Equal(hashFactory.Hash(r.Value), r.Hash));
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ShouldNotHashWithMoreThreadsThanChosen(int processorCount)
        {
            var file = Path.GetTempFileName();

            try
            {
                File.WriteAllLines(file, Enumerable.Range(0, 64).Select(i => i.ToString()));

                var hashFactory = new RecordingHashFactory(TimeSpan.FromMilliseconds(5));
                new FileHash(new FakeRaiderSender(), hashFactory, file, true, processorCount).HashFromFile(new List<RaiderResult>());

                Assert.InRange(hashFactory.MaxRunning, 1, processorCount);
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
