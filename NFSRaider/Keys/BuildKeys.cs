using NFSRaider.Case;
using NFSRaider.Consts;
using NFSRaider.Enums;
using NFSRaider.Hash;
using NFSRaider.Helpers;
using NFSRaider.Keys.MainKeys;
using NFSRaider.Keys.UnresolvedKeys;
using NFSRaider.Keys.UserKeys;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace NFSRaider.Keys
{
    public class BuildKeys : Builder
    {
        private readonly HashFactory _hashFactory;
        private readonly CaseFactory _caseFactory;
        private readonly bool _useMainKeys;
        private readonly bool _useUserKeys;
        private readonly bool _useMergedKeysFile;
        private readonly int _processorCount;
        private readonly KeysCache _keysCache;

        private static readonly string MergedKeysFile = Path.Combine(GetDirectory(typeof(BuildKeys)), "Keys.txt");

        public BuildKeys(HashFactory hashFactory, CaseFactory caseFactory, bool useMainKeys, bool useUserKeys, bool useMergedKeysFile, decimal processorCount, KeysCache keysCache = null)
        {
            _hashFactory = hashFactory;
            _caseFactory = caseFactory;
            _useMainKeys = useMainKeys;
            _useUserKeys = useUserKeys;
            _useMergedKeysFile = useMergedKeysFile;
            _processorCount = Convert.ToInt32(processorCount);
            _keysCache = keysCache;
        }

        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var keys = _useMainKeys
                ? new BuildMainKeys(_processorCount).GetKeys(gameFilter, cancellationToken)
                : new HashSet<string>();

            if (_useUserKeys)
            {
                keys.UnionWith(new BuildUserKeys().GetKeys(gameFilter, cancellationToken));
            }

            return keys;
        }

        public Dictionary<ulong, List<(string Value, string KnownStart)>> GetUnresolvedKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var unresolvedKeys = _keysCache != null && _keysCache.IsLoaded && _keysCache.GameFilter == gameFilter
                ? _keysCache.UnresolvedKeys
                : new BuildUnresolvedKeys().GetKeys(gameFilter, cancellationToken);

            return ParseUnresolvedKeys(unresolvedKeys);
        }

        private Dictionary<ulong, List<(string Value, string KnownStart)>> ParseUnresolvedKeys(HashSet<string> unresolvedKeys)
        {
            const int defaultNumericBase = 16;

            var hashes = new Dictionary<ulong, List<(string Value, string KnownStart)>>(unresolvedKeys.Count);

            string hash, metadata, key;
            int len, i, start, fieldIndex;
            ulong hashKey;

            void AddHashes(string keyString, string valueString, string metadataString)
            {
                hashKey = Convert.ToUInt64(keyString, defaultNumericBase);

                if (string.IsNullOrEmpty(valueString))
                    valueString = RaiderConsts.HashUnresolved;

                var knownStart = valueString == RaiderConsts.HashUnresolved ? null : valueString;

                if (string.IsNullOrWhiteSpace(metadataString))
                    metadataString = RaiderConsts.HashUnresolvedEmptyMetadata;

                valueString = $"{valueString} ({metadataString})";

                if (!hashes.TryGetValue(hashKey, out var list))
                {
                    list = new List<(string Value, string KnownStart)>();
                    hashes.Add(hashKey, list);
                }

                if (!list.Exists(c => c.Value == valueString))
                    list.Add((valueString, knownStart));
            }

            foreach (var unresolvedKey in unresolvedKeys)
            {
                hash = metadata = key = string.Empty;
                if (_hashFactory.IsHash64 ? Hashes.IsHash64(unresolvedKey, defaultNumericBase) : Hashes.IsHash32(unresolvedKey, defaultNumericBase))
                {
                    hash = unresolvedKey;
                }
                else
                {
                    len = unresolvedKey.Length;
                    fieldIndex = 0;
                    start = 0;

                    for (i = 0; i < len; i++)
                    {
                        if (unresolvedKey[i] == '\t')
                        {
                            switch (fieldIndex)
                            {
                                case 0:
                                    hash = unresolvedKey[start..i];
                                    break;
                                case 1:
                                    metadata = unresolvedKey[start..i];
                                    break;
                                case 2:
                                    key = unresolvedKey[start..i];
                                    break;
                            }

                            fieldIndex++;

                            if (fieldIndex > 2)
                                break;

                            start = i + 1;
                        }
                    }

                    var isHash64 = Hashes.IsHash64(hash, defaultNumericBase);
                    var isHash32 = Hashes.IsHash32(hash, defaultNumericBase);

                    if (fieldIndex == 0 || (!isHash64 && !isHash32))
                        continue;

                    if ((_hashFactory.IsHash64 && !isHash64) || (!_hashFactory.IsHash64 && !isHash32))
                        continue;

                    if (fieldIndex == 1)
                    {
                        metadata = unresolvedKey[start..];
                        key = RaiderConsts.HashUnresolved;
                    }
                    else if (fieldIndex == 2)
                    {
                        key = unresolvedKey[start..];
                    }
                }

                AddHashes(hash, key, metadata);
            }

            return hashes;
        }


        public void GetKeyValue(HashSet<ulong> targets, Dictionary<ulong, List<string>> keyValuePairs, Dictionary<ulong, List<(string Value, string KnownStart)>> unresolvedKeyValuePairs,
            Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            HashSet<string> unresolvedKeys;
            IEnumerable<string> keys;

            if (_keysCache != null && _keysCache.Matches(_useMainKeys, _useUserKeys, _useMergedKeysFile, gameFilter))
            {
                unresolvedKeys = _keysCache.UnresolvedKeys;
                keys = _keysCache.Keys;
            }
            else
            {
                if (_keysCache?.IsLoaded == true)
                {
                    _keysCache.Clear();
                    GC.Collect();
                }

                unresolvedKeys = new BuildUnresolvedKeys().GetKeys(gameFilter, cancellationToken);
                var loadedKeys = _useMergedKeysFile
                    ? UseMergedKeysFile()
                    : GetKeys(gameFilter, cancellationToken);

                if (_keysCache != null)
                {
                    var cachedKeys = loadedKeys.ToArray();
                    _keysCache.Store(cachedKeys, unresolvedKeys, _useMainKeys, _useUserKeys, _useMergedKeysFile, gameFilter);
                    keys = cachedKeys;
                }
                else
                {
                    keys = loadedKeys;
                }

                GC.Collect();
            }

            foreach (var unresolvedKey in ParseUnresolvedKeys(unresolvedKeys))
            {
                if (targets.Contains(unresolvedKey.Key))
                    unresolvedKeyValuePairs[unresolvedKey.Key] = unresolvedKey.Value;
            }

            ResolveKeys(keys, _hashFactory, _caseFactory, targets, keyValuePairs, cancellationToken);
        }

        public static void AddResults(List<RaiderResult> results, IEnumerable<ulong> hashes, Dictionary<ulong, List<string>> keyValuePairs,
            Dictionary<ulong, List<(string Value, string KnownStart)>> unresolvedKeyValuePairs, HashType hashType, bool completed)
        {
            foreach (var hash in hashes)
            {
                var isUnresolved = unresolvedKeyValuePairs.TryGetValue(hash, out var unresolvedValues);
                var isKnown = keyValuePairs.TryGetValue(hash, out var values);

                if (isUnresolved)
                {
                    foreach (var unresolved in unresolvedValues)
                        results.Add(new RaiderResult { Hash = hash, Value = unresolved.Value, KnownStart = unresolved.KnownStart, Status = HashStatus.Unresolved, HashType = hashType });
                }

                if (isKnown)
                {
                    foreach (var value in values)
                        results.Add(new RaiderResult { Hash = hash, Value = value, Status = HashStatus.Known, HashType = hashType });
                }

                if (!isUnresolved && !isKnown && completed)
                    results.Add(new RaiderResult { Hash = hash, Value = RaiderConsts.HashUnknown, Status = HashStatus.Unknown, HashType = hashType });
            }
        }

        public static void ResolveKeys(IEnumerable<string> keys, HashFactory hashFactory, CaseFactory caseFactory,
            HashSet<ulong> targets, Dictionary<ulong, List<string>> keyValuePairs, CancellationToken cancellationToken = default)
        {
            var keepCase = caseFactory is KeepCase;
            var foundValues = new Dictionary<ulong, HashSet<string>>();
            ulong currentHexValue;

            void ResolveLine(string line)
            {
                cancellationToken.ThrowIfCancellationRequested();

                currentHexValue = hashFactory.Hash(line);

                if (!targets.Contains(currentHexValue))
                    return;

                if (keyValuePairs.TryGetValue(currentHexValue, out var values))
                {
                    if (!string.IsNullOrWhiteSpace(line) && foundValues[currentHexValue].Add(line))
                    {
                        values.Add(line);
                    }
                }
                else
                {
                    keyValuePairs.Add(currentHexValue, new List<string> { line });
                    foundValues.Add(currentHexValue, new HashSet<string> { line });
                }
            }

            foreach (var key in keys)
            {
                if (keepCase)
                {
                    ResolveLine(key);
                    continue;
                }

                foreach (var line in caseFactory.ChangeCase(key))
                {
                    ResolveLine(line);
                }
            }
        }

        private static HashSet<string> UseMergedKeysFile()
        {
            var mergedKeys = new HashSet<string>();
            if (!File.Exists(MergedKeysFile))
                File.Create(MergedKeysFile).Close();

            mergedKeys = FileRead.ReadFiles(new List<string> { MergedKeysFile });

            return mergedKeys;
        }

        public bool WriteKeysToFile(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var keys = GetKeys(gameFilter, cancellationToken);
            try
            {
                using (var writer = new StreamWriter(MergedKeysFile))
                {
                    foreach (var key in keys)
                    {
                        writer.Write($"{key}{Environment.NewLine}");
                    }
                }

                return true;
            }
            catch (Exception exp)
            {
                MessageBox.Show($"Failed to write keys file. Error:{Environment.NewLine}{exp.Message}");
                return false;
            }
        }
    }
}
