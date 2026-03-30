# 🍄 La Forêt Magique — Smurf Forest Game

Jeu style Pac-Man en C# WinForms, architecture **MVVM**, Entity Framework Core (SQLite).

---

## 📋 Prérequis

- Visual Studio 2022 (ou VS Code + .NET CLI)
- .NET 6 SDK (ou supérieur)
- Windows (WinForms)

---

## 🚀 Lancer le projet

### Via Visual Studio
1. Ouvrir `SmurfForestGame.csproj`
2. `Ctrl+F5` → Lancer sans débogage

### Via terminal
```bash
cd SmurfForestGame
dotnet run
```

La base de données SQLite (`smurfgame.db`) est créée automatiquement au 1er lancement.

---

## 🎮 Contrôles

| Action      | Touches          |
|-------------|------------------|
| Haut        | ↑ ou Z / W       |
| Bas         | ↓ ou S           |
| Gauche      | ← ou Q / A       |
| Droite      | → ou D           |

---

## 🏆 Règles du jeu

| Élément         | Effet                            | Points   |
|-----------------|----------------------------------|----------|
| 🍃 Baie (Berry)  | +15 HP                           | +10      |
| 🔴 Potion rouge  | +40 HP (Schtroumpfs seulement)   | +30      |
| 🔵 Potion bleue  | +20 HP à TOUTES les créatures    | +20      |
| ✦ Salsepareille  | **VICTOIRE !**                   | +500     |
| 🕷 Spider        | -15 HP (marche lente aléatoire)  | -5       |
| 🦟 BzzFly        | -25 HP (vous pourchasse !)       | -5       |

**Pour gagner :** Atteindre la case ✦ (Salsepareille) en bas à droite du labyrinthe.  
**Pour perdre :** Tomber à 0 HP.

---

## 🏗 Architecture MVVM

```
SmurfForestGame/
├── Models/               ← Entités EF Core (Smurf, Bug, Spider, BzzFly, Item, Score)
│   ├── Creature.cs       ← Classe abstraite de base
│   ├── Smurf.cs
│   ├── Bug.cs            ← Spider & BzzFly (héritage TPH)
│   ├── Item.cs           ← Berry, RedPotion, BluePotion, Salsepareille
│   ├── Score.cs
│   └── Enums.cs
│
├── Data/                 ← EF Core Code First
│   ├── ForestGameContext.cs
│   └── GameRepository.cs
│
├── Migrations/           ← Migration initiale EF Core
│
├── ViewModels/           ← MVVM : logique sans UI
│   ├── BaseViewModel.cs
│   ├── RelayCommand.cs
│   ├── CharacterSelectViewModel.cs
│   ├── GameViewModel.cs  ← IA des ennemis, collisions, score
│   └── LeaderboardViewModel.cs
│
├── Controls/             ← UserControls (inspiré MarioUc)
│   ├── SmurfUc.cs        ← Schtroumpf animé dessiné en GDI+
│   ├── BugUc.cs          ← Spider / BzzFly animé
│   └── ItemUc.cs         ← Berry / Potion / Salsepareille
│
├── Forms/                ← Vues WinForms
│   ├── MainMenuForm.cs
│   ├── CharacterSelectForm.cs
│   ├── GameForm.cs
│   ├── GameResultDialog.cs
│   └── LeaderboardForm.cs
│
└── Program.cs
```

---

## 🎨 Design Patterns utilisés

- **MVVM** : séparation View / ViewModel / Model, `INotifyPropertyChanged`, `RelayCommand`
- **Strategy** : `Item.Apply()` polymorphique (chaque potion/baie applique son effet)
- **Template Method** : `Creature` (base abstraite), `Bug` (Spider/BzzFly)
- **Repository** : `GameRepository` encapsule tous les accès EF Core
- **Observer** : événements `BoardChanged`, `OnGameOver`, `OnGameWon`

---

## 📊 Base de données (EF Core Code First)

Table `Scores` :
- `PlayerName`, `SmurfType`, `Points`, `BerriesEaten`, `PotionsUsed`, `Won`, `DurationSeconds`, `PlayedAt`

Migration automatique via `context.Database.EnsureCreated()` au démarrage.
