# HELBAcademy

Application C# et Windows Forms pour organiser une semaine à l’Académie des héros. On gère les mentors, les disciplines et les lieux, puis on planifie les séances et on exporte les horaires.

[Parcours du code et démonstration](docs/lecture.md) · [Schémas et règles R1 à R11](docs/academie.md)

![Carte du projet](docs/academie.svg)

## Lancer et tester

Sous Windows avec le SDK .NET 10, exécuter ces commandes à la racine du projet.

```sh
dotnet run --project HeroAcademy.Presentation
dotnet test HeroAcademy.Tests
```

Dans Visual Studio 2026, installer la charge de travail **Développement Desktop .NET**, ouvrir `HeroAcademy.sln` et choisir `HeroAcademy.Presentation` comme projet de démarrage. Compiler avec **Ctrl+Maj+B** pour charger les contrôles personnalisés puis lancer avec **F5**. Sur un fichier `…Form.cs`, **Maj+F7** ouvre le concepteur et **F7** affiche le code.

Au premier lancement, les quatre JSON contiennent 8 mentors, 10 disciplines, 8 lieux et 30 séances dont 4 annulées. Le menu affiche 950 points de prestige. L’application modifie les copies du dossier `Data` placé à côté de l’exécutable. Les tests xUnit utilisent leurs propres dossiers temporaires.

## Bonus de la section 16

- **Training sessions** vérifie que le mentor et la discipline ont la même classe (R11). **Only available compatible venues** filtre les lieux par type, capacité et disponibilité.
- **Weekly calendar** permet de déplacer une séance en conservant sa durée. Les règles sont revérifiées au dépôt. **Échap** annule le geste.
- **Master of the Sanctuary** récompense 10 heures de disciplines de Clerc. Avec les données initiales, passer le plafond de *Blessings* à 4 heures puis ajouter une séance le lundi de 10 h 30 à 12 h avec Thorvald au *Dawn Sanctuary*.
- **Import CSV** lit le [modèle fourni](docs/import-example.csv) en UTF-8. Garder l’en-tête, les identifiants, les jours en anglais et les heures au format `HH:mm`. La virgule et le point-virgule sont acceptés. Chaque ligne valide est enregistrée immédiatement. Le rapport indique les numéros et motifs des refus.
- Chaque classe a son propre son de planification. Les tuiles réagissent au survol et au clavier si les animations de menu Windows sont activées.

**Preview roadmaps** affiche le planning d’un mentor. **Export roadmaps** produit un CSV pour Excel par mentor, même sans séance, et demande confirmation avant de remplacer un export existant. Ces feuilles de route utilisent un format distinct du fichier d’import.

## Difficultés rencontrées

Une séance modifiée risquait de se bloquer elle-même et de compter deux fois dans les totaux. Le service exclut son identifiant avant les contrôles. Pour garder les séances simultanées lisibles dans le calendrier, le dessin attribue à chaque carte le premier couloir libre, puis partage la largeur du jour entre les couloirs.
