using NFSRaider.Case;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys;
using NFSRaider.Raider.Model;
using NFSRaider.Raider.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;

namespace NFSRaider.Raider
{
    public class Unhash
    {
        private IRaiderSender Sender { get; }
        private int ProcessorCount { get; }
        private HashFactory HashFactory { get; }
        private CaseFactory CaseFactory { get; }

        private HashSet<string> Prefixes { get; }
        private HashSet<string> Suffixes { get; }
        private HashSet<string> WordsBetweenVariations { get; }
        private Endianness Endianness { get; }
        private string TxtHashes { get; }
        private int NumericBase { get; }

        private Variation Variation { get; set; }
        private List<Variation> VariationsGroups { get; set; } = new List<Variation>();

        private bool CheckMainKeys { get; }
        private bool CheckUserKeys { get; }
        private bool CheckMergedKeys { get; }
        private bool TryBruteForce { get; }
        private bool UseSimd { get; }
        private Game? GameFilter { get; }
        private KeysCache KeysCache { get; }

        private HashSet<ulong> Hashes { get; set; } = new HashSet<ulong>();
        private List<RaiderResult> Results { get; set; } = new List<RaiderResult>();
        private volatile BruteforceSearch _search;
        private object LockResults { get; } = new object();
        private object LockMainForm { get; } = new object();

        private const int MemoryCheckMask = 0xFFF;
        private static readonly char[] ListSeparators = new[] { ',', '\r', '\n' };
        private static readonly char[] SubstringTrimChars = new[] { '[', ']' };
        private static readonly char[] CaseTrimChars = new[] { '<', '>' };

        public Unhash(IRaiderSender sender, HashFactory hashFactory, CaseFactory caseFactory, UnhashOptions options, KeysCache keysCache = null)
        {
            Sender = sender;
            HashFactory = hashFactory;
            CaseFactory = caseFactory;
            Endianness = options.Endianness;
            TxtHashes = options.Hashes;
            NumericBase = options.NumericBase;

            Prefixes = new HashSet<string>(options.Prefixes.SplitBy(ListSeparators, '\\'));
            Suffixes = new HashSet<string>(options.Suffixes.SplitBy(ListSeparators, '\\'));
            WordsBetweenVariations = new HashSet<string>(options.WordsBetweenVariations.SplitBy(new[] { ',' }, '\\'));
            ProcessorCount = options.ProcessorCount;
            Variation = new Variation
            {
                MinVariations = options.MinVariations,
                MaxVariations = options.MaxVariations,
                GenerateOption = options.GenerateOption,
            };

            CheckMainKeys = options.CheckMainKeys;
            CheckUserKeys = options.CheckUserKeys;
            CheckMergedKeys = options.CheckMergedKeys;
            TryBruteForce = options.TryBruteForce;
            UseSimd = options.UseSimd;
            GameFilter = options.GameFilter;
            KeysCache = keysCache;

            InitializeVariations(options.Variations.SplitBy(ListSeparators, '\\'));
        }

        private void InitializeVariations(IEnumerable<string> variations)
        {
            InitializeVariationsGroups(variations);

            var simpleVariations = variations
                .Where(c => !(c.StartsWith('{') && c.EndsWith('}')))
                .Where(c => !(c.StartsWith('[') && c.EndsWith(']')))
                .Where(c => !(c.StartsWith('<') && c.EndsWith('>')));

            var allSimpleVariations = GenerateCaseVariations(variations)
                .Concat(GenerateSubstringVariations(variations));

            if (VariationsGroups.Any() || allSimpleVariations.Any() || Variation.GenerateOption == GenerateOption.WithRepetition)
            {
                Variation.Variations = simpleVariations.Concat(allSimpleVariations).ToHashSet();
            }
            else
            {
                Variation.Variations = simpleVariations.ToList();
            }

        }

        private void InitializeVariationsGroups(IEnumerable<string> variations)
        {
            var regexPattern = @"^\[" +                                // Start
                   @"(?<min>([\d]+))" +                                // MinVariations
                   @"(?<separator1>\-)" +                              // Separator
                   @"(?<max>([\d]+))" +                                // MaxVariations
                   @"(?<separator2>\-)" +                              // Separator
                   @"(?<generateOption>([0-1]))" +                     // GenerateOption
                   @"\]$";                                             // End

            var variationsGroups = variations.Where(c => c.StartsWith('{') && c.EndsWith('}'));

            if (!variationsGroups.Any())
            {
                return;
            }

            var variation = new List<string>();
            Match regex;
            var min = 0;
            var max = 0;
            var generateOption = GenerateOption.WithoutRepetition;
            Variation variationModel;
            var valuesToTrim = new[] { '{', '}' };

            foreach (var variationGroup in variationsGroups)
            {
                variation = variationGroup.Trim(valuesToTrim).SplitBy(new[] { ';' }, '\\').ToList();

                regex = Regex.Match(variation.Last(), regexPattern);

                if (!(variation.Any() && regex.Success))
                {
                    continue;
                }

                if (!int.TryParse(regex.Groups["min"].ToString(), out min) || !int.TryParse(regex.Groups["max"].ToString(), out max))
                {
                    continue;
                }

                generateOption = (GenerateOption)Convert.ToInt32(regex.Groups["generateOption"].ToString());
                if (min > 0 && max > 0 && min <= max)
                {
                    variation.RemoveAt(variation.Count - 1);
                    variationModel = new Variation
                    {
                        MinVariations = min,
                        MaxVariations = max,
                        GenerateOption = generateOption,
                    };
                    if (generateOption == GenerateOption.WithoutRepetition)
                        variationModel.Variations = variation;
                    else
                        variationModel.Variations = variation.ToHashSet();
                    VariationsGroups.Add(variationModel);
                }
            }
        }

        private static HashSet<string> GenerateSubstringVariations(IEnumerable<string> variations)
        {
            var allSimpleVariationsWithSubstring = new HashSet<string>();
            var simpleVariationsWithSubstring = variations
                .Where(c => c.StartsWith('[') && c.EndsWith(']'))
                .Where(c => !HasInvalidNesting(c))
                .Select(c => c.Trim(SubstringTrimChars))
                .Where(c => !string.IsNullOrWhiteSpace(c));

            foreach (var simpleVariation in simpleVariationsWithSubstring)
            {
                if (simpleVariation.StartsWith('<') && simpleVariation.EndsWith('>'))
                {
                    foreach (var caseVariation in GenerateCaseVariations(new[] { simpleVariation }))
                    {
                        AddSubstrings(caseVariation, allSimpleVariationsWithSubstring);
                    }
                }
                else
                {
                    AddSubstrings(simpleVariation, allSimpleVariationsWithSubstring);
                }
            }

            return allSimpleVariationsWithSubstring;

            static void AddSubstrings(string value, HashSet<string> output)
            {
                for (int i = 0; i < value.Length; i++)
                {
                    for (int j = i; j < value.Length; j++)
                    {
                        output.Add(value.Substring(i, j - i + 1));
                    }
                }
            }
        }

        private static HashSet<string> GenerateCaseVariations(IEnumerable<string> variations)
        {
            var allSimpleVariationsWithCase = new HashSet<string>();
            var simpleVariationsWithCase = variations
                .Where(c => c.StartsWith('<') && c.EndsWith('>'))
                .Where(c => !HasInvalidNesting(c))
                .Select(c => c.Trim(CaseTrimChars))
                .Where(c => !string.IsNullOrWhiteSpace(c));

            foreach (var simpleVariation in simpleVariationsWithCase)
            {
                if (simpleVariation.StartsWith('[') && simpleVariation.EndsWith(']'))
                {
                    var substringVariations = GenerateSubstringVariations(new[]
                    {
                        simpleVariation,
                        simpleVariation.ToUpperInvariant(),
                        simpleVariation.ToLowerInvariant()
                    });

                    allSimpleVariationsWithCase.UnionWith(substringVariations);
                }
                else
                {
                    allSimpleVariationsWithCase.Add(simpleVariation);
                    allSimpleVariationsWithCase.Add(simpleVariation.ToUpperInvariant());
                    allSimpleVariationsWithCase.Add(simpleVariation.ToLowerInvariant());
                }
            }

            return allSimpleVariationsWithCase;
        }

        private static bool HasInvalidNesting(string value)
        {
            return value.Count(c => c == '[') > 1 ||
                   value.Count(c => c == ']') > 1 ||
                   value.Count(c => c == '<') > 1 ||
                   value.Count(c => c == '>') > 1;
        }

        private void SplitHashes()
        {
            var hashesText = TxtHashes.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(c => Regex.Replace(c, @"[^0-9A-Za-z]", "")).ToArray();

            var reversedHashes = hashesText
                .Where(h => Helpers.Hashes.IsValidHash(h, HashFactory.IsHash64, NumericBase))
                .Select(h => Helpers.Hashes.Reverse(h, HashFactory.IsHash64, NumericBase));

            var hashes = hashesText
                .Where(h => Helpers.Hashes.IsValidHash(h, HashFactory.IsHash64, NumericBase))
                .Select(h => Helpers.Hashes.Parse(h, NumericBase));

            switch (Endianness)
            {
                case Endianness.BigEndian:
                    break;
                case Endianness.LittleEndian:
                    hashes = reversedHashes;
                    break;
                case Endianness.Both:
                    hashes = hashes.Concat(reversedHashes);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Endianness), Endianness, null);
            }

            foreach (var hash in hashes)
            {
                Hashes.Add(hash);
            }

            Sender.GenericMessageBoxDuringBruteForce("Info", $"{Hashes.Count} unique hashes identified");
        }

        public void Raid(CancellationToken cancellationToken)
        {
            SplitHashes();

            if (Hashes.Any())
            {
                if (CheckMainKeys || CheckUserKeys || CheckMergedKeys)
                {
                    CheckKeysFiles(cancellationToken);
                }
                if (TryBruteForce)
                {
                    var variationModel = GenerateAllWordsVariations(cancellationToken);
                    TryBruteforce(variationModel, cancellationToken);
                }
            }
        }

        private void CheckKeysFiles(CancellationToken cancellationToken)
        {
            var allParts = new Dictionary<ulong, List<string>>();
            var unresolvedParts = new Dictionary<ulong, List<RaiderResult>>();
            var completed = false;

            try
            {
                new BuildKeys(HashFactory, CaseFactory, CheckMainKeys, CheckUserKeys, CheckMergedKeys, ProcessorCount, KeysCache).GetKeyValue(Hashes, allParts, unresolvedParts, GameFilter, cancellationToken);
                completed = true;
            }
            finally
            {
                var results = new List<RaiderResult>();
                BuildKeys.AddResults(results, Hashes, allParts, unresolvedParts, HashFactory.HashType, completed);

                Sender.UpdateFormDuringBruteforce(results);
            }
        }

        private Variation GenerateAllWordsVariations(CancellationToken cancellationToken)
        {
            var variations = new Variation()
            {
                MaxVariations = Variation.MaxVariations,
                MinVariations = Variation.MinVariations,
                GenerateOption = Variation.GenerateOption,
            };

            if (VariationsGroups.Any())
            {
                variations.Variations = new HashSet<string>(Variation.Variations);
                Sender.GenericMessageBoxDuringBruteForce("Bruteforce info", $"{VariationsGroups.Count} variation groups found");
                var forceBreakPreventOutMemory = false;
                var lastWordGenerated = string.Empty;
                var generatedWords = 0;
                foreach (var wordVariation in VariationsGroups)
                {
                    var words = wordVariation.Variations.ToArray();
                    for (int variationsCount = wordVariation.MinVariations; variationsCount <= wordVariation.MaxVariations; variationsCount++)
                    {
                        if (!CanGenerateVariations(words.Length, variationsCount, wordVariation.GenerateOption))
                            break;

                        var variationIndexes = new VariationIndexes(words.Length, variationsCount, wordVariation.GenerateOption == GenerateOption.WithRepetition);
                        variationIndexes.Start(0, 0);
                        do
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            var word = string.Concat(variationIndexes.Indexes.Select(i => words[i]));
                            if ((++generatedWords & MemoryCheckMask) == 0 && GC.GetTotalMemory(false) >= 1_500_000_000)
                            {
                                lastWordGenerated = word;
                                variations.Variations.Add(word);
                                forceBreakPreventOutMemory = true;
                                break;
                            }
                            variations.Variations.Add(word);
                        }
                        while (variationIndexes.Advance(0));

                        if (forceBreakPreventOutMemory)
                            break;
                    }

                    if (forceBreakPreventOutMemory)
                        break;
                }

                if (forceBreakPreventOutMemory)
                    Sender.GenericMessageBoxDuringBruteForce("Info", $"Not all variations were generated. Generations stopped to prevent out of memory exception." +
                        $"{Environment.NewLine}Last word generated: {lastWordGenerated}" +
                        $"{Environment.NewLine}Total of strings to choose from: {variations.Variations.Count}");
                else
                    Sender.GenericMessageBoxDuringBruteForce("Info", $"Generated all variations from groups!" +
                        $"{Environment.NewLine}Total of strings to choose from: {variations.Variations.Count}");
            }
            else
            {
                variations.Variations = new List<string>(Variation.Variations);
                Sender.GenericMessageBoxDuringBruteForce("Info", $"No groups found to generate variations!" +
                    $"{Environment.NewLine}Total of strings to choose from: {variations.Variations.Count}");
            }

            return variations;
        }

        private void TryBruteforce(Variation variationsModel, CancellationToken cancellationToken)
        {
            try
            {
                var search = new BruteforceSearch(HashFactory, Hashes, AddResult, new BruteforceSearchOptions
                {
                    Words = variationsModel.Variations.ToArray(),
                    Prefixes = Prefixes.ToArray(),
                    Suffixes = Suffixes.ToArray(),
                    WithRepetition = Variation.GenerateOption == GenerateOption.WithRepetition,
                    MinCount = variationsModel.MinVariations,
                    MaxCount = variationsModel.MaxVariations,
                    SeparatorsCount = WordsBetweenVariations.Count,
                    UseSimd = UseSimd,
                });
                _search = search;

                for (int count = variationsModel.MinVariations; count <= variationsModel.MaxVariations; count++)
                {
                    if (!CanGenerateVariations(variationsModel.Variations.Count, count, Variation.GenerateOption))
                        break;

                    var separators = count == 1 ? new[] { WordsBetweenVariations.First() } : WordsBetweenVariations.ToArray();
                    search.Run(count, separators, ProcessorCount, cancellationToken);
                }
            }
            finally
            {
                lock (LockMainForm)
                {
                    UpdateMainForm();
                    _search = null;
                }
            }
        }

        private void AddResult(ulong hash, string value)
        {
            lock (LockResults)
            {
                Results.Add(new RaiderResult { Hash = hash, Value = value, Status = HashStatus.Known, HashType = HashFactory.HashType });
            }
        }

        private static bool CanGenerateVariations(int wordsCount, int variationsCount, GenerateOption generateOption)
        {
            return wordsCount > 0 && (generateOption == GenerateOption.WithRepetition || variationsCount <= wordsCount);
        }

        public void UpdateTimeElapsed(object sender, ElapsedEventArgs e)
        {
            if (Monitor.TryEnter(LockMainForm))
            {
                try
                {
                    UpdateMainForm();
                }
                finally
                {
                    Monitor.Exit(LockMainForm);
                }
            }
        }

        private void UpdateMainForm()
        {
            List<RaiderResult> results = null;
            lock (LockResults)
            {
                if (Results.Any())
                {
                    results = Results;
                    Results = new List<RaiderResult>();
                }
            }

            if (results != null)
            {
                Sender.UpdateFormDuringBruteforce(results);
            }

            var search = _search;
            if (search != null)
            {
                Sender.UpdateProgressDuringBruteforce(search.TestedCandidates, search.TotalCandidates);
            }
        }
    }
}
