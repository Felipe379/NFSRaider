using NFSRaider.Enums;
using NFSRaider.Hash;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace NFSRaider.Tests
{
    public class HashFactoryTests
    {
        private static readonly string[] Values = Enumerable.Range(0, 65)
            .Select(length => new string(Enumerable.Range(0, length).Select(i => (char)('A' + i % 26)).ToArray()))
            .Concat(new[]
            {
                "a",
                "é",
                "ação",
                "€uro",
                "Ω",
                "ÿ",
                "ÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿÿ",
                "CAR_PART_LOD_A",
                "0x1234abcd",
                "Mixed Case 123",
                "tab\tand\nnewline",
            })
            .ToArray();

        public static IEnumerable<object[]> InstancesToHashEveryTypeAndValue => Enum.GetValues(typeof(HashType))
            .Cast<HashType>()
            .SelectMany(hashType => Values.Select(value => new object[] { hashType, value }));

        [Theory]
        [MemberData(nameof(InstancesToHashEveryTypeAndValue))]
        public void ShouldComputeHashCorrectly(HashType hashType, string value)
        {
            var actual = HashFactory.GetHashType(hashType).Hash(value);

            Assert.Equal(ReferenceHashes.Hash(hashType, value), actual);
        }

        [Theory]
        [MemberData(nameof(InstancesToHashEveryTypeAndValue))]
        public void ShouldContinueHashFromAbsorbedPrefixes(HashType hashType, string value)
        {
            var hashFactory = HashFactory.GetHashType(hashType);
            var bytes = hashFactory.GetBytes(value);
            var expected = hashFactory.Hash(value);

            for (int first = 0; first <= bytes.Length; first++)
            {
                for (int second = first; second <= bytes.Length; second++)
                {
                    var state = hashFactory.Begin();
                    hashFactory.Absorb(ref state, bytes.AsSpan(0, first));
                    hashFactory.Absorb(ref state, bytes.AsSpan(0, second));

                    Assert.Equal(expected, hashFactory.Finish(state, bytes));
                }
            }
        }

        public static IEnumerable<object[]> InstancesToHashKnownVltCollisionsToTheSameValue => File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Data", "VltCollisions.txt"))
            .Select(line => Regex.Match(line, @"^0x(?<hash>[0-9A-Fa-f]{8}) - (?<values>.+)$"))
            .Where(match => match.Success)
            .Select(match => new object[] { Convert.ToUInt64(match.Groups["hash"].Value, 16), match.Groups["values"].Value.Split(" / ") });

        [Theory]
        [MemberData(nameof(InstancesToHashKnownVltCollisionsToTheSameValue))]
        public void ShouldHashKnownVltCollisionsToTheSameValue(ulong expected, string[] values)
        {
            var hashFactory = HashFactory.GetHashType(HashType.Vlt);

            Assert.True(values.Length > 1);
            Assert.All(values, value => Assert.Equal(expected, hashFactory.Hash(value)));
        }

        [Theory]
        [InlineData(HashType.Bin, "BIN")]
        [InlineData(HashType.Vlt, "VLT")]
        [InlineData(HashType.Vlt64, "VLT64")]
        public void ShouldHashRealPairsFromHistory(HashType hashType, string typeName)
        {
            var hashFactory = HashFactory.GetHashType(hashType);
            var pairs = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Data", "RealHashPairs.txt"))
                .Where(line => !line.StartsWith(':'))
                .Select(line => line.Split(" :: ", 3))
                .Where(fields => fields[1] == typeName)
                .Select(fields => (Hash: Convert.ToUInt64(fields[0], 16), Value: fields[2]))
                .ToList();

            Assert.NotEmpty(pairs);
            Assert.DoesNotContain(pairs, pair => hashFactory.Hash(pair.Value) != pair.Hash);
        }

        [Theory]
        [InlineData("", 0xFFFFFFFFUL)]
        [InlineData("a", 0x40UL)]
        [InlineData("ab", 0x8A2UL)]
        [InlineData("Bb", 0x4A3UL)]
        [InlineData("CA", 0x4A3UL)]
        public void ShouldComputeKnownBinHashes(string value, ulong expected)
        {
            Assert.Equal(expected, HashFactory.GetHashType(HashType.Bin).Hash(value));
        }

        [Theory]
        [InlineData(HashType.Vlt, "C_UP", 0x4057CE63UL)]
        [InlineData(HashType.Vlt, "smacknoworld", 0x493A8A87UL)]
        [InlineData(HashType.Vlt, "xett_roadsk_smka", 0xCCF51B5CUL)]
        [InlineData(HashType.Vlt, "AEMS_animatedobject_SingaporeParent_Bank", 0xAB116079UL)]
        [InlineData(HashType.Vlt64, "ReputationAward", 0x0E9A8B1492433E52UL)]
        [InlineData(HashType.Vlt64, "xett_roadsk_smka", 0xEBDA77C95B34BC90UL)]
        public void ShouldComputeKnownGameHashes(HashType hashType, string value, ulong expected)
        {
            Assert.Equal(expected, HashFactory.GetHashType(hashType).Hash(value));
        }
    }
}
