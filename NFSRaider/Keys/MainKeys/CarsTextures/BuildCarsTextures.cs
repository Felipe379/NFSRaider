using NFSRaider.Enums;
using NFSRaider.Helpers;
using NFSRaider.Keys.MainKeys.Cars;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NFSRaider.Keys.MainKeys.CarsTextures
{
    public class BuildCarsTextures : Builder
    {
        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var carsTextures = new HashSet<string>();
            var files = GetDirectoryFiles(GetDirectory(GetType()));
            (string file, Game matchedFlag)[] filteredFiles;

            if (gameFilter != null)
                filteredFiles = FilterPerGame(files, gameFilter.Value).ToArray();
            else
                filteredFiles = FilterPerGame(files, (Game)int.MaxValue).ToArray();

            var sharedFiles = filteredFiles.Where(f => f.matchedFlag == Game.Shared).ToArray();
            var groups = filteredFiles.GroupBy(f => f.matchedFlag);
            var missingGroups = Enum.GetValues(typeof(Game)).Cast<Game>().Except(groups.Select(g => g.Key)).DefaultIfEmpty((Game)0).Aggregate((acc, g) => acc | g);
            var sharedTextures = FileRead.ReadFiles(sharedFiles.Select(f => f.file), cancellationToken);

            foreach (var group in groups)
            {
                if (gameFilter != null && group.Key == Game.Shared && gameFilter != Game.Shared)
                    continue;

                var filter = group.Key == Game.Shared
                    ? missingGroups
                    : group.Key;

                var carList = new BuildCars().GetKeys(filter, cancellationToken);
                var textures = FileRead.ReadFiles(group.Select(f => f.file), cancellationToken);
                textures.UnionWith(sharedTextures);

                foreach (var car in carList)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    foreach (var texture in textures)
                        carsTextures.Add(car + texture);
                }
            }

            return carsTextures;
        }
    }
}
