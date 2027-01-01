# StatPicker

**In ROUNDS, you pick your cards. With StatPicker, you also pick what you are looking for.**

![The StatPicker menu: nine cards, one per type of stat](https://raw.githubusercontent.com/Druineau1/RoundsMod/main/docs/images/menu-en.png)

## How it works

1. **Before each draw, the game asks which stat you want.** Damage, for example. Each draw offers only 3 to 6 stats, drawn at random.
2. **You choose**, with the same controls as the cards.
3. **Every card you are offered affects that stat.** Take the best one.

Want to keep the surprise? Choose "All" for a normal draw.

## Good to know

- **Works with cards from other mods.** They are sorted automatically.
- **Works with Pick N Cards.** If you pick several cards, you choose a stat before each one.
- **A card can be in several categories.** *Glass Cannon* doubles your damage but cuts your health, so it is in both. Read the card before you take it!
- **"Ammo" only shows improvements**, because many cards slow your reload a little for an unrelated effect.
- **Not enough cards in a category?** The hand is completed with other cards.
- **Your friends do not need it.** It only changes your own draw.

## Not tested yet

These should work, but nobody has confirmed them in a real game: online games where some players do not have StatPicker, PickTimer (its countdown should start after you choose a stat), and bots from RoundsWithBots. Tell me [on GitHub](https://github.com/Druineau1/RoundsMod/issues) if something goes wrong.

## Options

In the mod options menu: turn StatPicker off, turn off the random stats to always see them all, or show the menu in French. To change how many stats are offered, edit `Minimum` and `Maximum` in `BepInEx/config/druineau.rounds.statpicker.cfg`.

## Wrong category?

In `BepInEx/config/StatPicker`, `cards.tsv` lists the categories of every card. To correct one, edit `overrides.txt` and restart the game.
