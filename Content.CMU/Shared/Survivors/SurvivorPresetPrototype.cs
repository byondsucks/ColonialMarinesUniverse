using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Shared.CMU14.Survivors;

/// <summary>
///     One survivor preset a colony can spawn: the category it belongs to and the job that dresses the body.
///     Ported from CM-SS13's per-map survivor preset lists, where a map lists the presets it offers and repeats an
///     entry to weight it.
/// </summary>
[Prototype]
public sealed partial class SurvivorPresetPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField(required: true)]
    public SurvivorPresetCategory Category { get; private set; }

    /// <summary>Player-facing name of this preset, shown in the survivor preference picker and the spawn message.</summary>
    [DataField(required: true)]
    public LocId Name { get; private set; }

    /// <summary>The job whose starting gear and identity this preset spawns with.</summary>
    [DataField(required: true)]
    public ProtoId<JobPrototype> Job { get; private set; }

    /// <summary>
    ///     Relative weight when the map offers several presets of the same category. CM-SS13 weights by listing a
    ///     preset twice; this is the same idea with an explicit number.
    /// </summary>
    [DataField]
    public int Weight { get; private set; } = 1;

    /// <summary>
    ///     Part of the default colony population: used when the colony lists no presets of its own, so survivors
    ///     still spawn everywhere.
    /// </summary>
    [DataField]
    public bool Standard { get; private set; }
}
