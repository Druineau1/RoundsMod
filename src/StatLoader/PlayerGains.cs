using System.Collections.Generic;
using UnityEngine;

namespace StatLoader
{
    /// <summary>Compares the stats of a player to those of a player without cards.</summary>
    internal static class PlayerGains
    {
        // Starting values, from the ResetStats methods of the game.
        private const double StartHealth = 100;
        private const double StartAttackSpeed = 0.3;
        private const double StartAmmo = 3;

        // Stats that start at zero have no ratio, so this much of them counts as "twice as good".
        private const double BouncesToDouble = 4;
        private const double LifeStealToDouble = 0.5;
        private const double RegenerationToDouble = 10;

        // Delays can reach zero with enough cards.
        private const double ShortestDelay = 0.001;

        public static Dictionary<LoadoutStat, double> Of(Player player)
        {
            CharacterData data = player.data;
            CharacterStatModifiers stats = data.stats;
            Block block = data.block;
            Gun gun = data.weaponHandler.gun;
            GunAmmo ammo = gun.GetComponentInChildren<GunAmmo>();
            double attackDelay = gun.lockGunToDefault ? gun.defaultCooldown : gun.attackSpeed;

            return new Dictionary<LoadoutStat, double>
            {
                { LoadoutStat.Damage, gun.damage * gun.bulletDamageMultiplier },
                { LoadoutStat.Health, data.maxHealth / StartHealth },
                { LoadoutStat.AttackSpeed, Shorter(StartAttackSpeed, attackDelay) },
                { LoadoutStat.Ammo, ammo.maxAmmo / StartAmmo },
                { LoadoutStat.Reload, Shorter(ammo.reloadTime, (ammo.reloadTime + ammo.reloadTimeAdd) * ammo.reloadTimeMultiplier) },
                { LoadoutStat.Bullets, gun.numberOfProjectiles * Mathf.Max(1, gun.bursts) },
                { LoadoutStat.Bounces, 1 + gun.reflects / BouncesToDouble },
                { LoadoutStat.BulletSpeed, gun.projectileSpeed * gun.projectielSimulatonSpeed },
                { LoadoutStat.Block, Shorter(block.cooldown, block.Cooldown()) },
                { LoadoutStat.MoveSpeed, stats.movementSpeed },
                { LoadoutStat.Jump, stats.jump * Mathf.Max(1, data.jumps) },
                { LoadoutStat.LifeSteal, 1 + stats.lifeSteal / LifeStealToDouble },
                { LoadoutStat.Regeneration, 1 + data.healthHandler.regeneration / RegenerationToDouble }
            };
        }

        private static double Shorter(double start, double now)
        {
            return start / System.Math.Max(now, ShortestDelay);
        }
    }
}
