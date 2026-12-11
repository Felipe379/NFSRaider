using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Raider.Model;
using NFSRaider.Raider.Search;
using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Invocation;
using System.CommandLine.Parsing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Cli
{
    public static class CliCommandLine
    {
        public static ParserConfiguration Parser { get; } = new ParserConfiguration { ResponseFileTokenReplacer = null };

        public static Task<int> InvokeAsync(ParseResult parseResult, InvocationConfiguration configuration, CancellationToken cancellationToken)
        {
            HideHelpOnParseError(parseResult, configuration);

            return parseResult.InvokeAsync(configuration, cancellationToken);
        }

        private static void HideHelpOnParseError(ParseResult parseResult, InvocationConfiguration configuration)
        {
            if (parseResult.Action is ParseErrorAction parseErrorAction)
            {
                parseErrorAction.ShowHelp = false;

                if (parseResult.CommandResult.Command is RootCommand)
                    configuration.Error.WriteLine($"Valid commands: {string.Join(", ", parseResult.CommandResult.Command.Subcommands.Select(c => c.Name))}. Use --help for details.");
            }
        }

        public static RootCommand Create(Func<CliOptions, CancellationToken, int> execute)
        {
            var typeList = TypeOption("Hash types, separated by comma, or 'all'", ParseTypeList);
            var typeSingle = TypeOption("Hash type", ParseSingleType);
            var game = new Option<Game?>("--game")
            {
                Description = $"Only use the keys files of these games, separated by comma. Valid: {EnumNames<Game>()}. Without Shared, the common keys are left out (e.g. --game Carbon,Shared). Default: all files.",
                DefaultValueFactory = _ => null,
                CustomParser = r => ParseGames(r)
            };
            var output = new Option<string>("--output")
            {
                Description = "File to write the output to. Default: stdout.",
                DefaultValueFactory = _ => null
            };
            var threads = new Option<int>("--threads")
            {
                Description = $"Number of threads, from 1 to {Environment.ProcessorCount}. Default: half of the cores.",
                DefaultValueFactory = _ => Math.Max(1, Environment.ProcessorCount / 2)
            };
            threads.Validators.Add(r => ValidateRange(r, "--threads", 1, Environment.ProcessorCount));
            var mainKeys = BoolOption("--main-keys", "Use all the files under the Keys\\MainKeys folder.", true);
            var userKeys = BoolOption("--user-keys", "Use all the files under the Keys\\UserKeys folder.", true);
            var caseOption = new Option<CaseOptions>("--case")
            {
                Description = $"Case applied to the strings of the keys files. All tries them as they are, in lowercase and in uppercase. Valid: {EnumNames<CaseOptions>()}. Default: None.",
                DefaultValueFactory = _ => CaseOptions.None,
                CustomParser = r => ParseEnum<CaseOptions>(r, "--case")
            };
            var endianness = new Option<Endianness>("--endianness")
            {
                Description = $"Byte order of the hashes. BigEndian: files from PowerPC consoles (Xbox 360, PS3, GameCube, Wii) and hashes typed as their real value. LittleEndian: files from PC (and PS2, Xbox) and bytes copied from their hex. Some file formats of the PowerPC consoles may still use little-endian. Valid: {EnumNames<Endianness>()}. Default: BigEndian.",
                DefaultValueFactory = _ => Endianness.BigEndian,
                CustomParser = r => ParseEnum<Endianness>(r, "--endianness")
            };
            var hashes = new Option<string>("--hashes")
            {
                Description = "Hashes to unhash in hexadecimal, separated by spaces, tabs or new lines (quote the list). Values that aren't valid hashes are ignored. Required, or --hashes-file."
            };
            var hashesFile = FileOption("--hashes-file", "--hashes");
            var bruteforce = BoolOption("--bruteforce", "Generate strings from the prefixes, variations and suffixes and compare their hashes with the given hashes.", false);
            var prefixes = TextOption("--prefixes", "Prefixes, separated by comma or one per line. An empty entry also tries without prefix: an empty line or a comma at the end of a line.");
            var prefixesFile = FileOption("--prefixes-file", "--prefixes");
            var suffixes = TextOption("--suffixes", "Suffixes, separated by comma or one per line. An empty entry also tries without suffix: an empty line or a comma at the end of a line.");
            var suffixesFile = FileOption("--suffixes-file", "--suffixes");
            var variations = TextOption("--variations", "Variations, separated by comma or one per line. An empty entry adds an empty variation, which only generates repeated strings and makes the bruteforce slower. [CAR] adds all its substrings. <Car> adds the case variations (original, UPPERCASE, lowercase). <[Car]> or [<Car>] combines both (only one level of nesting). {C;A;R;[1-3-0]} adds the combinations of 1 to 3 items of the group, without repetition (last digit 0) or with repetition (1).");
            var variationsFile = FileOption("--variations-file", "--variations");
            var wordsBetween = TextOption("--words-between", "Words between the variations, separated by comma. A new line is not a separator here, it becomes part of the word. Leave it empty, or add an empty entry (e.g. a comma at the end), to join the variations without a word between them.");
            var wordsBetweenFile = FileOption("--words-between-file", "--words-between");
            var mixSeparators = BoolOption("--mix-separators", "Each junction between two variations picks its own word between them, instead of the same word in all the junctions (e.g. with --words-between \"-,_\" and 3 variations: A-B-C, A-B_C, A_B-C and A_B_C). Multiplies the candidates by the number of words between raised to the number of junctions.", true);
            var tails = TextOption("--tails", "Endings that can be added to or removed from a name (e.g. .MIH,_L), separated by comma or one per line.");
            var tailsFile = FileOption("--tails-file", "--tails");
            var textPairs = new[] { (hashes, hashesFile), (prefixes, prefixesFile), (suffixes, suffixesFile), (variations, variationsFile), (wordsBetween, wordsBetweenFile), (tails, tailsFile) };
            var maxPosition = RangeOption("--max-position", $"Highest character position where a difference is searched, counted from the end of the string (0 is the last character), from 1 to {SiblingSearch.DefaultMaxPosition}. Default: {SiblingSearch.DefaultMaxPosition}.", SiblingSearch.DefaultMaxPosition, 1, SiblingSearch.DefaultMaxPosition);
            var minGroup = RangeOption("--min-group", $"Minimum number of hashes in a group, from 2 to 100. Smaller sets are listed as pairs. Default: {SiblingSearch.DefaultMinGroup}.", SiblingSearch.DefaultMinGroup, 2, 100);
            var pairs = BoolOption("--pairs", "Also list pairs of hashes that are not part of a group.", true);
            var min = RangeOption("--min", "Minimum number of variations in each generated string, from 1 to 100. Default: 1.", 1, 1, 100);
            var max = RangeOption("--max", "Maximum number of variations in each generated string, from 1 to 100. Default: 6.", 6, 1, 100);
            var repetition = BoolOption("--repetition", "Allow the same variation to be used more than once in a generated string.", true);
            var simd = BoolOption("--simd", "Bruteforce Vlt and Vlt64 hashes in parallel lanes using AVX2 instructions (ignored for the other types or if the CPU doesn't support AVX2).", true);
            var strings = new Option<string[]>("--strings")
            {
                Description = "Strings to hash, separated by space (quote the ones with spaces). To hash the lines of a file, use hash-file.",
                Required = true,
                AllowMultipleArgumentsPerToken = true
            };
            var file = new Option<string>("--file")
            {
                Description = "Path of the file to read.",
                Required = true
            };
            var start = new Option<string>("--start")
            {
                Description = "Offset where the reading starts, decimal or hexadecimal (0x). Default: 0.",
                DefaultValueFactory = _ => "0"
            };
            var end = new Option<string>("--end")
            {
                Description = "Offset where the reading ends, decimal or hexadecimal (0x). Default: 0 (end of the file).",
                DefaultValueFactory = _ => "0"
            };
            var layout = new Option<List<FileLayoutField>>("--layout")
            {
                Description = "Layout of each record, items separated by comma: 'read' reads a hash, 'skip:<size>' skips that many bytes (decimal or 0x). Example: read,skip:4,read. Default: read.",
                Arity = ArgumentArity.ExactlyOne,
                DefaultValueFactory = _ => new List<FileLayoutField> { new FileLayoutField { Type = FileLayoutFieldType.Read } },
                CustomParser = r => ParseLayout(r)
            };

            var statuses = "Status: Known (at least one known string), Unresolved (in the unresolved keys files, some with a known start of the string), Unknown (not found in the keys files nor in the unresolved keys files).";
            var commands = new (CliCommand Command, string Description, Option[] Options)[]
            {
                (CliCommand.Unhash, $"Finds the strings of hashes using the keys and/or bruteforce. Example: unhash --hashes \"0x1A2B3C4D 0x5E6F7A8B\" --type Vlt --game Carbon,Shared. With keys and --bruteforce, a hash can appear as Unknown (keys search) and later as Known (bruteforce): the last line of each hash wins. {statuses}",
                    new Option[] { typeSingle, game, output, threads, mainKeys, userKeys, caseOption, endianness, hashes, hashesFile, bruteforce, prefixes, prefixesFile, suffixes, suffixesFile, variations, variationsFile, wordsBetween, wordsBetweenFile, mixSeparators, min, max, repetition, simd }),
                (CliCommand.UnhashFile, $"Finds the strings of the hashes read from a file. Example: unhash-file --file data.bin --layout read,skip:4 --start 0x10. {statuses}",
                    new Option[] { typeSingle, game, output, threads, mainKeys, userKeys, caseOption, endianness, file, start, end, layout }),
                (CliCommand.Hash, "Hashes strings. Example: hash --strings abc \"d e f\" --type Bin,Vlt",
                    new Option[] { typeList, output, strings }),
                (CliCommand.HashFile, "Hashes the lines of a file. Example: hash-file --file strings.txt --type all",
                    new Option[] { typeList, output, threads, file }),
                (CliCommand.Unresolved, "Lists the hashes of the keys files that are still unresolved. Example: unresolved --type Vlt --game Carbon,Shared",
                    new Option[] { typeSingle, game, output }),
                (CliCommand.ExportKeys, "Writes all the known keys, one per line. The output is large, use --output to write it to a file. Example: export-keys --output keys.txt --game Carbon,Shared",
                    new Option[] { game, output, threads, mainKeys, userKeys }),
                (CliCommand.HashDiff, $"Finds Bin hashes that are siblings: the same length with one character changed by up to {SiblingSearch.MaxDelta}, or a known tail added or removed. Lists groups and pairs among the hashes (default: the unresolved hashes of --game) and names suggested from the known keys (only digit changes, including two-digit indices, and tails). Accepts the output of the other commands in --hashes-file. Example: hash-diff --game HotPursuit2,Shared --tails \".MIH,_L\"",
                    new Option[] { game, output, threads, mainKeys, userKeys, caseOption, hashes, hashesFile, maxPosition, tails, tailsFile, minGroup, pairs })
            };

            var root = new RootCommand("NFSRaider command line. Exit codes: 0 success (even if nothing was found), 1 invalid arguments or validation, 2 error during the execution, 130 interrupted with Ctrl+C.");

            foreach (var (commandName, description, commandOptions) in commands)
            {
                var command = new Command(commandName.GetDisplayName(), description);

                foreach (var option in commandOptions)
                    command.Add(option);

                var current = commandName;

                if (commandOptions.Contains(hashes))
                    command.Validators.Add(r => ValidateTextPairs(r, textPairs, current == CliCommand.HashDiff ? null : hashes));

                command.SetAction((parseResult, cancellationToken) =>
                {
                    var stringsValue = Value(parseResult, strings);

                    return Task.Run(() => execute(new CliOptions
                    {
                        Command = current,
                        HashTypes = Value(parseResult, typeList) | Value(parseResult, typeSingle),
                        GameFilter = Value(parseResult, game),
                        Output = Value(parseResult, output),
                        Threads = Value(parseResult, threads),
                        MainKeys = Value(parseResult, mainKeys),
                        UserKeys = Value(parseResult, userKeys),
                        Case = Value(parseResult, caseOption),
                        Endianness = Value(parseResult, endianness),
                        Hashes = Value(parseResult, hashesFile) ?? Value(parseResult, hashes),
                        Bruteforce = Value(parseResult, bruteforce),
                        Prefixes = Value(parseResult, prefixesFile) ?? Value(parseResult, prefixes),
                        Suffixes = Value(parseResult, suffixesFile) ?? Value(parseResult, suffixes),
                        Variations = Value(parseResult, variationsFile) ?? Value(parseResult, variations),
                        WordsBetween = Value(parseResult, wordsBetweenFile) ?? Value(parseResult, wordsBetween),
                        MixSeparators = Value(parseResult, mixSeparators),
                        Min = Value(parseResult, min),
                        Max = Value(parseResult, max),
                        Repetition = Value(parseResult, repetition),
                        Simd = Value(parseResult, simd),
                        Strings = stringsValue == null ? null : string.Join("\n", stringsValue),
                        File = Value(parseResult, file),
                        Start = Value(parseResult, start),
                        End = Value(parseResult, end),
                        Layout = Value(parseResult, layout),
                        MaxPosition = Value(parseResult, maxPosition),
                        Tails = Value(parseResult, tailsFile) ?? Value(parseResult, tails),
                        MinGroup = Value(parseResult, minGroup),
                        Pairs = Value(parseResult, pairs)
                    }, cancellationToken));
                });

                root.Add(command);
            }

            return root;
        }

        private static T Value<T>(ParseResult parseResult, Option<T> option)
        {
            return parseResult.CommandResult.Command.Options.Contains(option) ? parseResult.GetValue(option) : default;
        }

        private static Option<HashType> TypeOption(string description, Func<ArgumentResult, HashType> parser)
        {
            return new Option<HashType>("--type")
            {
                Description = $"{description}. VltBin: Vlt hash of the Bin hash written as 0x hex text. VltVlt: Vlt hash of the Vlt hash written as 0x hex text. Valid: {EnumNames<HashType>()}. Default: Bin.",
                DefaultValueFactory = _ => HashType.Bin,
                CustomParser = parser
            };
        }

        private static Option<bool> BoolOption(string name, string description, bool defaultValue)
        {
            return new Option<bool>(name)
            {
                Description = $"{description} Default: {defaultValue.ToString().ToLowerInvariant()}.",
                DefaultValueFactory = _ => defaultValue
            };
        }

        private static Option<string> TextOption(string name, string description)
        {
            return new Option<string>(name)
            {
                Description = $"{description} Backslash escapes the next character: use \\\\ for a backslash (e.g. REPLAY\\\\MAY31\\\\) and \\, for a comma. Or {name}-file.",
                DefaultValueFactory = _ => string.Empty
            };
        }

        private static Option<string> FileOption(string name, string textName)
        {
            return new Option<string>(name)
            {
                Description = $"Text file with the content of {textName}, in the same format. Cannot be used together with {textName}.",
                CustomParser = r => ReadFile(r, name, r.Tokens[0].Value)
            };
        }

        private static void ValidateTextPairs(CommandResult result, (Option<string> Text, Option<string> File)[] pairs, Option<string> required)
        {
            foreach (var (text, file) in pairs)
            {
                var hasText = IsGiven(result, text);
                var hasFile = IsGiven(result, file);

                if (hasText && hasFile)
                    result.AddError($"Use {text.Name} or {file.Name}, not both");
                else if (text == required && !hasText && !hasFile)
                    result.AddError($"Option {text.Name} or {file.Name} is required");
            }
        }

        private static bool IsGiven(CommandResult result, Option option)
        {
            return result.GetResult(option) is OptionResult { Implicit: false };
        }

        private static Option<int> RangeOption(string name, string description, int defaultValue, int minimum, int maximum)
        {
            var option = new Option<int>(name)
            {
                Description = description,
                DefaultValueFactory = _ => defaultValue
            };
            option.Validators.Add(r => ValidateRange(r, name, minimum, maximum));
            return option;
        }

        private static void ValidateRange(OptionResult result, string name, int minimum, int maximum)
        {
            if (result.Tokens.Count == 0)
                return;

            if (!int.TryParse(result.Tokens[0].Value, out var value) || value < minimum || value > maximum)
                result.AddError($"{name} must be a number between {minimum} and {maximum}");
        }

        private static string EnumNames<T>() where T : struct, Enum
        {
            return string.Join(", ", Enum.GetNames<T>());
        }

        private static bool TryParseEnum<T>(ArgumentResult result, string name, string text, out T value) where T : struct, Enum
        {
            var match = Enum.GetNames<T>().FirstOrDefault(c => c.Equals(text, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                result.AddError($"Invalid {name} '{text}'. Valid: {EnumNames<T>()}");
                value = default;
                return false;
            }

            value = Enum.Parse<T>(match);
            return true;
        }

        private static T ParseEnum<T>(ArgumentResult result, string name) where T : struct, Enum
        {
            TryParseEnum<T>(result, name, result.Tokens[0].Value, out var value);
            return value;
        }

        private static T ParseFlags<T>(ArgumentResult result, string name) where T : struct, Enum
        {
            var combined = 0L;
            var items = result.Tokens[0].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (items.Length == 0)
            {
                result.AddError($"Invalid {name} '{result.Tokens[0].Value}'. Valid: {EnumNames<T>()}");
                return default;
            }

            foreach (var item in items)
            {
                if (!TryParseEnum<T>(result, name, item, out var value))
                    return default;

                combined |= Convert.ToInt64(value);
            }

            return (T)Enum.ToObject(typeof(T), combined);
        }

        private static Game? ParseGames(ArgumentResult result)
        {
            var value = ParseFlags<Game>(result, "--game");
            return value == 0 ? null : value;
        }

        private static HashType ParseTypeList(ArgumentResult result)
        {
            if (result.Tokens[0].Value.Trim().Equals("all", StringComparison.OrdinalIgnoreCase))
                return Enum.GetValues<HashType>().Aggregate((a, b) => a | b);

            return ParseFlags<HashType>(result, "--type");
        }

        private static HashType ParseSingleType(ArgumentResult result)
        {
            var text = result.Tokens[0].Value;

            if (text.Contains(',') || text.Trim().Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                result.AddError($"--type accepts a single value for '{GetCommandName(result)}'");
                return default;
            }

            return ParseEnum<HashType>(result, "--type");
        }

        private static string GetCommandName(SymbolResult result)
        {
            while (result != null && result is not CommandResult)
                result = result.Parent;

            return (result as CommandResult)?.Command.Name;
        }

        private static string ReadFile(ArgumentResult result, string name, string path)
        {
            if (!File.Exists(path))
            {
                result.AddError($"File not found for {name}: {path}");
                return default;
            }

            try
            {
                return File.ReadAllText(path).TrimEnd('\r', '\n');
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                result.AddError($"Cannot read {name} file {path}: {ex.Message}");
                return default;
            }
        }

        private static List<FileLayoutField> ParseLayout(ArgumentResult result)
        {
            var fields = new List<FileLayoutField>();
            var items = result.Tokens[0].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (items.Length == 0)
            {
                result.AddError($"Invalid --layout item '{result.Tokens[0].Value}'. Use read or skip:<size> (size greater than zero, decimal or 0x)");
                return default;
            }

            foreach (var item in items)
            {
                var field = ParseLayoutItem(item);

                if (field == null)
                {
                    result.AddError($"Invalid --layout item '{item}'. Use read or skip:<size> (size greater than zero, decimal or 0x)");
                    return default;
                }

                fields.Add(field);
            }

            return fields;
        }

        private static FileLayoutField ParseLayoutItem(string item)
        {
            var parts = item.Split(':', 2);
            var name = parts[0].Trim();
            var type = Enum.GetValues<FileLayoutFieldType>().Cast<FileLayoutFieldType?>().FirstOrDefault(c =>
                name.Equals(c.ToString(), StringComparison.OrdinalIgnoreCase) || name.Equals(c.Value.GetDisplayName(), StringComparison.OrdinalIgnoreCase));

            if (type == FileLayoutFieldType.Read && parts.Length == 1)
                return new FileLayoutField { Type = FileLayoutFieldType.Read };

            if (type == FileLayoutFieldType.Skip && parts.Length == 2 && Numeric.TryParseOffset(parts[1], out var size) && size > 0)
                return new FileLayoutField { Type = FileLayoutFieldType.Skip, Size = size };

            return null;
        }
    }
}
