using System.Collections.Generic;
using UnityEngine;

namespace StatLoader
{
    /// <summary>Finds the categories of any card, from the base game or from a mod.</summary>
    public static class CardClassifier
    {
        private const float Tolerance = 0.0001f;

        private static readonly Dictionary<string, StatCategory> Cache = new Dictionary<string, StatCategory>();

        public static StatCategory Classify(CardInfo card)
        {
            string id = CardId(card);
            if (Cache.TryGetValue(id, out StatCategory known)) { return known; }

            if (!Overrides.TryGet(id, out StatCategory result))
            {
                result = FromValues(card) | FromLabels(card);
                if (result == StatCategory.None) { result = StatCategory.Special; }
            }

            Cache[id] = result;
            return result;
        }

        /// <summary>Object name, unique per card, unlike the displayed name.</summary>
        public static string CardId(CardInfo card)
        {
            return card.gameObject.name.Replace("(Clone)", "").Trim();
        }

        private static StatCategory FromLabels(CardInfo card)
        {
            StatCategory result = StatCategory.None;
            if (card.cardStats == null) { return result; }

            foreach (CardInfoStat stat in card.cardStats)
            {
                if (stat != null) { result |= StatLabels.Classify(stat.stat, stat.amount, stat.positive); }
            }
            return result;
        }

        // Neutral values follow ApplyCardStats: 1 for what it multiplies, 0 for what it adds.
        private static StatCategory FromValues(CardInfo card)
        {
            StatCategory result = StatCategory.None;

            Gun gun = card.GetComponent<Gun>();
            if (gun)
            {
                if (Multiplies(gun.damage) || Multiplies(gun.bulletDamageMultiplier) || Multiplies(gun.dmgMOnBounce)
                    || Multiplies(gun.damageAfterDistanceMultiplier) || Multiplies(gun.chargeDamageMultiplier)
                    || Adds(gun.percentageDamage))
                {
                    result |= StatCategory.Damage;
                }
                if (Multiplies(gun.attackSpeed) || gun.lockGunToDefault)
                {
                    result |= StatCategory.FireRate;
                }
                // Improvements only, see StatLabels.Classify.
                if (gun.ammo > 0 || gun.ammoReg > Tolerance || gun.reloadTime < 1f - Tolerance || gun.reloadTimeAdd < -Tolerance)
                {
                    result |= StatCategory.Ammo;
                }
                if (gun.numberOfProjectiles != 0 || gun.bursts != 0 || gun.reflects != 0 || gun.smartBounce != 0
                    || gun.randomBounces != 0 || gun.bulletPortal != 0 || gun.ignoreWalls
                    || Multiplies(gun.projectileSpeed) || Multiplies(gun.projectielSimulatonSpeed)
                    || Multiplies(gun.gravity) || Multiplies(gun.knockback) || Multiplies(gun.multiplySpread)
                    || Multiplies(gun.speedMOnBounce) || Adds(gun.size) || Adds(gun.projectileSize)
                    || Adds(gun.spread) || Adds(gun.evenSpread) || Adds(gun.drag)
                    || Adds(gun.chargeNumberOfProjectilesTo))
                {
                    result |= StatCategory.Projectiles;
                }
            }

            CharacterStatModifiers player = card.GetComponent<CharacterStatModifiers>();
            if (player)
            {
                if (Multiplies(player.health) || Adds(player.regen) || Adds(player.lifeSteal)
                    || Adds(player.secondsToTakeDamageOver) || player.respawns != 0)
                {
                    result |= StatCategory.Survival;
                }
                if (Multiplies(player.movementSpeed) || Multiplies(player.jump) || Multiplies(player.gravity)
                    || player.numberOfJumps != 0)
                {
                    result |= StatCategory.Mobility;
                }
            }

            Block block = card.GetComponentInChildren<Block>(true);
            if (block)
            {
                if (Multiplies(block.cdMultiplier) || Adds(block.cdAdd) || block.additionalBlocks != 0 || block.autoBlock)
                {
                    result |= StatCategory.Block;
                }
                if (Adds(block.healing)) { result |= StatCategory.Survival; }
                if (Adds(block.forceToAdd) || Adds(block.forceToAddUp)) { result |= StatCategory.Mobility; }
            }

            return result;
        }

        private static bool Multiplies(float value) { return Mathf.Abs(value - 1f) > Tolerance; }

        private static bool Adds(float value) { return Mathf.Abs(value) > Tolerance; }
    }
}
