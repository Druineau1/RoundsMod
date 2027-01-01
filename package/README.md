# StatLoader

**In ROUNDS, you pick your cards. With StatLoader, you also pick what you are looking for.**

![The StatLoader menu: nine cards, one per type of stat](https://raw.githubusercontent.com/Druineau1/RoundsMod/main/docs/images/menu-en.png)

## How it works

1. **Before each draw, the game asks which stat you want.** Damage, for example. Each draw offers only 3 to 6 stats, drawn at random.
2. **You choose**, with the same controls as the cards.
3. **Every card you are offered affects that stat.** Take the best one.

Want to keep the surprise? Choose "All" for a normal draw.

## Loadouts

Like your build? Keep it for another game.

1. **Save it.** Before any draw, choose "Save loadout". This does not use up your pick. Your three best stats give the loadout its name: *Dravoxum*, for example.
2. **Equip it.** In another game, choose "Loadouts", then one of them. A sentence below the hand sums up its style, such as "Lots of health, life steal and frequent blocks". This does not use up your pick either.
3. **Choose your stats as usual.** Every hand now holds one card from your loadout, whatever its rarity, with the name of the loadout on a banner. The others affect the stat you chose.

Cards come back in the order you first took them. If you do not take the loadout card, it keeps its place and returns in the next hand. To remove a loadout, choose it again in the list.

**To manage them**, open "Manage loadouts" in the mod options. Click a loadout to see its cards, drawn as in the game, or to delete it for good.

**Playing online?** Loadouts are an advantage over players who do not have them. Agree on it first.

## Good to know

- **Works with cards from other mods.** They are sorted automatically.
- **Works with Pick N Cards.** If you pick several cards, you choose a stat before each one.
- **A card can be in several categories.** *Glass Cannon* doubles your damage but cuts your health, so it is in both. Read the card before you take it!
- **"Ammo" only shows improvements**, because many cards slow your reload a little for an unrelated effect.
- **Not enough cards in a category?** The hand is completed with other cards.
- **Your friends do not need it.** It only changes your own draw.

## Not tested yet

These should work, but nobody has confirmed them in a real game: a full game with a loadout, the "Manage loadouts" page, online games where some players do not have StatLoader, PickTimer (its countdown should start after you choose a stat), and bots from RoundsWithBots. Tell me [on GitHub](https://github.com/Druineau1/RoundsMod/issues) if something goes wrong.

## Coming from StatPicker?

StatPicker is the old name of this mod. Uninstall it, or both will run at the same time. Your settings start fresh. To keep your loadouts and category corrections, copy the `loadouts` folder and `overrides.txt` from `BepInEx/config/StatPicker` to `BepInEx/config/StatLoader`.

## Options

In the mod options menu: turn StatLoader off, turn off the random stats to always see them all, turn off the loadouts, manage them, or show the menu in French. To change how many stats are offered, edit `Minimum` and `Maximum` in `BepInEx/config/druineau.rounds.statloader.cfg`.

## Wrong category?

In `BepInEx/config/StatLoader`, `cards.tsv` lists the categories of every card. To correct one, edit `overrides.txt` and restart the game.
