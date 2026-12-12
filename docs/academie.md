# Académie des héros · carte du projet

```mermaid
flowchart TB
  M["F1 · Mentors<br/>Classe, niveau et endurance"]:::catalog
  D["F2 · Disciplines<br/>Apprentis, lieu requis et heures prévues"]:::catalog
  L["F3 · Lieux<br/>Type, capacité et occupation"]:::catalog
  M & D & L --> T["F4 · Planifier un entraînement<br/>Un mentor + une discipline + un lieu + un créneau"]:::core
  T --> V{"Créneau et ressources<br/>valides ?"}:::gate
  V -->|Non| E["Afficher toutes les erreurs<br/>Corriger la fiche"]:::warn
  E --> T
  V -->|Oui| P["Entraînement planifié"]:::active
  P -->|Annuler avec motif| A["Entraînement annulé"]:::muted
  A -->|Réactiver| V
  A -->|Supprimer| X["Retiré du planning"]:::muted
  P & A --> C["F5 · Calendrier<br/>Filtres, couloirs simultanés, détail au survol"]:::output
  P --> G["F6 · Guilde<br/>Prestige, hauts faits, jauges, disciplines à compléter"]:::output
  P --> F["F7 · Feuilles de route<br/>Un CSV par mentor"]:::output
  classDef catalog fill:#e1ebff,stroke:#5075ab,color:#192e50
  classDef core fill:#332946,stroke:#d6b052,color:#fff3cd
  classDef gate fill:#fff0bd,stroke:#b0832c,color:#4f3815
  classDef active fill:#d3efdf,stroke:#378261,color:#153e2e
  classDef warn fill:#ffe5dd,stroke:#b26253,color:#672f25
  classDef muted fill:#eceaf0,stroke:#81788d,color:#383340
  classDef output fill:#eae0fa,stroke:#846aa4,color:#38234d
```

## Où vivent les décisions ?

```mermaid
flowchart LR
  UI["Presentation<br/>Fenêtres WinForms"] --> B["BusinessLogic<br/>Academy, services, Timetable"]
  TEST["Tests<br/>xUnit"] --> B
  B --> DA["DataAccess<br/>DataStore et dépôts"]
  UI & B & DA --> MOD["Models<br/>Entity, modèles et énumérations"]
  DA <--> FILE["4 JSON + import et export CSV"]
```

| Règles | Décision du service |
|---|---|
| R1 · Horaire | Lundi à vendredi, 08 h–18 h, par demi-heure. Le début précède la fin. |
| R2–R3 · Disponibilité | Même jour et même lieu ou mentor : conflit si chaque début précède la fin de l’autre. Deux séances contiguës sont permises. |
| R4–R5 · Lieu | Prévoir une place par apprenti et le type de lieu demandé. |
| R6–R7 · Semaine | Respecter l’endurance du mentor et le volume prévu pour la discipline. La limite exacte est autorisée. Une modification exclut l’ancienne séance du calcul. |
| R8–R9 · Catalogue | Nom unique par catalogue, sans distinction de casse. Une référence, même annulée, empêche la suppression. |
| R10 · Cycle de vie | Annuler libère le créneau et les heures. La fiche annulée est verrouillée. Réactiver revérifie les règles. Seule une séance annulée est supprimable. |
| R11 · Classe | Le mentor et la discipline doivent appartenir à la même classe. |

## Ce que le joueur voit

- **Catalogues et fiches** — recherche au clavier, filtres par type de lieu, sélection conservée après enregistrement. Le mentor porte un médaillon de classe et de niveau. Les jauges montrent heures utilisées et disponibles.
- **Planning** — noms lisibles, tri jour puis heure, filtre par mentor. Le calendrier montre toute l’académie ou un mentor, un lieu, une discipline. Les séances annulées sont facultatives et grisées. La fiche peut filtrer les lieux compatibles et libres. Le glisser-déposer conserve la durée et revérifie les règles.
- **Guilde** — prestige = 10 × heures planifiées + 250 × hauts faits obtenus. Les cinq objectifs sont de remplir toutes les disciplines, maintenir chaque mentor à 80 % d’endurance ou moins, utiliser chaque lieu, planifier au moins 25 séances et atteindre 10 heures de disciplines de Clerc. La fatigue passe à l’orange à 60 %, au rouge à 85 %. L’occupation se mesure sur 50 h.
- **Import** — un CSV de séances, avec un rapport des refus par numéro de ligne. Voir le [modèle](import-example.csv).
- **Export** — un CSV par mentor, avec jour, début, fin, discipline et lieu. Séparateur point-virgule et UTF-8 avec BOM pour Excel.
- **Menu et ambiance** — sept tuiles animées, prestige, sons par classe, musique commutable, effets de clic et de réussite, fanfare lorsque le prestige augmente. Thème sombre et doré, contrôles GDI+ et couleurs de classe.

## Du modèle à la remise

1. **Modèles et JSON** — quatre entités héritent de Entity. Enums lisibles, heures en decimal et TimeOnly. Créer les fichiers absents, préserver les fichiers invalides, écrire dans un fichier temporaire puis remplacer. Identifiant = maximum + 1.
2. **Services** — une instance Academy partagée par les fenêtres. BusinessRuleException rassemble les erreurs numérotées. Les dépôts assurent les accès disque.
3. **Fiches** — fenêtres liste + fiche sous le concepteur Visual Studio, DataGridView en lecture seule, ComboBox et NumericUpDown. Le code et les textes de l’application sont en anglais.
4. **Planification** — développer les entraînements, le calendrier simple et les feuilles de route.
5. **Vérification** — tableau de guilde et au moins 15 tests xUnit, notamment les bornes, conflits, annulations, réactivations, JSON abîmé et prestige initial.
6. **Finition et défense** — calendrier dessiné, tuiles, médaillons, jauges, cartes et son. Remettre la solution sans bin/obj, un README et des données fictives (8 mentors, 10 disciplines, 8 lieux, 30 séances au minimum, dont plusieurs annulées).

**Barème sur 20** — architecture 5, règles 4, fonctionnalités et interface 4, JSON 3, design et son 2, tests 2. Jusqu’à 2 points de bonus (ex. compatibilité de classe R11 ou filtre de lieux libres).
