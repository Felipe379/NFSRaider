using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using NFSRaider.Raider;
using NFSRaider.Raider.Model;
using NFSRaider.Raider.Search;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Cli
{
    public static class CliApp
    {
        public const int Success = 0;
        public const int InvalidArguments = 1;
        public const int ExecutionError = 2;
        public const int Cancelled = 130;

        public static Task<int> RunAsync(IReadOnlyList<string> args, TextWriter stdout, TextWriter stderr, CancellationToken cancellationToken)
        {
            var parseResult = CliCommandLine.Create((o, ct) => Execute(o, stdout, stderr, ct)).Parse(args, CliCommandLine.Parser);

            return CliCommandLine.InvokeAsync(parseResult, new InvocationConfiguration { Output = stdout, Error = stderr }, cancellationToken);
        }

        public static int Execute(CliOptions options, TextWriter stdout, TextWriter stderr, CancellationToken cancellationToken)
        {
            var message = Validate(options, out var start, out var end);

            if (!string.IsNullOrWhiteSpace(message))
            {
                stderr.WriteLine($"Failed to raid:{Environment.NewLine}{message}");
                return InvalidArguments;
            }

            StreamWriter file = null;
            var exitCode = Success;

            try
            {
                file = options.Output == null ? null : new StreamWriter(options.Output, false, new UTF8Encoding(true), 65536);
                Run(options, start, end, file ?? stdout, stderr, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                exitCode = Cancelled;
            }
            catch (AggregateException ex) when (cancellationToken.IsCancellationRequested && ex.Flatten().InnerExceptions.All(c => c is OperationCanceledException))
            {
                exitCode = Cancelled;
            }
            catch (Exception ex)
            {
                stderr.WriteLine($"Error: {ex.Message}");
                exitCode = ExecutionError;
            }

            try
            {
                file?.Dispose();
            }
            catch (Exception ex)
            {
                stderr.WriteLine($"Error: {ex.Message}");

                if (exitCode != Cancelled)
                    exitCode = ExecutionError;
            }

            return exitCode;
        }

        private static string Validate(CliOptions options, out long start, out long end)
        {
            var useKeys = options.MainKeys || options.UserKeys;
            start = 0L;
            end = 0L;

            switch (options.Command)
            {
                case CliCommand.Unhash:
                    return RaidValidation.UnhashFromText(useKeys, options.Bruteforce, options.Hashes, options.Bruteforce ? options.Min : 0, options.Bruteforce ? options.Max : 0, options.Prefixes, options.Variations, options.Suffixes);
                case CliCommand.UnhashFile:
                    return ValidateFile(options, RaiderMode.Unhasher, useKeys, out start, out end);
                case CliCommand.Hash:
                    return RaidValidation.HashFromText(options.Strings);
                case CliCommand.HashFile:
                    return ValidateFile(options, RaiderMode.Hasher, false, out _, out _);
                case CliCommand.ExportKeys:
                    return RaidValidation.KeysFiles(useKeys);
                default:
                    return string.Empty;
            }
        }

        private static string ValidateFile(CliOptions options, RaiderMode mode, bool useKeys, out long start, out long end)
        {
            var message = RaidValidation.FromFile(options.File, mode, useKeys, options.Start, options.End, options.Layout, out start, out end);

            if (string.IsNullOrWhiteSpace(message) && options.Output != null && IsSameFile(options.Output, options.File))
                return "--output cannot be the same file as --file";

            return message;
        }

        private static bool IsSameFile(string first, string second)
        {
            try
            {
                return Path.GetFullPath(first).Equals(Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void Run(CliOptions options, long start, long end, TextWriter output, TextWriter stderr, CancellationToken cancellationToken)
        {
            var results = new ResultsWriter(output);
            var sender = new ConsoleRaiderSender(results, stderr);

            if (options.Command == CliCommand.ExportKeys)
            {
                results.WriteLines(CreateBuildKeys(options, HashFactory.GetHashType(HashType.Bin), options.Threads).GetKeys(options.GameFilter, cancellationToken));
                return;
            }

            if (options.Command == CliCommand.HashDiff)
            {
                RunHashDiff(options, output, stderr, cancellationToken);
                return;
            }

            results.WriteHeader();

            switch (options.Command)
            {
                case CliCommand.Unhash:
                    RunUnhash(options, sender, cancellationToken);
                    break;
                case CliCommand.UnhashFile:
                    RunUnhashFile(options, start, end, results, sender, cancellationToken);
                    break;
                case CliCommand.Hash:
                    foreach (var hashType in options.HashTypes.GetFlags())
                        new Raider.Hash(sender, HashFactory.GetHashType(hashType), options.Strings).HashStrings(cancellationToken);
                    break;
                case CliCommand.HashFile:
                    foreach (var hashType in options.HashTypes.GetFlags())
                        RunHashFile(options, hashType, results, sender, cancellationToken);
                    break;
                case CliCommand.Unresolved:
                    results.Write(CreateBuildKeys(options, HashFactory.GetHashType(options.HashTypes), 1).GetUnresolvedTargets(options.GameFilter, cancellationToken));
                    break;
            }
        }

        private static BuildKeys CreateBuildKeys(CliOptions options, HashFactory hashFactory, int threads)
        {
            return new BuildKeys(hashFactory, CaseFactory.GetCaseType(options.Case), options.MainKeys, options.UserKeys, false, threads);
        }

        private static void RunHashDiff(CliOptions options, TextWriter output, TextWriter stderr, CancellationToken cancellationToken)
        {
            var buildKeys = CreateBuildKeys(options, HashFactory.GetHashType(HashType.Bin), options.Threads);
            var unresolvedKeys = buildKeys.GetUnresolvedKeys(options.GameFilter, cancellationToken).ToList();
            var unresolved = unresolvedKeys.ToLookup(c => (uint)c.Hash);
            var targets = (options.Hashes != null
                    ? Hashes.ParseList(Hashes.FirstFieldOfResultLines(options.Hashes), false, 16, Endianness.BigEndian)
                    : unresolvedKeys.Where(c => c.Status == HashStatus.Unresolved).Select(c => c.Hash))
                .Select(c => (uint)c)
                .Distinct()
                .ToArray();
            var knownKeys = options.MainKeys || options.UserKeys ? buildKeys.GetKeys(options.GameFilter, cancellationToken) : Enumerable.Empty<string>();

            var result = SiblingSearch.Find(targets, knownKeys, CaseFactory.GetCaseType(options.Case), new SiblingSearchOptions
            {
                MaxPosition = options.MaxPosition,
                Tails = options.Tails.SplitBy(new[] { ',', '\r', '\n' }, '\\').Where(c => c.Length > 0).ToArray(),
                MinGroup = options.MinGroup,
                IncludePairs = options.Pairs,
                Threads = options.Threads,
                KnownStarts = unresolved
                    .Where(c => c.Any(r => !string.IsNullOrEmpty(r.KnownStart)))
                    .ToDictionary(c => c.Key, c => c.First(r => !string.IsNullOrEmpty(r.KnownStart)).KnownStart)
            }, cancellationToken);

            var infos = unresolved.ToDictionary(c => c.Key, c => string.Join(" | ", c.Select(r => r.Info).Where(r => !string.IsNullOrEmpty(r)).Distinct()));
            new HashDiffWriter(output).Write(result, infos);
            stderr.WriteLine($"[Info] {targets.Length} hashes, {result.Groups.Count} groups, {result.Pairs.Count} pairs, {result.Suggestions.Count} suggestions");
        }

        private static void RunUnhash(CliOptions options, ConsoleRaiderSender sender, CancellationToken cancellationToken)
        {
            var unhash = new Unhash(sender, HashFactory.GetHashType(options.HashTypes), CaseFactory.GetCaseType(options.Case), new UnhashOptions
            {
                GenerateOption = options.Repetition ? GenerateOption.WithRepetition : GenerateOption.WithoutRepetition,
                Endianness = options.Endianness,
                Hashes = options.Hashes,
                NumericBase = 16,
                CheckMainKeys = options.MainKeys,
                CheckUserKeys = options.UserKeys,
                CheckMergedKeys = false,
                TryBruteForce = options.Bruteforce,
                Prefixes = options.Prefixes,
                Suffixes = options.Suffixes,
                Variations = options.Variations,
                WordsBetweenVariations = options.WordsBetween,
                MixSeparators = options.MixSeparators,
                MinVariations = options.Min,
                MaxVariations = options.Max,
                ProcessorCount = options.Threads,
                UseSimd = options.Simd,
                GameFilter = options.GameFilter
            });
            Exception tickError = null;
            var timer = new TimeElapsed((s, e) =>
            {
                try
                {
                    unhash.UpdateTimeElapsed(s, e);
                }
                catch (Exception ex)
                {
                    Interlocked.CompareExchange(ref tickError, ex, null);
                }
            }, TimeSpan.FromSeconds(1));
            timer.Start();

            try
            {
                unhash.Raid(cancellationToken);
            }
            finally
            {
                timer.StopAndDispose();
            }

            if (tickError != null)
                ExceptionDispatchInfo.Capture(tickError).Throw();
        }

        private static void RunUnhashFile(CliOptions options, long start, long end, ResultsWriter writer, ConsoleRaiderSender sender, CancellationToken cancellationToken)
        {
            var hashFactory = HashFactory.GetHashType(options.HashTypes);
            var buildKeys = CreateBuildKeys(options, hashFactory, options.Threads);

            WriteResults(writer, results => new FileUnhash(sender, hashFactory, options.File, options.Endianness, buildKeys, start, end, options.Layout, true, options.GameFilter).UnhashFromFile(results, cancellationToken));
        }

        private static void RunHashFile(CliOptions options, HashType hashType, ResultsWriter writer, ConsoleRaiderSender sender, CancellationToken cancellationToken)
        {
            WriteResults(writer, results => new FileHash(sender, HashFactory.GetHashType(hashType), options.File, true, options.Threads).HashFromFile(results, cancellationToken));
        }

        private static void WriteResults(ResultsWriter writer, Action<List<RaiderResult>> collect)
        {
            var results = new List<RaiderResult>();

            try
            {
                collect(results);
            }
            catch (Exception)
            {
                try
                {
                    writer.Write(results);
                }
                catch (Exception)
                {
                }

                throw;
            }

            writer.Write(results);
        }
    }
}
