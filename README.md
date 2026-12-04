# 🏴‍☠️ Catch the Treasure

**Jeu mobile en format vertical, développé avec Unity 6 (C#).**
Tu incarnes un pirate qui pille un navire ennemi. Tu dois prendre la clé, récupérer le trésor, puis t'enfuir par la passerelle avant la fin du temps, sans te faire attraper par les gardes.

👉 **[Télécharger l'APK Android](../../releases/latest)**

---

## Gameplay

- **Joystick flottant** : pose ton doigt n'importe où sur l'écran et glisse pour te déplacer.
- **La clé** ouvre la porte qui bloque la sortie.
- **Le trésor** doit être rapporté jusqu'à la passerelle verte.
- **La potion** donne un boost de vitesse pendant 5 secondes.
- **Deux types de gardes** :
  - les gardes de patrouille font des allers-retours ;
  - les gardes poursuivants dorment jusqu'à ce qu'ils te voient, puis te traquent en contournant les murs.
- **3 niveaux**, avec une note de 1 à 3 pièces selon le temps restant. La progression est sauvegardée.

## Points techniques

| Sujet | Implémentation |
|---|---|
| Niveaux | Décrits en texte (`#` mur, `K` clé, `T` trésor…), puis construits à l'exécution |
| Collisions | Sur grille, séparées par axe, avec glissement le long des murs et aide aux angles dans les couloirs |
| IA des gardes | Détection par portée + ligne de vue, poursuite par champ de distance (BFS) recalculé quand le joueur change de case |
| Entrées | Compatibles avec le nouvel Input System et l'ancien Input Manager (tactile, souris, clavier) |
| Interface | uGUI construite en code, prise en compte de la *safe area* (encoche) |
| Feedback | Tremblement de caméra, flash, rebonds, vibration au game over |
| Outils | Menu éditeur pour générer la scène et produire le build Windows en un clic |

Aucun asset graphique : les sprites sont générés en code. Ça permet de prototyper vite, et ils sont faciles à remplacer.

## Origine du projet

C'est le remake mobile de mon projet C++/SFML de 1re année ([Projet_Encap](https://github.com/Okapi-14/Projet_Encap)). J'ai repris les mécaniques d'origine (carte en texte, ennemi poursuivant, ennemi de patrouille, clé, potion) et j'ai ajouté le trésor, le chrono, la sortie et un pathfinding pour les gardes.

## Ouvrir le projet

1. Ouvre le dossier avec **Unity 6000.3.21f1** (modèle Universal 2D).
2. Menu **Catch The Treasure → 1. Créer la scène de jeu**.
3. Mets la vue Game en résolution portrait (par ex. 1080x1920) et clique sur **Play**. Au clavier : ZQSD ou les flèches.
4. Pour un build Windows : **Catch The Treasure → 3. Créer le .exe Windows**. Pour Android : *Build Profiles → Android*.

## Structure

```
Assets/
├── Scripts/
│   ├── GameManager.cs       états du jeu, construction du niveau, chrono, caméra
│   ├── GridMap.cs           collisions, ligne de vue, pathfinding (BFS)
│   ├── Levels.cs            les niveaux en texte
│   ├── PlayerController.cs
│   ├── Enemy.cs / PatrolEnemy.cs / ChaserEnemy.cs
│   ├── Pickup.cs            clé, trésor, potion
│   ├── Hud.cs               interface
│   ├── TouchInput.cs        joystick flottant et clavier
│   └── SpriteFactory.cs     sprites générés et palette
└── Editor/
    └── CatchTheTreasureSetup.cs   menu de création de scène / build
```

---

Antoine Cossardeaux, étudiant en programmation de jeux vidéo (Gaming Campus)
