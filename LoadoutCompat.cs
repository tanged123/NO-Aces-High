using System.Collections.Generic;
using NuclearOption.SavedMission;

namespace NOAcesHigh;

/// <summary>
/// Game 0.35 replaced <c>Loadout.weapons</c> (one <see cref="WeaponMount"/> per hardpoint set, null when empty)
/// with <c>Loadout.mounts</c>, a list of <see cref="Loadout.Mount"/> that can also carry cargo. These helpers give
/// the rest of the mod the old per-station view so its loadout logic stays as it was.
/// </summary>
internal static class LoadoutCompat
{
    /// <summary>The weapon on each station, in hardpoint-set order; null for an empty station. A snapshot: write with
    /// <see cref="AddWeapon"/> and <see cref="SetWeapon"/>.</summary>
    public static List<WeaponMount> Weapons(this Loadout loadout)
    {
        var mounts = loadout.mounts;
        var weapons = new List<WeaponMount>(mounts.Count);
        foreach (var mount in mounts)
            weapons.Add(mount.MountType == MountType.Empty ? null : mount.WeaponMount);
        return weapons;
    }

    /// <summary>Appends a station holding <paramref name="weapon"/> (null leaves it empty).</summary>
    public static void AddWeapon(this Loadout loadout, WeaponMount weapon) =>
        loadout.mounts.Add(Loadout.Mount.FromWeaponMountSafe(weapon));

    /// <summary>Puts <paramref name="weapon"/> on station <paramref name="index"/> (null empties it).</summary>
    public static void SetWeapon(this Loadout loadout, int index, WeaponMount weapon) =>
        loadout.mounts[index] = Loadout.Mount.FromWeaponMountSafe(weapon);
}
