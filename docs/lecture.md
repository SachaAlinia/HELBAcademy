# Suivre une séance dans le code

**Point de départ** · Ouvrir [Program.cs](../HeroAcademy.Presentation/Program.cs). Il crée une seule [Academy](../HeroAcademy.BusinessLogic/Academy.cs). Le menu la transmet aux autres fenêtres. Ses services utilisent le même [DataStore](../HeroAcademy.DataAccess/DataStore.cs), qui associe les quatre dépôts à leurs fichiers.

## Du clic sur Save à trainings.json

1. **Lire la fiche.** [`TrainingsForm.SaveCurrent`](../HeroAcademy.Presentation/TrainingsForm.cs#L227) construit un [Training](../HeroAcademy.Models/Training.cs). Il contient trois identifiants, un jour, deux heures, un état et un motif. Si le mentor change de nom, son identifiant reste le même.
2. **Choisir l’opération.** Avec `_currentId == 0`, la fenêtre appelle [`TrainingService.Schedule`](../HeroAcademy.BusinessLogic/TrainingService.cs#L41). Pour une séance existante, elle appelle `Update` avec son identifiant.
3. **Vérifier la proposition.** [`TrainingRules.Validate`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L10) rassemble les erreurs indépendantes. S’il en reste, `BusinessRuleException.ThrowIfAny` interrompt l’opération. [Messages.Run](../HeroAcademy.Presentation/Messages.cs) affiche les motifs et la fiche reste ouverte.
4. **Enregistrer.** Pour un ajout, [TrainingRepository](../HeroAcademy.DataAccess/TrainingRepository.cs) appelle [`JsonRepository.AddEntity`](../HeroAcademy.DataAccess/JsonRepository.cs#L93). Le dépôt choisit le plus grand identifiant présent augmenté de 1. [SafeFile](../HeroAcademy.DataAccess/SafeFile.cs) écrit un fichier temporaire avant de remplacer l’original.
5. **Actualiser.** La fenêtre recharge la grille et resélectionne la séance. [TrainingView](../HeroAcademy.BusinessLogic/TrainingView.cs) reprend les données de `Training` et ajoute les noms à afficher. Quand la fenêtre se ferme, [`MainForm.OpenWindow`](../HeroAcademy.Presentation/MainForm.cs#L39) actualise le prestige du menu.

**Pour voir ce trajet dans Visual Studio**, poser des points d’arrêt avec **F9** sur la création de `session` dans `SaveCurrent`, sur `CheckTime` dans `Validate` et sur `Write(items)` dans `AddEntity`. Lancer avec **F5**. Une saisie refusée ne doit jamais atteindre le troisième point.

## Retrouver les règles

| Règle | Où regarder | Décision |
| --- | --- | --- |
| R1 | [`TrainingRules.CheckTime`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L49) et [`Timetable.IsValidRange`](../HeroAcademy.BusinessLogic/Timetable.cs#L26) | Du lundi au vendredi, entre 8 h et 18 h, par demi-heures. Le début précède la fin. |
| R2 et R3 | [`TrainingRules.CheckConflicts`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L77) et [`Timetable.Overlap`](../HeroAcademy.BusinessLogic/Timetable.cs#L43) | Le même jour, deux créneaux se chevauchent si `start1 < end2 && start2 < end1`. On teste le lieu puis le mentor avec deux `if` pour signaler les deux conflits éventuels. |
| R4 et R5 | [`TrainingRules.CheckVenue`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L112) | La capacité doit couvrir tous les apprentis et le type doit correspondre. Le [filtre des lieux libres](../HeroAcademy.BusinessLogic/VenueAvailabilityService.cs) réutilise ces deux conditions. |
| R6 et R7 | [`TrainingRules.CheckWeeklyHours`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L126) | Ajouter la durée proposée aux heures déjà planifiées du mentor et de la discipline. Atteindre exactement le plafond est autorisé. |
| R8 | [MentorService](../HeroAcademy.BusinessLogic/MentorService.cs), [DisciplineService](../HeroAcademy.BusinessLogic/DisciplineService.cs), [VenueService](../HeroAcademy.BusinessLogic/VenueService.cs) | Chaque `Validate` retire les espaces aux extrémités du nom. `CatalogRules.SameName` compare sans tenir compte des majuscules. |
| R9 | [`CatalogRules.CheckUnused`](../HeroAcademy.BusinessLogic/CatalogRules.cs#L18) | Même annulée, une séance conserve ses trois références et empêche la suppression des éléments concernés. |
| R10 | [`TrainingService.Cancel`](../HeroAcademy.BusinessLogic/TrainingService.cs#L88), `Reactivate` et `Delete` | L’annulation exige un motif, libère le créneau et verrouille la fiche. La réactivation revérifie le planning. Seule une séance annulée peut être supprimée. |
| R11 | [`TrainingRules.CheckClass`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L154) | Le mentor et la discipline doivent appartenir à la même classe, y compris à la réactivation. |

**Pourquoi une modification ne crée-t-elle pas de conflit avec elle-même ?** `Update` fournit son identifiant à [`TrainingRules.OtherPlannedSessions`](../HeroAcademy.BusinessLogic/TrainingRules.cs#L61) via `Validate`. Cette méthode écarte l’ancienne version et les séances annulées. La même liste sert aux conflits et aux heures. Remplacer 2 h par 1 h 30 dans une semaine de 8 h donne donc 7 h 30.

## Démonstration sur les données initiales

Partir d’une copie fraîche du projet. Dans **Training sessions**, choisir **New training session**, laisser **Only available compatible venues** décoché et sélectionner **Monday**. Cliquer sur **Save** à chaque essai.

| Discipline · mentor · lieu | Horaire | Ce qu’on peut expliquer |
| --- | --- | --- |
| Ancient runes · Morgane · Star Tower | 11 h – 11 h 30 | R3 seule. La tour est libre. Morgane donne déjà *Fireballs* à l’Arcane Library. |
| Blessings · Thorvald · Dawn Sanctuary | 10 h – 10 h 30 | R2 seule. Elwen occupe encore le sanctuaire. |
| Même séance avec Thorvald | 10 h 30 – 11 h | Acceptée. Une séance peut commencer exactement quand l’autre se termine. |

Cliquer à nouveau sur **Save** sans changer le créneau. Fermer la fenêtre pour voir le prestige passer de **950 à 955**. Rouvrir la liste, sélectionner la séance ajoutée, saisir un motif dans **Reason** puis cliquer sur **Cancel session**. La ligne reste visible. **Delete** et la confirmation retirent cette seule séance de démonstration. Au retour au menu, le prestige est de nouveau **950**.

Les exemples sont vérifiés dans [SeedDataTests](../HeroAcademy.Tests/SeedDataTests.cs). Cette commande les rejoue sur des copies temporaires depuis la racine du dépôt.

```sh
dotnet test HeroAcademy.Tests --filter FullyQualifiedName~SeedDataTests
```

## Trois autres questions de défense

**Comment le calendrier place-t-il une carte ?** Dans [WeekCalendar](../HeroAcademy.Presentation/Controls/WeekCalendar.cs), `DrawDay` reçoit les séances triées. `FindLane` prend le premier couloir dont la fin est antérieure ou égale au début de la séance. `CardBounds` calcule la position horizontale selon le jour et le couloir. À 10 h 30, `SlotOf` donne 150 ÷ 30 = 5 lignes depuis 8 h. Une séance de 2 h occupe quatre lignes. Lors d’un déplacement, [`WeekCalendar.GetDropTarget`](../HeroAcademy.Presentation/Controls/WeekCalendar.Mouse.cs#L118) fait le calcul inverse. [`TrainingService.Move`](../HeroAcademy.BusinessLogic/TrainingService.cs#L77) conserve la durée et passe par `Update`.

**Que se passe-t-il si le JSON est abîmé ?** [`JsonRepository.ReadFile`](../HeroAcademy.DataAccess/JsonRepository.cs#L55) crée un tableau vide `[]` si le fichier manque. Si un fichier existe, [JsonFormat](../HeroAcademy.DataAccess/JsonFormat.cs) contrôle sa structure, ses champs et ses identifiants. Une erreur de contenu déclenche une `InvalidDataException` avec le chemin du fichier. Le fichier est conservé. Au démarrage, `Program.Main` affiche le message et le menu ne s’ouvre pas. Voir [PersistenceTests](../HeroAcademy.Tests/PersistenceTests.cs).

**Comment passer à une base de données ?** Conserver les opérations `GetAll`, `GetById`, `Add`, `Update` et `Delete` des dépôts. Dans `DataAccess`, remplacer leur accès JSON par des requêtes, adapter la création des dépôts dans `DataStore` et tester la persistance. Les fenêtres continuent d’appeler les mêmes services. L’import et l’export CSV gardent leur rôle.

## Autres repères utiles

- **Guilde** · [`DashboardService.GetSnapshot`](../HeroAcademy.BusinessLogic/DashboardService.cs#L26) ignore les 4 séances annulées. Les 26 autres totalisent 45 h. Les objectifs *Rested mentors* et *Thriving academy* donnent 2 × 250 points. Le total est donc 45 × 10 + 500 = **950**. Une demi-heure de plus vaut 5 points si les objectifs restent identiques.
- **Import et export** · [TrainingImport](../HeroAcademy.BusinessLogic/TrainingImport.cs) appelle `Schedule` pour chaque ligne. [ExportService](../HeroAcademy.BusinessLogic/ExportService.cs) prépare les séances planifiées de chaque mentor. [CsvFile](../HeroAcademy.DataAccess/CsvFile.cs) écrit les feuilles pour Excel. Le [CSV d’exemple](import-example.csv) ajoute le même créneau que la démonstration. Un second ajout sur ce créneau provoque un conflit.
- **Concepteur et événements** · `partial` répartit une classe entre plusieurs fichiers. Dans [TrainingsForm.Designer.cs](../HeroAcademy.Presentation/TrainingsForm.Designer.cs), `btnSave.Click += SaveClicked` relie le bouton au code de la fenêtre. `_loading` évite de traiter les événements de sélection en cascade pendant le remplissage.
- **Appels C#** · Dans `Messages.Run(SaveCurrent)`, `Action` permet de transmettre une méthode à exécuter. `Mentor?` indique qu’un mentor peut manquer. `0.5m` est un nombre de type `decimal`. `using` libère une ressource comme un lecteur de fichier ou un pinceau à la fin du bloc.
- **Stockage** · `typeof(List<Mentor>)` précise au lecteur JSON le type à construire. `IList` permet de parcourir les quatre types de listes de la même façon. Un `HashSet<int>` mémorise les identifiants déjà rencontrés. `lock` évite que deux écritures via le même dépôt choisissent simultanément le même identifiant.

**Exercice de modification en direct** · Dans une copie de travail, faire passer le seuil de *Thriving academy* de 25 à 27 séances dans `DashboardService.AddAchievements` et adapter son texte. Prédire le nouveau prestige des données initiales avant de lancer les tests. À 26 séances, le haut fait disparaît et le score descend à **700**. Rétablir les deux valeurs initiales et vérifier que tous les tests passent.
