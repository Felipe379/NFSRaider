using NFSRaider.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace NFSRaider.Keys
{
    public abstract class Builder
    {
        private static readonly string RootNamespace = typeof(Builder).Namespace[..typeof(Builder).Namespace.LastIndexOf('.')];
        private static readonly string KeysRoot = FindKeysRoot(AppContext.BaseDirectory);

        public abstract HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default);

        internal static string FindKeysRoot(string startDirectory)
        {
            if (Directory.Exists(Path.Combine(startDirectory, "Keys")))
            {
                return startDirectory;
            }

            for (var directory = new DirectoryInfo(startDirectory).Parent; directory != null; directory = directory.Parent)
            {
                var projectDirectory = Path.Combine(directory.FullName, RootNamespace);
                if (Directory.Exists(Path.Combine(projectDirectory, "Keys")))
                {
                    return projectDirectory;
                }
            }

            return startDirectory;
        }

        internal static string GetDirectory(Type builderClass)
        {
            var directory = builderClass.Namespace[(RootNamespace.Length + 1)..].Replace('.', Path.DirectorySeparatorChar);

            return Path.Combine(KeysRoot, directory);
        }

        internal static string[] GetDirectoryFiles(string directory)
        {
            if (!Directory.Exists(directory))
            {
                return Array.Empty<string>();
            }

            var files = Directory.GetFiles(directory, "*.txt", SearchOption.AllDirectories);

            return files;
        }

        internal static IEnumerable<(string file, Game matchingFlag)> FilterPerGame(string[] files, Game gameFilter)
        {
            var allGameNames = Enum.GetNames(typeof(Game)).Except(new[] { Game.Shared.ToString() });
            var selectedGames = allGameNames
                .Where(name => gameFilter.HasFlag((Game)Enum.Parse(typeof(Game), name)))
                .ToList();

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);
                Game matchedFlag;

                var matchedGame = selectedGames.SingleOrDefault(game => fileName.StartsWith($"{game}."));
                if (matchedGame != null)
                    matchedFlag = (Game)Enum.Parse(typeof(Game), matchedGame);
                else if (gameFilter.HasFlag(Game.Shared) && allGameNames.Except(selectedGames).All(game => !fileName.StartsWith($"{game}.")))
                    matchedFlag = Game.Shared;
                else
                    continue;


                yield return (file, matchedFlag);
            }
        }
    }
}
