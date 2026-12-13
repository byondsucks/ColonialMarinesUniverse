namespace Content.Shared.CMU14.Survivors;

/// <summary>
///     The survivor categories a player picks between, ported from CM-SS13's survivor variants
///     (code/__DEFINES/job.dm). Every colony fields this population; faction survivors are rolled separately.
/// </summary>
public enum SurvivorPresetCategory : byte
{
    /// <summary>No preference: any category the map offers.</summary>
    Any,

    /// <summary>Unskilled colonist, the default body of a survivor group.</summary>
    Civilian,

    Security,
    Medical,
    Science,
    Engineering,
    Corporate,
}
