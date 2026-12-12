# HELBAcademy

Application de bureau en C# pour gérer et planifier une semaine à l’Académie des héros. Les sept fonctionnalités vont du recrutement des mentors à l’export des feuilles de route pour Excel.

![Carte du projet](docs/academie.svg)

[Schéma détaillé, règles et jalons](docs/academie.md)

## Lancer l’application

Sous Windows, installer le SDK .NET 10 et lancer la commande suivante à la racine du dépôt. Dans Visual Studio, ouvrir `HeroAcademy.sln` avec la charge de travail de développement de bureau .NET et choisir `HeroAcademy.Presentation` comme projet de démarrage.

```sh
dotnet run --project HeroAcademy.Presentation
```

Le jeu fourni comprend 8 mentors, 10 disciplines, 8 lieux et 30 entraînements, dont 4 annulés. Le menu démarre à 950 de prestige. Les modifications sont enregistrées dans les quatre fichiers JSON du dossier `Data` situé à côté de l’exécutable.

## Modifier les écrans dans Visual Studio 2026

Ouvrir `HeroAcademy.sln`, puis compiler la solution (**Ctrl+Maj+B**) pour charger les contrôles personnalisés. Dans l’Explorateur de solutions, développer `HeroAcademy.Presentation` et double-cliquer sur `MainForm.cs` ou un autre fichier `…Form.cs`. **Maj+F7** ouvre le concepteur et **F7** affiche le code. **F5** lance l’application avec le thème et les données.

La tuile **Export roadmaps** ouvre le choix du dossier et génère un CSV par mentor, même pour ceux qui n’ont aucune séance. Le bouton **Preview roadmaps** permet de consulter les séances planifiées d’un mentor avant l’export. Une confirmation protège les exports existants.

## Tester les règles

```sh
dotnet test HeroAcademy.Tests
```

Les tests fonctionnent également sous macOS et Linux avec le SDK .NET 10. Chaque scénario écrit dans un dossier temporaire.

## Points de réalisation

Le périmètre couvre F1 à F7 et R1 à R10. Les exercices de bonus sont facultatifs et cette version suit le périmètre de base.

Deux difficultés structurent le code. Lors d’une modification, le service retire l’ancienne séance des comparaisons de créneaux et des totaux hebdomadaires. Lors du dessin du calendrier, chaque séance prend le premier couloir disponible du jour pour que les cartes simultanées restent visibles.
