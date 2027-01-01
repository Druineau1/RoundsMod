# StatPicker : spécification

Mod QoL pour ROUNDS. Avant chaque carte, le joueur choisit une catégorie de stat et la pioche est filtrée en conséquence.

## Décisions

| Sujet | Décision | Pourquoi |
|---|---|---|
| Appartenance | Une carte est dans une catégorie dès qu'elle touche à la stat, en bonus ou en malus | Choix du joueur |
| Exception | « Munitions et rechargement » : bonus uniquement | 45 cartes sur 81 n'y étaient que pour un petit malus de rechargement (profil v.1) |
| Catégories | Dégâts, PV et survie, Cadence, Munitions et rechargement, Projectiles, Blocage, Mobilité, Effets spéciaux, plus « Toutes » | Choix rapide, catégories assez fournies |
| Stats proposées | 3 à 6 au hasard parmi celles qui ont des cartes, plus « Toutes » ; nouveau tirage à chaque pioche ; réglable et désactivable | Varier les pioches |
| Effets spéciaux | Cartes sans aucune stat reconnue | Elles restent accessibles |
| Détection | Valeurs réelles de la carte + lignes de stats affichées ; la description est ignorée | La description provoque trop d'erreurs |
| Erreurs de classement | Fichier de corrections, prioritaire sur la détection | Corriger sans recompiler |
| Pas assez de cartes | Compléter avec des cartes normales ; nombre affiché, catégorie vide grisée | Jamais de carte vide |
| Rareté | Probabilités du jeu conservées dans la catégorie | Équilibre |
| Moment | Avant chaque carte, curseur sur la dernière catégorie | S'adapter à chaque pioche |
| Pioches spéciales d'autres mods | Ni menu, ni filtre | Ne pas casser l'effet de ces cartes |
| Menu | Petites cartes en arc, une couleur et une icône par catégorie : gauche/droite, saut pour valider, ou souris | Mêmes touches que les cartes, manette comprise |
| Temps | Illimité ; le chrono de PickTimer démarre après le choix | Laisser réfléchir le joueur |
| Multijoueur | Mod local, facultatif pour chacun | Aucun message réseau requis chez les autres |
| Langue | Anglais par défaut, français en option | Publication prévue |
| Diffusion | Import local, puis Thunderstore une fois stable | Trouver les conflits avant les autres |

## Loadout (prévu pour la 1.2.0)

Un loadout est un build sauvegardé, présenté comme une carte au nom stylisé et réutilisable dans une autre partie.

| Sujet | Décision | Pourquoi |
|---|---|---|
| Contenu | Toutes les cartes du joueur au moment de la sauvegarde ; une carte prise 3 fois compte 3 fois | Retrouver le build exact |
| Sauvegarde | Entrée « Sauvegarder » dans le menu de pioche, sans consommer la pioche ; une carte prise à la toute dernière pioche ne peut donc pas être sauvegardée | Choix du joueur |
| Utilisation | À chaque pioche, une stat ou n'importe quel loadout ; on peut en changer à chaque fois | S'adapter à chaque pioche |
| Effet | Main tirée des cartes restantes du loadout, le joueur en prend une | Pas plus de cartes que les autres |
| Cartes restantes | Chaque loadout a son propre compte, remis au complet à chaque partie ; seule une carte prise dans le loadout est décomptée | Alterner entre loadouts et stats |
| Rareté | Ignorée : même chance pour chaque carte restante, et toutes affichées si elles tiennent dans la main | Le but est de récupérer les cartes du loadout |
| Main trop courte | Compléter avec des cartes normales, tirées selon les probabilités du jeu | Jamais de carte vide |
| Carte indisponible | Mod absent, carte désactivée ou interdite : ignorée pour la partie, gardée dans le loadout | Ne pas abîmer la sauvegarde |
| Nom | Un mot fusionné, une syllabe courte par stat du top 3, dans l'ordre (ex. « Dravoxum ») ; numéro ajouté si le nom existe déjà | Court, stylisé, sans traduction |
| Top 3 | Plus fortes hausses par rapport à un joueur sans carte ; barème pour les stats qui partent de 0 | Comparer des stats différentes |
| Affichage | « Loadout » et « Sauvegarder » toujours proposés en plus des stats tirées au hasard ; grisés sans loadout ou sans carte | Toujours accessibles |
| Choix du loadout | Une deuxième main, dernier utilisé en premier, avec des pages | Nombre illimité |
| Suppression | Dans les options du mod, avec confirmation | Pas d'erreur pendant une pioche |
| En ligne | Autorisé, désactivable par chacun, avantage signalé dans le README | Le mod reste local et facultatif |

À vérifier avant de coder le reste :

- **Tirage** (vérifié dans le code, à confirmer en jeu) : choisir nous-mêmes, sans rareté, autant de cartes du loadout que de places dans la main, puis ne laisser passer qu'elles dans le filtre actuel. Une main ne contient jamais deux fois la même carte, donc toutes sortent, avec ou sans PickPhaseImprovements. Une carte présente 3 fois dans le loadout n'apparaît qu'une fois par main.
- **Réseau** : confirmer que les autres joueurs n'ont pas besoin du mod.
- **Mesure des stats** (codée, à confirmer en jeu) : les valeurs de départ viennent des méthodes `ResetStats` du jeu. Pour les stats qui partent de 0, comptent comme « deux fois mieux » : 4 rebonds, 50 % de vol de vie, 10 PV/s de régénération. Voir [PlayerGains.cs](../src/StatPicker/PlayerGains.cs).
- **Sauvegarde** : un fichier texte par loadout dans `BepInEx/config/StatPicker/loadouts`.

## Contraintes techniques

- **Jeu** : Unity 2018.4.34, BepInEx 5, Harmony.
- **Pioche** : `CardChoice.StartPick` → `Pick` → `ReplaceCards` → `SpawnUniqueCard`. Elle tourne sur le PC du joueur qui choisit ; les cartes sont ensuite synchronisées par Photon.
- **Filtre** : `ModdingUtils.Utils.Cards.instance.AddCardValidationFunction`. Respecté par CardChoiceSpawnUniqueCardPatch et PickPhaseImprovements. Cette règle sert aussi hors de la pioche : elle ne doit filtrer que pendant la nôtre.
- **PickNCards** : rappelle `CardChoice.DoPick` pour chaque choix supplémentaire (20 cartes affichées maximum).
- **PickPhaseImprovements** : remplace `ReplaceCards` et tire toute la main d'un coup. Si le tirage est trop petit, il pose des cartes vides : c'est là qu'il faut compléter. Un même `StartPick` peut enchaîner plusieurs choix (`picks` > 1). Les pioches spéciales passent par `ActiveCondition` et `ActiveLimitedDraw`.
- **PickTimer** : démarre sur le hook `PlayerPickStart`. À la fin du chrono, il prend une carte au hasard et plante si aucune carte n'est affichée.
- **UnboundLib** : `Unbound.RegisterClientSideMod` exclut le mod de la comparaison entre joueurs.
- **Images du menu** : dessinées dans [sprites.html](../assets/sprites.html), à exporter en PNG transparent de 1152 × 668 vers `src/StatPicker/sprites.png` (capture d'un navigateur sans interface).
- **Libellés** : non normalisés entre mods (« damage », « dmg », « atkspd »…), d'où [StatLabels.cs](../src/StatPicker/StatLabels.cs).
- **Limite connue** : une carte qui ne modifie ses stats que dans son code, sans les afficher, n'est pas détectable. Utiliser le fichier de corrections.

## Étapes

- [x] **1. Mod minimal.** Fini quand le journal BepInEx affiche « StatPicker … loaded » sans erreur.
- [x] **2. Classement.** Fini quand `cards.tsv` est généré et relu.
- [ ] **3. Filtre.** Fini quand une catégorie ne donne que ses cartes, et qu'une main trop grande est complétée. *Filtre validé en jeu (0.2.1, v.1) ; complément testé hors du jeu seulement.*
- [ ] **4. Menu et PickTimer.** Fini quand le menu marche au clavier, à la manette et à la souris, et que le chrono démarre après le choix. *Touches validées (0.2.1, v.1), menu en cartes affiché sans erreur (0.3.0, v.1) ; plusieurs choix par manche validés (0.3.1, v.1) ; restent la souris et PickTimer.*
- [ ] **5. Tests en jeu.** Profil v.1, petit profil avec PickTimer et bots, puis en ligne avec un joueur sans le mod.
- [x] **6. Paquet.** Zip importé dans le manager ; publication seulement après accord. *1.0.0 prête, non publiée.*
