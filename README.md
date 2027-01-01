# StatPicker

Mod QoL pour [ROUNDS](https://store.steampowered.com/app/1557740/ROUNDS/) : avant chaque carte, le joueur choisit la stat qu'il veut, et la pioche ne propose que des cartes qui touchent à cette stat. Il fonctionne avec les cartes des autres mods et avec Pick N Cards.

- [docs/SPEC.md](docs/SPEC.md) : règles du mod, contraintes techniques, avancement.
- [docs/JOURNAL.md](docs/JOURNAL.md) : comment le projet en est arrivé là, et pourquoi.
- [package/README.md](package/README.md) : présentation pour les joueurs (en anglais).

## Compiler

Il faut le SDK .NET 8, le jeu, et un profil Thunderstore Mod Manager contenant UnboundLib et ModdingUtils.

```
dotnet build src/StatPicker -c Release
dotnet test tests/StatPicker.Tests
```

La version Release crée `dist/StatPicker-<version>.zip`, à importer dans le manager avec **Settings > Import local mod**.

Si le jeu ou le profil ne sont pas aux emplacements par défaut, ajouter `-p:GameDir="..."` et `-p:ProfileDir="..."`.

Pour changer de version, modifier `Plugin.cs`, `StatPicker.csproj` et `package/manifest.json` ensemble.
