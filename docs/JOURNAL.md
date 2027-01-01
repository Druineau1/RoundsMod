# Journal du projet

Résumé des échanges qui ont mené au mod. Les règles en vigueur sont dans [SPEC.md](SPEC.md) ; ce fichier garde le contexte et les pistes écartées.

## 1er janvier 2027

### Idée de départ

Lors de la sélection de cartes, demander d'abord quel type de carte on veut, selon la stat recherchée. Exemple : choisir « dégâts » ne propose que des cartes qui touchent aux dégâts. Le mod doit être compatible avec Pick N Cards et avec les cartes de n'importe quel mod.

### Recherche

Lecture du code de PickNCards, UnboundLib et ModdingUtils, et décompilation de la pioche du jeu et des mods qui la modifient. À retenir :

- ModdingUtils offre une règle « cette carte est-elle autorisée ? » partagée par les mods : c'est le point d'accroche du filtre.
- Les auteurs n'écrivent pas les stats de la même façon : 145 libellés différents dans 8 mods de cartes.
- Aucun mod équivalent repéré sur Thunderstore, et le nom StatPicker y était libre.

### Choix faits, et pistes écartées

| Question | Choix | Écarté |
|---|---|---|
| Quelles cartes dans une catégorie ? | Bonus et malus | Bonus seulement ; une seule stat principale par carte |
| Combien de catégories ? | 8, plus « Toutes » | Une quinzaine, plus précises ; une par libellé |
| Multijoueur ? | Facultatif pour chaque joueur | Obligatoire pour tous ; solo uniquement |
| Trop peu de cartes ? | Compléter avec des cartes normales | Main réduite ; catégorie bloquée |
| Quand demander ? | Avant chaque carte | Une fois par manche ; une fois par partie |
| Limite de temps ? | Aucune, le chrono de PickTimer attend | Un tiers du temps de PickTimer |
| Où chercher la stat ? | Valeurs réelles et lignes de stats | Description de la carte |
| Diffusion ? | Privé, puis Thunderstore | Publication immédiate |

Conséquence acceptée du multijoueur facultatif : un joueur qui a le mod construit son deck plus facilement que les autres.

### Changement après les premiers chiffres

Sur 81 cartes classées « Munitions et rechargement » dans le profil de test, 45 n'y étaient que pour un petit malus de rechargement. Cette catégorie ne garde donc que les bonus (34 cartes ensuite). « Blocage » garde ses malus : ses cartes à effet déclenché rallongent souvent le temps de recharge, mais intéressent ceux qui jouent autour du blocage.

### Interface

Trois maquettes comparées : cartes en arc, bandeau d'icônes, roue. Les **cartes** ont été retenues, car elles s'enchaînent naturellement avec la pioche et gardent les mêmes touches. Le rappel des touches en bas de l'écran a été retiré, jugé inutile.

### Versions

| Version | Contenu | Essai en jeu |
|---|---|---|
| 0.1.0 | Classement des cartes et export de la liste | Profil v.1, 385 cartes classées |
| 0.2.0 | Filtre et premier menu | Non essayée |
| 0.2.1 | Munitions : bonus uniquement | Profil v.1 : menu, touches et filtre validés |
| 0.3.0 | Menu en cartes | Profil v.1, aucune erreur de StatPicker dans le journal |
| 0.3.1 | Rappel des touches retiré | Profil v.1 : plusieurs choix par manche avec Pick N Cards validés |
| 1.0.0 | Même code que la 0.3.1, avec l'icône définitive et les notes de version | À importer une fois avant publication |

### Blocage du profil v.2

Ce profil (157 mods) se fige pendant le chargement, avant le menu principal. Il se fige aussi avec StatPicker désactivé : le mod n'est pas en cause. Piste non confirmée : SandboxImprovements, qui prépare un aperçu de chaque carte.

### Présentation

Le README a été réécrit pour des joueurs : le principe en trois étapes, puis les points utiles, et la technique tout en bas. Une version anglaise suit le même plan pour Thunderstore. L'image du menu est une illustration tirée de la maquette ([banner.html](../assets/banner.html)), pas une capture du jeu.

Pas de PRD ni d'issues : le projet est petit et mené par une seule personne. Les issues GitHub serviront après la publication, pour les bugs signalés.

### Changement de nom

Le mod s'appelait StatPicker ; il devient **StatLoader**. L'identifiant BepInEx, le dossier de configuration et le nom du zip changent aussi. Les mentions de StatPicker dans ce journal datent d'avant. La disponibilité du nouveau nom sur Thunderstore reste à vérifier.

### Méthode

- **Comprendre un autre mod** : lire son code sur GitHub s'il existe, sinon décompiler sa `.dll` avec `ilspycmd`.
- **Vérifier le classement** : `BepInEx/config/StatLoader/cards.tsv`, réécrit à chaque lancement.
- **Chercher une erreur** : `BepInEx/LogOutput.log` dans le dossier du profil. Celles de sdnuor, CHC, ModdingUtils et du son existent sans lien constaté avec StatLoader.
- **Attribuer un blocage** : relancer le même profil sans StatLoader avant de chercher plus loin.

## Pour reprendre

La version 1.0.0 est prête, mais pas publiée. Elle a été préparée sans attendre les essais ci-dessous ; les deux README les signalent comme non confirmés.

### Essais restants

1. Dans un petit profil avec Pick N Cards, PickTimer et RoundWithBots : le chrono ne démarre qu'après le choix de la catégorie, et le bot choisit ses cartes sans ouvrir le menu.
2. À la souris : survoler une carte la sélectionne, cliquer la valide.
3. En ligne, avec un joueur qui n'a pas StatLoader mais a les mêmes autres mods.

La main complétée quand une catégorie est trop petite n'est testée que hors du jeu.

### Publication

1. Créer un compte Thunderstore et choisir un nom d'équipe : il fera partie de l'adresse du mod.
2. Importer `dist/StatPicker-1.0.0.zip` dans un profil et vérifier qu'il se charge.
3. Publier ce zip sur Thunderstore, dans la communauté ROUNDS.
4. Dans le README, remplacer « pas encore sur Thunderstore » par le lien du mod.
5. Si possible, remplacer l'illustration du README par une vraie capture.
