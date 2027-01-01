using System;

namespace StatPicker
{
    /// <summary>Stats a card touches, as a bonus or a malus (bonus only for Ammo). A card can have several.</summary>
    [Flags]
    public enum StatCategory
    {
        None = 0,
        Damage = 1,
        Survival = 2,
        FireRate = 4,
        Ammo = 8,
        Projectiles = 16,
        Block = 32,
        Mobility = 64,
        /// <summary>No recognised stat.</summary>
        Special = 128
    }
}
