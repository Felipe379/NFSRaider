using NFSRaider.Enums;
using NFSRaider.Results;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace NFSRaider.Keys.UnresolvedKeys
{
    public class BuildUnresolvedKeys : Builder
    {
        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            return new HashSet<string>(GetUnresolvedKeys(gameFilter, cancellationToken).Where(c => c.Status == HashStatus.Known).Select(c => c.Value));
        }

        public List<RaiderResult> GetUnresolvedKeys(Game? gameFilter = null, CancellationToken cancellationToken = default, ResultsFileSummary summary = null)
        {
            summary ??= new ResultsFileSummary();

            var files = GetDirectoryFiles(GetDirectory(GetType()));

            if (gameFilter != null)
                files = FilterPerGame(files, gameFilter.Value).Select(d => d.file).ToArray();

            var unresolvedKeys = new List<RaiderResult>();

            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                unresolvedKeys.AddRange(ResultsFile.Read(File.ReadLines(file), NumericBase.Hexadecimal, false, summary));
            }

            return unresolvedKeys;
        }
    }
}
