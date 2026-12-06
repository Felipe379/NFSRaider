using NFSRaider.Cli;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Results;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace NFSRaider.Tests.CLI
{
    public class CliAppTests
    {
        private static async Task<(int ExitCode, string Output, string Error)> Run(CancellationToken cancellationToken, params string[] args)
        {
            var stdout = new StringWriter();
            var stderr = new StringWriter();

            var exitCode = await CliApp.RunAsync(args, stdout, stderr, cancellationToken);

            return (exitCode, stdout.ToString(), stderr.ToString());
        }

        private static Task<(int ExitCode, string Output, string Error)> Run(params string[] args)
        {
            return Run(CancellationToken.None, args);
        }

        private static string BinLine(string text)
        {
            return $"{ResultsFile.HashText(HashFactory.GetHashType(HashType.Bin).Hash(text), false, NumericBase.Hexadecimal)} :: BIN :: Known ::  :: {text}";
        }

        [Fact]
        public async Task ShouldHashEachStringForEachType()
        {
            var result = await Run("hash", "--strings", "abc", "d e f", "--type", "Bin,Vlt");

            var lines = result.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            Assert.Equal(0, result.ExitCode);
            Assert.Equal(":Hash :: Type :: Status :: Info :: String:", lines[0]);
            Assert.Equal(5, lines.Length);
            Assert.Contains(BinLine("d e f"), lines);
            Assert.Equal(2, lines.Count(c => c.EndsWith(":: d e f")));
            Assert.Contains("[Info] 2 unique strings identified", result.Error);
        }

        [Fact]
        public async Task ShouldWriteToTheOutputFileWithBom()
        {
            var path = Path.GetTempFileName();

            try
            {
                var result = await Run("hash", "--strings", "abc", "--output", path);

                var bytes = File.ReadAllBytes(path);

                Assert.Equal(0, result.ExitCode);
                Assert.Equal(string.Empty, result.Output);
                Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3));
                Assert.Equal($":Hash :: Type :: Status :: Info :: String:{Environment.NewLine}{BinLine("abc")}{Environment.NewLine}", File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public async Task ShouldUnhashSpaceSeparatedHashesFromASingleValue()
        {
            var bin = HashFactory.GetHashType(HashType.Bin);
            var hashes = string.Join(" ", new[] { "ab", "ba" }.Select(c => ResultsFile.HashText(bin.Hash(c), false, NumericBase.Hexadecimal)));

            var result = await Run("unhash", "--hashes", hashes, "--main-keys", "false", "--user-keys", "false", "--bruteforce", "--variations", "a,b", "--min", "2", "--max", "2");

            var lines = result.Output.Split(Environment.NewLine);

            Assert.Equal(0, result.ExitCode);
            Assert.Contains(lines, c => c.EndsWith(":: ab"));
            Assert.Contains(lines, c => c.EndsWith(":: ba"));
        }

        [Fact]
        public async Task ShouldPrintGroupsAndPairs()
        {
            var hashes = string.Join(" ", new[] { 0, 1, 2, 4, 5, 6, 7 }.Select(n => $"0x{0xDB6BEE00 + (uint)n * 0x121881:X8}")) + " 0xDB6BEE06";

            var result = await Run("hash-diff", "--hashes", hashes, "--main-keys", "false", "--user-keys", "false");

            var lines = result.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            Assert.Equal(0, result.ExitCode);
            Assert.Equal("[Group 1] Character :: position 4 :: 7 hashes :: missing offsets 3", lines[0]);
            Assert.Equal("0xDB6BEE00 :: +0", lines[1]);
            Assert.Contains("[Pair] 0xDB6BEE00 :: 0xDB6BEE06 :: position 0 +6", lines);
            Assert.DoesNotContain(lines, c => c.StartsWith(":Hash"));
        }

        [Fact]
        public async Task ShouldReturnZeroWithNothingToCompare()
        {
            var result = await Run("hash-diff", "--hashes", "zz", "--main-keys", "false", "--user-keys", "false");

            Assert.Equal(0, result.ExitCode);
            Assert.Equal(string.Empty, result.Output);
            Assert.Contains("[Info] 0 hashes, 0 groups, 0 pairs, 0 suggestions", result.Error);
        }

        [Fact]
        public async Task ShouldExplainValidationErrorsWithExitCodeOne()
        {
            var result = await Run("unhash", "--hashes", "0x1", "--main-keys", "false", "--user-keys", "false");

            Assert.Equal(1, result.ExitCode);
            Assert.Equal(string.Empty, result.Output);
            Assert.Contains("You must either use the keys files or try to bruteforce", result.Error);
        }

        [Fact]
        public async Task ShouldPrintHelpWithExitCodeZero()
        {
            var result = await Run("--help");

            Assert.Equal(0, result.ExitCode);
            Assert.All(new[] { "unhash", "unhash-file", "hash", "hash-file", "unresolved", "export-keys" }, c => Assert.Contains(c, result.Output));
        }

        [Fact]
        public async Task ShouldReturn130WhenCancelled()
        {
            var path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "abc");

                using var cancellation = new CancellationTokenSource();
                cancellation.Cancel();

                Assert.Equal(130, (await Run(cancellation.Token, "hash", "--strings", "a")).ExitCode);
                Assert.Equal(130, (await Run(cancellation.Token, "hash-file", "--file", path)).ExitCode);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public async Task ShouldRejectOutputEqualToTheInputFile()
        {
            var path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "abc");

                var result = await Run("hash-file", "--file", path, "--output", path);

                Assert.Equal(1, result.ExitCode);
                Assert.Contains("--output cannot be the same file as --file", result.Error);
                Assert.Equal("abc", File.ReadAllText(path));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public async Task ShouldReturnTwoWhenTheOutputCannotBeOpened()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "out.txt");

            var result = await Run("hash", "--strings", "a", "--output", path);

            Assert.Equal(2, result.ExitCode);
            Assert.StartsWith("Error: ", result.Error);
        }
    }
}
