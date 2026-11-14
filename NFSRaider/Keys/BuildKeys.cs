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

        private static readonly string MergedKeysFile = Path.Combine(GetDirectory(typeof(BuildKeys)), "Keys.txt");

        public BuildKeys(HashFactory hashFactory, CaseFactory caseFactory, bool useMainKeys, bool useUserKeys, bool useMergedKeysFile, decimal processorCount)
        {
            _hashFactory = hashFactory;
            _caseFactory = caseFactory;
            _useMainKeys = useMainKeys;
            _useUserKeys = useUserKeys;
            _useMergedKeysFile = useMergedKeysFile;
            _processorCount = Convert.ToInt32(processorCount);
        }

        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var keys = new HashSet<string>();

            if (_useMainKeys)
            {
                keys.UnionWith(new BuildMainKeys(_processorCount).GetKeys(gameFilter, cancellationToken));
            }

            if (_useUserKeys)
            {
                keys.UnionWith(new BuildUserKeys().GetKeys(gameFilter, cancellationToken));
            }

            return keys;
        }

        public Dictionary<ulong, string> GetUnresolvedKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var unresolvedKeys = new BuildUnresolvedKeys().GetKeys(gameFilter, cancellationToken);
            const int defaultNumericBase = 16;

            var hashes = new Dictionary<ulong, HashSet<string>>(unresolvedKeys.Count);

            string hash, metadata, key;
            int len, i, start, fieldIndex;
            ulong hashKey;

            void AddHashes(string keyString, string valueString, string metadataString)
            {
                hashKey = Convert.ToUInt64(keyString, defaultNumericBase);

                if (string.IsNullOrEmpty(valueString))
                    valueString = RaiderConsts.HashUnresolved;

                if (string.IsNullOrWhiteSpace(metadataString))
                    metadataString = RaiderConsts.HashUnresolvedEmptyMetadata;

                valueString = $"{valueString} ({metadataString})";

                if (!hashes.TryGetValue(hashKey, out var set))
                {
                    set = new HashSet<string>();
                    hashes.Add(hashKey, set);
                }

                set.Add(valueString);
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

            return hashes.ToDictionary(c => c.Key, c => string.Join(" / ", c.Value));
        }


        public Dictionary<ulong, string> GetKeyValue(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var keyValuePairs = GetUnresolvedKeys(gameFilter, cancellationToken);
            var keys = _useMergedKeysFile
                ? UseMergedKeysFile()
                : GetKeys(gameFilter, cancellationToken);
            var collisions = new HashSet<string>();
            ulong currentHexValue;
            GC.Collect();

            IEnumerable<string> lines = null;
            foreach (var key in keys)
            {
                lines = _caseFactory.ChangeCase(key);
                foreach (var line in lines)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    currentHexValue = _hashFactory.Hash(line);

                    if (keyValuePairs.ContainsKey(currentHexValue))
                    {
                        if (keyValuePairs[currentHexValue] != line && !string.IsNullOrWhiteSpace(line))
                        {
                            collisions.Add(line);
                        }
                    }
                    else
                    {
                        keyValuePairs.Add(currentHexValue, line);
                    }
                }
            }

            foreach (var collision in collisions)
            {
                cancellationToken.ThrowIfCancellationRequested();
                currentHexValue = _hashFactory.Hash(collision);
                keyValuePairs[currentHexValue] += " / " + collision;
            }

            return keyValuePairs;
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
            var keys = new HashSet<string>(GetKeys(gameFilter, cancellationToken));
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
