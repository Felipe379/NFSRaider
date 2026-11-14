using NFSRaider.Enums;
using NFSRaider.Keys.MainKeys.Tracks.Animations;
using NFSRaider.Keys.MainKeys.Tracks.BarrierGroups;
using NFSRaider.Keys.MainKeys.Tracks.CollisionVolumes;
using NFSRaider.Keys.MainKeys.Tracks.EventSequencers;
using NFSRaider.Keys.MainKeys.Tracks.EventTriggers;
using NFSRaider.Keys.MainKeys.Tracks.LightFlaresPack;
using NFSRaider.Keys.MainKeys.Tracks.LightSourcesPack;
using NFSRaider.Keys.MainKeys.Tracks.ParameterSets;
using NFSRaider.Keys.MainKeys.Tracks.PositionMarkers;
using NFSRaider.Keys.MainKeys.Tracks.SceneryGroups;
using NFSRaider.Keys.MainKeys.Tracks.Smokeable;
using NFSRaider.Keys.MainKeys.Tracks.Solids;
using NFSRaider.Keys.MainKeys.Tracks.Textures;
using NFSRaider.Keys.MainKeys.Tracks.TroughBoundaries;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace NFSRaider.Keys.MainKeys.Tracks
{
    public class BuildTracks : Builder
    {
        public static IEnumerable<Builder> Builders => new Builder[]
        {
            new BuildParameterSets(),
            new BuildPositionMarkers(),
            new BuildCollisionVolumes(),
            new BuildAnimations(),
            new BuildEventTriggers(),
            new BuildEventSequencers(),
            new BuildLightFlaresPack(),
            new BuildLightSourcesPack(),
            new BuildBarrierGroups(),
            new BuildSceneryGroups(),
            new BuildSolids(),
            new BuildSmokeable(),
            new BuildTextures(),
            new BuildTroughBoundaries(),
        };

        public override HashSet<string> GetKeys(Game? gameFilter = null, CancellationToken cancellationToken = default)
        {
            return new HashSet<string>(Builders.SelectMany(builder => builder.GetKeys(gameFilter, cancellationToken)));
        }
    }
}
