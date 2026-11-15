using NFSRaider.Enums;
using System.Collections.Generic;

namespace NFSRaider.Keys
{
    public class KeysCache
    {
        public string[] Keys { get; private set; }
        public List<RaiderResult> UnresolvedKeys { get; private set; }
        public bool UseMainKeys { get; private set; }
        public bool UseUserKeys { get; private set; }
        public bool UseMergedKeysFile { get; private set; }
        public Game? GameFilter { get; private set; }

        public bool IsLoaded => Keys != null && UnresolvedKeys != null;

        public void Store(string[] keys, List<RaiderResult> unresolvedKeys, bool useMainKeys, bool useUserKeys, bool useMergedKeysFile, Game? gameFilter)
        {
            Keys = keys;
            UnresolvedKeys = unresolvedKeys;
            UseMainKeys = useMainKeys;
            UseUserKeys = useUserKeys;
            UseMergedKeysFile = useMergedKeysFile;
            GameFilter = gameFilter;
        }

        public bool Matches(bool useMainKeys, bool useUserKeys, bool useMergedKeysFile, Game? gameFilter)
        {
            return IsLoaded && UseMainKeys == useMainKeys && UseUserKeys == useUserKeys && UseMergedKeysFile == useMergedKeysFile && GameFilter == gameFilter;
        }

        public void Clear()
        {
            Keys = null;
            UnresolvedKeys = null;
        }
    }
}
