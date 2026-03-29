# 🌲 SmurfGame — La Forêt Magique
##  Structure du projet

```
SmurfGame_Solution/
├── SmurfControlLibrary/    ← UserControl Smurf (sprites directionnels)
│   └── images/             ← smurf_bas/haut/gauche/droite.png (fond transparent)
├── SmurfGame/              ← Modèle + BDD + GameManager
│   ├── Data/               ← SmurfGameDbContext.cs
│   ├── Model/              ← Creature, Smurf, Bug, Spider, BzzFly, Item...
│   └── Services/           ← GameManager.cs
└── TesterSmurfGame/        ← Application WinForms principale
    ├── images/             ← Tous les sprites du jeu
    ├── sounds/             ← Effets sonores (optionnels)
    ├── Form1.cs            ← Dashboard (Ajouter entités)
    ├── Form2.cs            ← Vue base de données
    ├── GameGridForm.cs     ← 🎮 JEU PRINCIPAL (style Pac-Man)
    └── LeaderboardForm.cs  ← Tableau des scores
```

## Instructions de lancement

1. Ouvrir `SmurfGame_Solution.sln` dans **Visual Studio 2022**
2. Vérifier que **SQL Server LocalDB** est installé
3. Lancer le projet `TesterSmurfGame` (bouton ▶)
4. Cliquer **"Démarrer une Partie"** dans l'onglet Jeu
5. Cliquer **"🎮 Jouer !"**

## 🕹️ Contrôles

| Touche | Action |
|--------|--------|
| ← → ↑ ↓ | Déplacer le Smurf dans les couloirs |

## Règles du jeu

- **Collecter** les items (Berry, RedPotion, BluePotion) dans les couloirs
- **Éviter** les Spiders et BzzFlies (perte de HP au contact)
- **Atteindre** l'étoile ⭐ (haut-droit) pour terminer le niveau
- 5 niveaux progressifs avec difficulté croissante
- HP = 0 → Game Over
