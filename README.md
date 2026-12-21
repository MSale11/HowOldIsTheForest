# How Old Is The Forest

Ein 3D Multiplayer Waldsimulations-Spiel, in dem Spieler einen Urwald erforschen, das Alter der Bäume durch Jahresringe bestimmen und nachhaltig wirtschaften müssen.

## 🎮 Game Concept

**"How old is the forest"** ist ein kooperatives 3D-Multiplayer-Spiel mit folgenden Kernmechaniken:

- 🌲 **Erkunden** – Durchstreife einen prozedural generierten Urwald
- 🪓 **Fällen** – Von der Nagelschere bis zum Harvester, schalte bessere Werkzeuge frei
- 🔢 **Jahresringe zählen** – Bestimme das Alter der Bäume und sammle Wissenspunkte
- 💰 **Handeln** – Verkaufe Holz am dynamischen Marktplatz
- 🌱 **Aufforsten** – Halte die Waldgesundheit aufrecht durch nachhaltige Bewirtschaftung
- 🦴 **Forschen** – Entdecke Fossilien im unterirdischen Höhlensystem

Siehe [GDD.md](GDD.md) für das vollständige Game Design Document.

## 🛠️ Tech Stack

- **Engine:** Unity 6 (URP)
- **Networking:** Unity Netcode for GameObjects
- **Zielplattform:** PC (Windows/Mac/Linux)
- **Spieler:** 1-8 Spieler Co-op

## 📁 Projektstruktur

```
HowOldIsTheForest/
├── GDD.md                          # Game Design Document
├── README.md                       # Dieses File
├── .gitignore                      # Unity Gitignore
├── docs/                           # Weitere Dokumentation
│   ├── technical-architecture.md
│   └── game-systems.md
└── unity/                          # Unity Projekt (folgt)
    ├── Assets/
    ├── Packages/
    └── ProjectSettings/
```

## 🗺️ Roadmap

### Phase 1: Prototyp
- [ ] Unity Projekt Setup
- [ ] First-Person Controller
- [ ] Basic Baum-Interaktion (Fällen)
- [ ] Jahresringe Minispiel

### Phase 2: Core Systems
- [ ] TreeSystem (Wachstum, Alter)
- [ ] Inventory & Werkzeug-Progression
- [ ] Economy & Marktplatz

### Phase 3: Multiplayer
- [ ] Netcode Integration
- [ ] Spieler-Synchronisation
- [ ] Geteilte Welt

### Phase 4: Content
- [ ] Baumarten & Werkzeuge
- [ ] Untergrund & Fossilien
- [ ] Gebäude & Verarbeitung

## 📄 Lizenz

Dieses Projekt ist derzeit in Entwicklung. Alle Rechte vorbehalten.

## 🤝 Mitwirken

Das Projekt befindet sich in der frühen Konzeptphase. Feedback und Ideen sind willkommen!

---

*Erstellt mit ❤️ für die Wald-Forschung*
