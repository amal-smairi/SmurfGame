# 🍄 SmurfGame Enhanced v2.0

## Structure de la solution (3 projets)

```
SmurfGame_Solution/
├── SmurfGame/              # Bibliothèque : Modèles, BDD, Services
│   ├── Model/              # Smurf (avec SmurfType), Bug, Item, ScoreRecord...
│   ├── Data/               # SmurfGameDbContext (SQL Server LocalDB)
│   └── Services/           # GameManager (stats par type, AutoInitializeGame)
│
├── SmurfControlLibrary/    # Bibliothèque : Contrôle UserControl Smurf
│   └── SmurfUc.cs          # Sprite directionnel, support SmurfType
│
└── TesterSmurfGame/        # Application principale WinForms
    ├── Program.cs           → Lance MainMenuForm
    ├── MainMenuForm.cs      → Forêt animée (étoiles, nuages, arbres)
    ├── CharacterSelectForm.cs → Cartes cliquables avec images + stats
    ├── GameGridForm.cs      → Jeu style Pac-Man, sprites par type
    ├── GameResultDialog.cs  → Victoire (bordure or) / Défaite (rouge)
    ├── LeaderboardForm.cs   → Classement avec type Smurf + durée
    └── Form2.cs             → Dashboard Admin (DataGridView)
```

## 🚀 Flux de jeu (automatique — aucun formulaire à remplir)

1. **MainMenuForm** — Forêt animée → **Jouer / Classement / Quitter**
2. **CharacterSelectForm** — Choisir parmi 4 Smurfs, entrer son nom → **Jouer ↗**
3. **GameGridForm** — Labyrinthe Pac-Man, 5 niveaux
4. **GameResultDialog** — Victoire 🏆 ou Défaite 💀 avec scores
5. Retour au **MainMenuForm**

## 👥 Types de Smurf avec stats différentes

| Smurf           | HP  | Vitesse | Spécialité                |
|-----------------|-----|---------|---------------------------|
| 💪 Costaud       | 200 | Lent    | −50% dégâts reçus         |
| 🤓 À Lunettes   | 100 | Rapide  | Timer 60ms (vs 100ms)     |
| 🌸 Schtroumpfette| 120 | Moyen   | Berry ×1.5 HP             |
| 🔮 Grand Schtroumpf | 150 | Moyen | Blue Potion ×2 HP       |

## 💾 Base de données

- SQL Server LocalDB → `SmurfGameDB`
- `SmurfType` sur Smurf et ScoreRecord
- `DureeSecondes` enregistré dans les scores
- Créée automatiquement au lancement

## ⚙️ Prérequis

- .NET 8 SDK (Windows)
- SQL Server LocalDB (installé avec Visual Studio)
- Visual Studio 2022 recommandé

## 🏗️ Compilation

```
dotnet build SmurfGame_Solution.sln
dotnet run --project TesterSmurfGame/TesterSmurfGame.csproj
```
