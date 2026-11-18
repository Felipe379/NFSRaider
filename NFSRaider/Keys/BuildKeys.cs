using NFSRaider.Case;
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
using System.Text;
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

        public IEnumerable<RaiderResult> GetUnresolvedKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var unresolvedKeys = _keysCache != null && _keysCache.IsLoaded && _keysCache.GameFilter == gameFilter
                ? _keysCache.UnresolvedKeys
                : new BuildUnresolvedKeys().GetUnresolvedKeys(gameFilter, cancellationToken);

            return unresolvedKeys.Where(c => c.HashType == _hashFactory.HashType);
        }

        public IEnumerable<RaiderResult> GetUnresolvedTargets(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            return GetUnresolvedKeys(gameFilter, cancellationToken).Where(c => c.Status == HashStatus.Unresolved);
        }

        public void GetKeyValue(HashSet<ulong> targets, Dictionary<ulong, List<string>> keyValuePairs, Dictionary<ulong, List<RaiderResult>> unresolvedKeyValuePairs,
            Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            List<RaiderResult> unresolvedKeys;
            IEnumerable<string> keys;

            if (_keysCache != null && _keysCache.Matches(_useMainKeys, _useUserKeys, _useMergedKeysFile, gameFilter))
            {
                unresolvedKeys = _keysCache.UnresolvedKeys;
                keys = _keysCache.Keys;
            }
            else
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (_keysCache?.IsLoaded == true)
                {
                    _keysCache.Clear();
                    GC.Collect();
                }

                unresolvedKeys = new BuildUnresolvedKeys().GetUnresolvedKeys(gameFilter, cancellationToken);
                var loadedKeys = _useMergedKeysFile
                    ? UseMergedKeysFile(cancellationToken)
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

                cancellationToken.ThrowIfCancellationRequested();
                GC.Collect();
            }

            ResolveKeys(keys, _hashFactory, _caseFactory, targets, keyValuePairs, cancellationToken);

            foreach (var unresolvedKey in unresolvedKeys)
            {
                if (unresolvedKey.HashType != _hashFactory.HashType || !targets.Contains(unresolvedKey.Hash))
                    continue;

                if (unresolvedKey.Status == HashStatus.Known)
                {
                    if (!keyValuePairs.TryGetValue(unresolvedKey.Hash, out var knownValues))
                    {
                        knownValues = new List<string>();
                        keyValuePairs.Add(unresolvedKey.Hash, knownValues);
                    }

                    if (!knownValues.Contains(unresolvedKey.Value))
                        knownValues.Add(unresolvedKey.Value);

                    continue;
                }

                if (!unresolvedKeyValuePairs.TryGetValue(unresolvedKey.Hash, out var values))
                {
                    values = new List<RaiderResult>();
                    unresolvedKeyValuePairs.Add(unresolvedKey.Hash, values);
                }

                if (!values.Exists(c => c.Value == unresolvedKey.Value && c.Info == unresolvedKey.Info))
                    values.Add(unresolvedKey);
            }
        }

        public static void AddResults(List<RaiderResult> results, IEnumerable<ulong> hashes, Dictionary<ulong, List<string>> keyValuePairs,
            Dictionary<ulong, List<RaiderResult>> unresolvedKeyValuePairs, HashType hashType, bool completed)
        {
            foreach (var hash in hashes)
            {
                var isUnresolved = unresolvedKeyValuePairs.TryGetValue(hash, out var unresolvedValues);
                var isKnown = keyValuePairs.TryGetValue(hash, out var values);

                if (isUnresolved)
                    results.AddRange(unresolvedValues);

                if (isKnown)
                {
                    foreach (var value in values)
                        results.Add(new RaiderResult { Hash = hash, Value = value, Status = HashStatus.Known, HashType = hashType });
                }

                if (!isUnresolved && !isKnown && completed)
                    results.Add(new RaiderResult { Hash = hash, Value = HashStatus.Unknown.GetEnumMemberValue(), Status = HashStatus.Unknown, HashType = hashType });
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

        private static HashSet<string> UseMergedKeysFile(CancellationToken cancellationToken)
        {
            var mergedKeys = new HashSet<string>();
            if (!File.Exists(MergedKeysFile))
                File.WriteAllText(MergedKeysFile, string.Empty, new UTF8Encoding(true));

            mergedKeys = FileRead.ReadFiles(new List<string> { MergedKeysFile }, cancellationToken);

            return mergedKeys;
        }

        public bool WriteKeysToFile(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var keys = GetKeys(gameFilter, cancellationToken);
            try
            {
                using (var writer = new StreamWriter(MergedKeysFile, false, new UTF8Encoding(true)))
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
