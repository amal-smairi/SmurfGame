# 🍄 La Forêt Magique — Smurf Game

## 📖 Description

**La Forêt Magique** est un jeu de grille au tour par tour dans lequel des Schtroumpfs s'aventurent dans une forêt remplie d'ennemis et d'objets magiques pour atteindre le terrain de salsepareille gardé par le Grand Schtroumpf.

Lorsqu'un Schtroumpf entre dans la forêt, des **insectes ennemis** (Bugs) et des **objets** (Items) sont placés aléatoirement sur la grille dans une plage de coordonnées initiales de **−10 à 10**. Les entités peuvent se déplacer au-delà de cette plage au fil de la partie.

---

## 🗂️ Structure du projet

```
SmurfGame/
├── Models/                  # Entités POCO (propriétés uniquement)
│   ├── Creature.cs          # Classe abstraite de base pour toutes les créatures
│   ├── Smurf.cs             # Schtroumpf (hérite de Creature)
│   ├── Bug.cs               # Insecte abstrait (hérite de Creature)
│   ├── Spider.cs            # Araignée (hérite de Bug)
│   ├── BzzFly.cs            # Mouche bourdonnante (hérite de Bug)
│   ├── Item.cs              # Classe abstraite de base pour tous les objets
│   ├── RedPotion.cs         # Potion Rouge (hérite de Item)
│   ├── BluePotion.cs        # Potion Bleue (hérite de Item)
│   └── Berry.cs             # Baie (hérite de Item)
│
├── Data/
│   └── SmurfGameContext.cs  # DbContext avec Fluent API + stratégie TPH
│
├── Services/
│   └── GameManager.cs       # Toute la logique de jeu (déplacement, combats, items…)
│
└── SmurfGame.puml           # Diagramme UML PlantUML
```

---

## ⚙️ Technologies utilisées

| Technologie | Version |
|---|---|
| C# | 10+ |
| .NET | 6+ |
| Entity Framework Core | 7+ |
| SQL Server (LocalDB) | MSSQLLocalDB |

## 🎮 Règles du jeu

### Objets (Items)

| Objet | Effet | Cibles |
|---|---|---|
| 🍓 **Berry** | +`HealAmount` PV | Toutes les créatures |
| 🔴 **Red Potion** | +(`HealAmount` × `Amplifier`) PV | **Schtroumpfs uniquement** |
| 🔵 **Blue Potion** | +`GlobalHealAmount` PV | **Toutes** les créatures simultanément |

### Ennemis (Bugs)

| Ennemi | Spécialité |
|---|---|
| 🕷️ **Spider** | Poison progressif + toile piégeante |
| 🪰 **BzzFly** | Rapide, bourdonnement perturbateur |

### Déroulement d'un tour
1. Le Schtroumpf se déplace vers de nouvelles coordonnées
2. Vérification des items à proximité → application des effets
3. Vérification des bugs à proximité → déclenchement d'un combat
4. Les bugs se déplacent aléatoirement
5. Vérification de fin de partie (tous les Schtroumpfs morts)

---

## 🧩 GameManager — Méthodes principales

```csharp
// Initialisation
gameManager.InitializeGame("Schtroumpf Costaud", bugCount: 3, itemCount: 5);

// Déplacement
gameManager.MoveSmurf(smurfId: 1, newX: 3.0, newY: -2.0);

// Combat
gameManager.Fight(smurf, bug);

// Santé
gameManager.HealCreature(creature, amount: 20);
gameManager.TakeDamage(creature, damage: 15);

// État du jeu
gameManager.DisplayGameState();
gameManager.IsGameOver();

Usage académique uniquement.
