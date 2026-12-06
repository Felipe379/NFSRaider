using NFSRaider.Cli;
using NFSRaider.Enums;
using System;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Threading;
using Xunit;

namespace NFSRaider.Tests.CLI
{
    public class CliCommandLineTests
    {
        private static (int ExitCode, CliOptions Options, string Output, string Error) Run(params string[] args)
        {
            CliOptions captured = null;
            var stdout = new StringWriter();
            var stderr = new StringWriter();

            var parseResult = CliCommandLine.Create((o, ct) =>
            {
                captured = o;
                return 0;
            }).Parse(args, CliCommandLine.Parser);

            var exitCode = CliCommandLine.InvokeAsync(parseResult, new InvocationConfiguration { Output = stdout, Error = stderr }, CancellationToken.None).GetAwaiter().GetResult();

            return (exitCode, captured, stdout.ToString(), stderr.ToString());
        }

        [Fact]
        public void ShouldUseInterfaceDefaults()
        {
            var hash = Run("hash", "--strings", "a").Options;
            Assert.Equal(CliCommand.Hash, hash.Command);
            Assert.Equal(HashType.Bin, hash.HashTypes);
            Assert.Equal(Math.Max(1, Environment.ProcessorCount / 2), Run("hash-file", "--file", "x").Options.Threads);

            var unhash = Run("unhash", "--hashes", "0x1").Options;
            Assert.True(unhash.MainKeys);
            Assert.True(unhash.UserKeys);
            Assert.Equal(CaseOptions.None, unhash.Case);
            Assert.Equal(Endianness.BigEndian, unhash.Endianness);
            Assert.Equal(1, unhash.Min);
            Assert.Equal(6, unhash.Max);
            Assert.True(unhash.Repetition);
            Assert.Equal(string.Empty, unhash.Prefixes);

            var unhashFile = Run("unhash-file", "--file", "x").Options;
            var layout = Assert.Single(unhashFile.Layout);
            Assert.Equal(FileLayoutFieldType.Read, layout.Type);
            Assert.Equal("0", unhashFile.Start);
            Assert.Equal("0", unhashFile.End);
        }

        [Fact]
        public void ShouldUseHashDiffDefaultsWithoutHashes()
        {
            var result = Run("hash-diff");

            Assert.Equal(0, result.ExitCode);
            Assert.Equal(CliCommand.HashDiff, result.Options.Command);
            Assert.Null(result.Options.Hashes);
            Assert.Equal(64, result.Options.MaxPosition);
            Assert.Equal(3, result.Options.MinGroup);
            Assert.True(result.Options.Pairs);
            Assert.Equal(string.Empty, result.Options.Tails);
        }

        [Fact]
        public void ShouldParseEnumNamesIgnoringCase()
        {
            var options = Run("unhash", "--hashes", "0x1", "--type", "vltbin", "--endianness", "littleendian", "--case", "ALL").Options;

            Assert.Equal(HashType.VltBin, options.HashTypes);
            Assert.Equal(Endianness.LittleEndian, options.Endianness);
            Assert.Equal(CaseOptions.All, options.Case);
        }

        [Theory]
        [InlineData("unhash --hashes 0x1 --type vlt6", "Invalid --type 'vlt6'. Valid: Bin, Vlt, Vlt64, VltBin, VltVlt")]
        [InlineData("unhash --hashes 0x1 --type 2", "Invalid --type '2'")]
        [InlineData("unhash --hashes 0x1 --threads 0", "--threads")]
        [InlineData("unhash --hashes 0x1 --threads abc", "--threads")]
        [InlineData("unhash --hashes 0x1 --max 101", "--max")]
        [InlineData("hash --strings a --type ,", "Invalid --type ','")]
        [InlineData("unhash --hashes 0x1 --game ,", "Invalid --game ','")]
        [InlineData("hash-diff --max-position 65", "--max-position must be a number between 1 and 64")]
        [InlineData("hash-diff --min-group 1", "--min-group must be a number between 2 and 100")]
        [InlineData("", "Valid commands: unhash, unhash-file, hash, hash-file, unresolved, export-keys, hash-diff")]
        public void ShouldRejectInvalidValuesListingTheValidOnes(string options, string expected)
        {
            var result = Run(options.Split(' ', StringSplitOptions.RemoveEmptyEntries));

            Assert.Equal(1, result.ExitCode);
            Assert.Contains(expected, result.Error);
        }

        [Fact]
        public void ShouldAcceptAllTypesWhenHashing()
        {
            var result = Run("hash", "--strings", "a", "--type", "all");

            Assert.Equal(0, result.ExitCode);
            Assert.Equal(HashType.Bin | HashType.Vlt | HashType.Vlt64 | HashType.VltBin | HashType.VltVlt, result.Options.HashTypes);
        }

        [Fact]
        public void ShouldAcceptOnlyOneTypeWhenNotHashing()
        {
            var result = Run("unhash", "--hashes", "0x1", "--type", "Bin,Vlt");

            Assert.Equal(1, result.ExitCode);
            Assert.Contains("accepts a single value for 'unhash'", result.Error);
        }

        [Fact]
        public void ShouldCombineTheGameList()
        {
            Assert.Equal(Game.Carbon | Game.Shared, Run("unresolved", "--game", "Carbon,Shared").Options.GameFilter);
        }

        [Theory]
        [InlineData("read,skip:4,read", 3, 4)]
        [InlineData("Skip:0x10", 1, 16)]
        public void ShouldParseTheLayout(string layout, int count, int skipSize)
        {
            var parsed = Run("unhash-file", "--file", "x", "--layout", layout).Options.Layout;

            Assert.Equal(count, parsed.Count);
            Assert.Equal(skipSize, parsed.Single(c => c.Type == FileLayoutFieldType.Skip).Size);
        }

        [Theory]
        [InlineData("skip:0")]
        [InlineData("skip")]
        [InlineData("jump")]
        [InlineData(",")]
        public void ShouldRejectInvalidLayoutItems(string layout)
        {
            var result = Run("unhash-file", "--file", "x", "--layout", layout);

            Assert.Equal(1, result.ExitCode);
            Assert.Contains("Invalid --layout item", result.Error);
        }

        [Fact]
        public void ShouldReadListTextFromFile()
        {
            var path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "a b,c\nd");

                Assert.Equal("a b,c\nd", Run("unhash", "--hashes", "0x1", "--prefixes-file", path).Options.Prefixes);
                Assert.Equal("a b,c\nd", Run("unhash", "--hashes-file", path).Options.Hashes);

                var missing = Run("unhash", "--hashes", "0x1", "--prefixes-file", path + ".missing");
                Assert.Equal(1, missing.ExitCode);
                Assert.Contains("File not found for --prefixes-file", missing.Error);

                using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    var locked = Run("unhash", "--hashes", "0x1", "--prefixes-file", path);
                    Assert.Equal(1, locked.ExitCode);
                    Assert.Contains("Cannot read --prefixes-file file", locked.Error);
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Theory]
        [InlineData("unhash", "Option --hashes or --hashes-file is required")]
        [InlineData("unhash --hashes 0x1 --suffixes a --suffixes-file x", "Use --suffixes or --suffixes-file, not both")]
        [InlineData("hash-diff --tails a --tails-file x", "Use --tails or --tails-file, not both")]
        public void ShouldRequireOneOfTextOrFile(string commandLine, string expected)
        {
            var result = Run(commandLine.Split(' ', StringSplitOptions.RemoveEmptyEntries));

            Assert.Equal(1, result.ExitCode);
            Assert.Contains(expected, result.Error);
        }

        [Fact]
        public void ShouldKeepStringsStartingWithAtAsText()
        {
            Assert.Equal("@abc", Run("hash", "--strings", "@abc").Options.Strings);
        }

        [Fact]
        public void ShouldAcceptValuesStartingWithDash()
        {
            Assert.Equal("-LOD,_A", Run("unhash", "--hashes", "0x1", "--suffixes", "-LOD,_A").Options.Suffixes);
        }
    }
}
