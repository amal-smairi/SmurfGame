# SmurfForestFinal — 3 Projets en 1 Solution

## Structure de la Solution

```
SmurfForestFinal.sln
│
├── SmurfGameBD/                ← Projet 1 : Bibliothèque EF Core (SQL Server)
│   ├── Model/                  ← Entités exactes du dossier étudiant
│   │   ├── Creature.cs         ← Classe abstraite de base
│   │   ├── Smurf.cs
│   │   ├── Bug.cs              ← Classe abstraite Bug
│   │   ├── Spider.cs           ← Hérite de Bug
│   │   ├── BzzFly.cs           ← Hérite de Bug
│   │   ├── Item.cs             ← Classe abstraite Item
│   │   ├── Berry.cs            ← Hérite de Item
│   │   ├── RedPotion.cs        ← Hérite de Item
│   │   └── BluePotion.cs       ← Hérite de Item
│   ├── Data/
│   │   └── SmurfGameDbContext.cs  ← TPH Creatures + TPH Items, SQL Server LocalDB
│   ├── Migrations/               ← Migrations EF Core (existantes)
│   └── Services/
│       └── GameManagercs.cs    ← CRUD complet + logique items conforme PDF
│
├── SmurfForestGame/            ← Projet 2 : Jeu WinForms (SQLite pour scores)
│   ├── Controls/               ← UserControls style MarioControl
│   │   ├── SmurfUc.cs          ← 4 directions PNG + fallback dessiné
│   │   ├── BugUc.cs            ← Spider/BzzFly PNG + fallback
│   │   └── ItemUc.cs           ← Berry/Potions/Salsepareille PNG + fallback
│   ├── ViewModels/ (MVVM)
│   │   ├── BaseViewModel.cs
│   │   ├── RelayCommand.cs
│   │   ├── CharacterSelectViewModel.cs
│   │   ├── GameViewModel.cs    ← Logique labyrinthe, ennemis, collisions
│   │   └── LeaderboardViewModel.cs
│   ├── Forms/
│   │   ├── MainMenuForm.cs
│   │   ├── CharacterSelectForm.cs
│   │   ├── GameForm.cs
│   │   ├── GameResultDialog.cs
│   │   └── LeaderboardForm.cs
│   ├── Models/                 ← Modèles propres au jeu (indépendants SmurfGameBD)
│   ├── Data/                   ← EF Core SQLite (scores uniquement)
│   └── Resources/              ← Images PNG (sprites smurf, bugs, items, décor)
│
└── SmurfDashboard/             ← Projet 3 : Dashboard WinForms de gestion BD
    ├── Forms/
    │   ├── FormGestion.cs      ← Form1 : 5 onglets (Smurf/Spider/BzzFly/Items/Jeu)
    │   └── FormVueBD.cs        ← Form2 : vue lecture seule des 3 tables
    └── Program.cs
```

---

## Démarrage

### Prérequis
- Visual Studio 2022, .NET 8 SDK, SQL Server LocalDB (inclus VS)

### Étapes
1. Ouvrir `SmurfForestFinal.sln`
2. **Configurer SmurfGameBD en projet de démarrage** pour lancer Update-Database
3. Package Manager Console → sélectionner `SmurfGameBD` :
   ```
   Update-Database
   ```
4. **Configurer SmurfDashboard** comme startup → `Ctrl+F5` pour la gestion BD
5. **Configurer SmurfForestGame** comme startup → `Ctrl+F5` pour le jeu

---

## Logique des Items (conforme PDF)

| Item       | Effet                                               |
|------------|-----------------------------------------------------|
| Berry      | Soigne **la créature qui marche dessus** (+PV)      |
| RedPotion  | Même effet que Berry MAIS amplifiée. **UNIQUEMENT sur les Smurfs** (faite par le Grand Schtroumpf) |
| BluePotion | Soigne **TOUTES les créatures** (Smurfs + Bugs)     |

---

## Corrections apportées

- **Font GDI+** : toutes les `new Font()` dans des blocs `using()` → aucune fuite de handle
- **Images** : chargement sécurisé avec `File.Exists()` + `try/catch` → jamais d'exception si image absente
- **Items** : gérés dans SmurfDashboard (FormGestion onglet Items), **pas** dans le jeu
- **3 projets** : SmurfGameBD (lib) + SmurfForestGame (jeu) + SmurfDashboard (gestion BD)

---

## Contrôles du jeu
- Flèches ↑↓←→ ou ZQSD pour déplacer le Schtroumpf
- Atteindre la Salsepareille (✦) = Victoire
- HP = 0 = Game Over
