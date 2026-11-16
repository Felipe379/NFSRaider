using NFSRaider.Enums;
using NFSRaider.Keys.MainKeys.Cars;
using NFSRaider.Keys.MainKeys.PartsLists.Carbon;
using NFSRaider.Keys.MainKeys.PartsLists.HotPursuit2;
using NFSRaider.Keys.MainKeys.PartsLists.MostWanted;
using NFSRaider.Keys.MainKeys.PartsLists.ProStreet;
using NFSRaider.Keys.MainKeys.PartsLists.Undercover;
using NFSRaider.Keys.MainKeys.PartsLists.UndercoverCG;
using NFSRaider.Keys.MainKeys.PartsLists.Underground1;
using NFSRaider.Keys.MainKeys.PartsLists.Underground2;
using NFSRaider.Keys.MainKeys.PartsLists.World;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NFSRaider.Keys.MainKeys.PartsLists
{
    public class BuildPartsList
    {
        private readonly HashSet<string> CarList = new(
            new BuildCars().GetKeys(Game.Carbon)
            .Concat(new BuildCars().GetKeys(Game.ProStreet))
            .Concat(new BuildCars().GetKeys(Game.UndercoverCG))
            .Concat(new BuildCars().GetKeys(Game.Undercover))
            );

        public HashSet<string> GetAllParts(CancellationToken cancellationToken = default)
        {
            var allParts = new HashSet<string>();

            AddGameParts(allParts, cancellationToken,
                () => new BuildCarbonPartsList().GetAllCarbonParts(),
                () => new BuildProStreetPartsList().GetAllProStreetParts(),
                () => new BuildUndercoverCGPartsList().GetAllUndercoverCGParts(),
                () => new BuildUndercoverPartsList().GetAllUndercoverParts());

            foreach (var lod in Lods.List)
            {
                foreach (var car in CarList)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    allParts.Add(car + lod);
                    foreach (var part in Parts.List)
                    {
                        allParts.Add(car + part + lod);
                    }
                }
            }

            AddGameParts(allParts, cancellationToken,
                () => new BuildHotPursuit2PartsList().GetAllHotPursuit2Parts(),
                () => new BuildUnderground1PartsList().GetAllUnderground1Parts(),
                () => new BuildUnderground2PartsList().GetAllUnderground2Parts(),
                () => new BuildMostWantedPartsList().GetAllMostWantedParts(),
                () => new BuildWorldPartsList().GetAllWorldParts());

            return allParts;
        }

        private static void AddGameParts(HashSet<string> allParts, CancellationToken cancellationToken, params Func<IEnumerable<string>>[] gameParts)
        {
            foreach (var parts in gameParts)
            {
                cancellationToken.ThrowIfCancellationRequested();
                allParts.UnionWith(parts());
            }
        }
    }
}
