using System;
using System.Collections.Generic;
using System.Linq;
using Content.Shared.CMU14.Survivors;
using Content.Shared.Preferences;
using Content.Shared.Roles;
using Robust.Shared.GameObjects;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server.CMU14.Survivors;

/// <summary>
///     Assigns the survivor population: every survivor roller receives one of the colony's survivor
///     presets, chosen from the player's survivor preference.
/// </summary>
/// <remarks>
///     This is the colony's survivor population, ported from CM-SS13. It is deliberately independent of the faction
///     survivor vote: survivors always spawn, they never consult the faction pool, and they wear the ported survivor
///     jobs' own gear rather than the faction survivor loadouts.
/// </remarks>
public sealed class SurvivorPresetSystem : EntitySystem
{
    /// <summary>
    ///     How many survivors a colony will place in one category before a further preference for it is ignored,
    ///     mirroring CM-SS13's <c>MAX_SURVIVOR_PER_TYPE</c>. -1 means unlimited.
    /// </summary>
    private static readonly Dictionary<SurvivorPresetCategory, int> CategoryLimit = new()
    {
        { SurvivorPresetCategory.Any, -1 },
        { SurvivorPresetCategory.Civilian, -1 },
        { SurvivorPresetCategory.Security, 2 },
        { SurvivorPresetCategory.Science, 2 },
        { SurvivorPresetCategory.Medical, 3 },
        { SurvivorPresetCategory.Engineering, 4 },
        { SurvivorPresetCategory.Corporate, 2 },
    };

    [Dependency] private readonly IPrototypeManager _prototypes = default!;
    [Dependency] private readonly IRobustRandom _random = default!;

    /// <summary>
    ///     Resolves one survivor job per player. Players whose preference the colony cannot satisfy (no such
    ///     preset on the map, or the category is already full) fall back to any available preset, exactly like
    ///     CM-SS13 degrades an unsatisfiable survivor preference to "Any Survivor".
    /// </summary>
    public Dictionary<NetUserId, ProtoId<JobPrototype>> Assign(
        IReadOnlyCollection<NetUserId> players,
        IReadOnlyList<ProtoId<SurvivorPresetPrototype>> pool,
        Func<NetUserId, HumanoidCharacterProfile?> profileOf)
    {
        var result = new Dictionary<NetUserId, ProtoId<JobPrototype>>();
        var presets = pool
            .Where(id => _prototypes.HasIndex<SurvivorPresetPrototype>(id))
            .Select(id => _prototypes.Index<SurvivorPresetPrototype>(id))
            .ToList();

        if (presets.Count == 0)
            return result;

        var taken = new Dictionary<SurvivorPresetCategory, int>();

        foreach (var player in players)
        {
            var preference = profileOf(player)?.SurvivorPreference ?? SurvivorPresetCategory.Any;
            var preset = Pick(presets, preference, taken) ?? Pick(presets, SurvivorPresetCategory.Any, taken);

            if (preset == null)
                continue;

            result[player] = preset.Job;
            taken[preset.Category] = taken.GetValueOrDefault(preset.Category) + 1;
        }

        return result;
    }

    private SurvivorPresetPrototype? Pick(
        IReadOnlyList<SurvivorPresetPrototype> presets,
        SurvivorPresetCategory category,
        Dictionary<SurvivorPresetCategory, int> taken)
    {
        if (!HasRoom(category, taken))
            return null;

        // "Any" and "Civilian" are both open-ended: a player who expressed no preference takes the generic bodies,
        // which is what CM-SS13's ANY_SURVIVOR pool degrades to.
        var categoryPresets = category == SurvivorPresetCategory.Any
            ? presets.Where(preset => preset.Category is SurvivorPresetCategory.Any or SurvivorPresetCategory.Civilian).ToList()
            : presets.Where(preset => preset.Category == category).ToList();

        if (categoryPresets.Count == 0)
            return null;

        return WeightedPick(categoryPresets);
    }

    private bool HasRoom(SurvivorPresetCategory category, Dictionary<SurvivorPresetCategory, int> taken)
    {
        var limit = CategoryLimit.GetValueOrDefault(category, -1);
        return limit < 0 || taken.GetValueOrDefault(category) < limit;
    }

    private SurvivorPresetPrototype WeightedPick(IReadOnlyList<SurvivorPresetPrototype> presets)
    {
        var total = presets.Sum(preset => Math.Max(1, preset.Weight));
        var roll = _random.Next(total);

        foreach (var preset in presets)
        {
            roll -= Math.Max(1, preset.Weight);
            if (roll < 0)
                return preset;
        }

        return presets[^1];
    }
}
