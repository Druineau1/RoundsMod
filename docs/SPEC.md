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
