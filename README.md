# StatLoader

**Dans ROUNDS, tu choisis tes cartes. Avec StatLoader, tu choisis aussi ce que tu cherches.**

![Le menu de StatLoader : neuf cartes, une par type de stat](docs/images/menu-fr.png)

## Le principe

Tu veux taper plus fort, mais le jeu ne te propose que du saut et du rechargement ? StatLoader ajoute une petite question avant chaque pioche :

1. **Le jeu te demande quelle stat tu veux.** Par exemple, « Dégâts ». À chaque pioche, seules 3 à 6 stats sont proposées, tirées au hasard.
2. **Tu choisis**, avec les mêmes touches que pour les cartes.
3. **Toutes les cartes proposées touchent à cette stat.** À toi de prendre la meilleure.

Envie de garder la surprise ? Choisis « Toutes », et la pioche redevient normale.

## Les loadouts

Ton build te plaît ? Garde-le pour une autre partie.

1. **Sauvegarde-le.** Avant une pioche, choisis « Sauver le loadout ». Ta pioche n'est pas consommée. Tes trois meilleures stats donnent son nom au loadout : *Dravoxum*, par exemple.
2. **Équipe-le.** Dans une autre partie, choisis « Loadouts », puis l'un d'eux. Une phrase sous la main résume son style, par exemple « Beaucoup de PV, du vol de vie et un blocage plus fréquent ». Là non plus, ta pioche n'est pas consommée.
3. **Choisis tes stats comme d'habitude.** Chaque main contient maintenant une carte de ton loadout, peu importe sa rareté, avec le nom du loadout sur un bandeau. Les autres touchent à la stat choisie.

Les cartes reviennent dans l'ordre où tu les avais prises. Si tu ne prends pas celle du loadout, elle garde sa place et revient dans la main suivante. Pour retirer un loadout, choisis-le à nouveau dans la liste.

**Pour les gérer**, va dans les options du mod, puis **Manage loadouts**. Clique sur un loadout pour voir ses cartes, dessinées comme en jeu, ou pour le supprimer définitivement.

**Tu joues en ligne ?** Les loadouts avantagent ceux qui en ont. Mettez-vous d'accord avant.

## Bon à savoir

- **Il marche avec les cartes des autres mods.** Elles sont classées automatiquement.
- **Il marche avec Pick N Cards.** Si tu prends plusieurs cartes, tu choisis une stat avant chacune.
- **Une carte peut être dans plusieurs catégories.** *Glass Cannon* double tes dégâts mais réduit tes PV : elle est donc dans « Dégâts » et dans « PV et survie ». Lis bien la carte avant de la prendre !
- **« Munitions » ne montre que des améliorations**, car beaucoup de cartes ralentissent un peu le rechargement sans rapport avec leur effet.
- **Pas assez de cartes dans une catégorie ?** La main est complétée avec d'autres cartes.
- **Tes amis n'ont pas besoin de l'installer.** Il ne change que ta pioche.

## Pas encore testé

Ces cas devraient marcher, mais n'ont pas été confirmés en partie : une partie complète avec un loadout, la page **Manage loadouts**, le jeu en ligne avec des joueurs qui n'ont pas StatLoader, PickTimer (son chrono doit démarrer après le choix de la stat) et les bots de RoundsWithBots. Un souci ? [Signale-le ici](https://github.com/Druineau1/RoundsMod/issues).

## Installer

StatLoader n'est pas encore sur Thunderstore. En attendant, [compile-le](#pour-les-développeurs), puis importe le zip dans Thunderstore Mod Manager avec **Settings > Import local mod**.

**Tu avais StatPicker ?** C'est l'ancien nom du mod. Désinstalle-le, sinon les deux fonctionnent en même temps. Tes réglages repartent de zéro. Pour garder tes loadouts et tes corrections de catégories, copie le dossier `loadouts` et le fichier `overrides.txt` de `BepInEx/config/StatPicker` vers `BepInEx/config/StatLoader`.

Le menu est en anglais par défaut. Pour le passer en français : options des mods, puis **StatLoader**.

Dans ces mêmes options, tu peux désactiver le tirage au hasard pour retrouver toutes les stats à chaque fois, ou désactiver les loadouts. Le nombre de stats proposées se règle dans `BepInEx/config/druineau.rounds.statloader.cfg` (`Minimum` et `Maximum`).

## Une carte est mal classée ?

Ouvre le dossier `BepInEx/config/StatLoader` de ton profil : `cards.tsv` liste les catégories de chaque carte, et `overrides.txt` te permet de les corriger. Relance ensuite le jeu.

## Pour les développeurs

Il faut le SDK .NET 8, le jeu, et un profil Thunderstore Mod Manager contenant UnboundLib et ModdingUtils.

```
dotnet build src/StatLoader -c Release
dotnet test tests/StatLoader.Tests
```

La première commande crée le zip dans `dist/`. Si le jeu ou le profil ne sont pas aux emplacements par défaut, ajoute `-p:GameDir="..."` et `-p:ProfileDir="..."`.

- [Règles du mod et contraintes techniques](docs/SPEC.md)
- [Journal du projet](docs/JOURNAL.md)
