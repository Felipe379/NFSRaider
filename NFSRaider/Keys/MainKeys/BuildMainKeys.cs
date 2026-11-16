using NFSRaider.Enums;
using NFSRaider.Keys.MainKeys.AcidEffects;
using NFSRaider.Keys.MainKeys.Brands;
using NFSRaider.Keys.MainKeys.Cars;
using NFSRaider.Keys.MainKeys.CarsCollisionBounds;
using NFSRaider.Keys.MainKeys.CarsPartGroups;
using NFSRaider.Keys.MainKeys.CarsPositionMarkers;
using NFSRaider.Keys.MainKeys.CarsSlotTypes;
using NFSRaider.Keys.MainKeys.CarsTextures;
using NFSRaider.Keys.MainKeys.CarsVinyls;
using NFSRaider.Keys.MainKeys.FEng;
using NFSRaider.Keys.MainKeys.Files;
using NFSRaider.Keys.MainKeys.GCareers;
using NFSRaider.Keys.MainKeys.Global;
using NFSRaider.Keys.MainKeys.LanguageLabels;
using NFSRaider.Keys.MainKeys.Macros;
using NFSRaider.Keys.MainKeys.Materials;
using NFSRaider.Keys.MainKeys.Nis;
using NFSRaider.Keys.MainKeys.PartsLists;
using NFSRaider.Keys.MainKeys.Presets;
using NFSRaider.Keys.MainKeys.PresetSkins;
using NFSRaider.Keys.MainKeys.Solids;
using NFSRaider.Keys.MainKeys.SunInfos;
using NFSRaider.Keys.MainKeys.Textures;
using NFSRaider.Keys.MainKeys.Tracks;
using NFSRaider.Keys.MainKeys.VltList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NFSRaider.Keys.MainKeys
{
    public class BuildMainKeys : Builder
    {
        private readonly int _processorCount;
        private readonly object _lockObject = new object();

        public BuildMainKeys(int processorCount)
        {
            _processorCount = processorCount;
        }

        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            var mainKeys = new HashSet<string>(20_000_000);

            for (int i = 0; i < 256; i++)
            {
                mainKeys.Add(i.ToString("D2"));
                mainKeys.Add(i.ToString());
            }

            var builders = new List<Builder>
            {
                new BuildAcidEffects(),
                new BuildBrands(),
                new BuildCars(),
                new BuildCarCollisionBounds(),
                new BuildCarsPartGroups(),
                new BuildCarsPositionMarkers(),
                new BuildCarsSlotTypes(),
                new BuildCarsTextures(),
                new BuildCarsVinyls(),
                new BuildFEng(),
                new BuildFiles(),
                new BuildGCareers(),
                new BuildGlobal(),
                new BuildLanguageLabels(),
                new BuildMaterials(),
                new BuildMacros(),
                new BuildNis(),
                new BuildPresets(),
                new BuildPresetSkins(),
                new BuildSolids(),
                new BuildSunInfos(),
                new BuildTextures(),
                new BuildVlt(),
            };
            builders.AddRange(BuildTracks.Builders);

            var sources = new List<Func<HashSet<string>>> { () => new BuildPartsList().GetAllParts(cancellationToken) };
            sources.AddRange(builders.Select(builder => (Func<HashSet<string>>)(() => builder.GetKeys(gameFilter, cancellationToken))));

            Parallel.ForEach(sources, new ParallelOptions
            {
                MaxDegreeOfParallelism = _processorCount,
                CancellationToken = cancellationToken
            }, source =>
            {
                var keys = source();
                cancellationToken.ThrowIfCancellationRequested();

                lock (_lockObject)
                {
                    mainKeys.UnionWith(keys);
                }
            });

            return mainKeys;
        }
    }
}
