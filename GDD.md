# How old is the forest
## Game Design Document (GDD) v0.1

---

## 1. High Concept

**Genre:** 3D Multiplayer Exploration & Resource Management Simulation
**Perspektive:** First-Person / Third-Person (umschaltbar)
**Zielgruppe:** Spieler ab 12 Jahren, Strategie- und Simulationsfans
**Spieleranzahl:** 1-8 Spieler (Co-op Multiplayer)
**Engine:** Unity 6 (URP)

### Elevator Pitch
"How old is the forest" ist ein kooperatives 3D-Multiplayer-Spiel, in dem Spieler einen uralten Urwald erforschen, durch das Fällen von Bäumen und Zählen von Jahresringen das Alter des Waldes herausfinden, Holz verkaufen, Wissen sammeln und gleichzeitig die Gesundheit des Ökosystems aufrechterhalten müssen.

---

## 2. Vision & Design Pillars

### 2.1 Design Pillars

| Pillar | Beschreibung |
|--------|--------------|
| **Exploration & Discovery** | Der Wald ist ein lebendiges, prozedural generiertes Ökosystem. Jeder Baum erzählt eine Geschichte durch seine Jahresringe. |
| **Progression through Knowledge** | Fortschritt entsteht durch Wissen (Jahresringe zählen, Baumarten bestimmen, Fossilien finden), nicht nur durch Ressourcen. |
| **Sustainable Resource Management** | Der Wald ist eine erneuerbare Ressource – aber nur, wenn man ihn pflegt. Abgeholzte Flächen müssen aufgeforstet werden. |
| **Cooperative Multiplayer** | Spieler arbeiten zusammen, tauschen Wissen aus und mengel die Waldbewirtschaftung gemeinsam. |

### 2.2 Inspirationen
- **"How they build the pyramids"** – Physikbasierte Interaktion, Werkzeugprogression
- **"Moonsweeper"** – Relaxed Exploration, prozedurale Welten
- **"Firewatch"** – First-Person Exploration, narrative Tiefe
- **"Dwarf Fortress"** – Tiefe Simulationssysteme

---

## 3. Core Gameplay Loop

```
┌─────────────────────────────────────────────────────────────┐
│                    CORE LOOP                                │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│   ┌──────────┐    ┌──────────┐    ┌──────────┐            │
│   │ ERKUNDEN │───▶│  FÄLLEN  │───▶│  ANALY-  │            │
│   │          │    │          │    │  SIEREN  │            │
│   └──────────┘    └──────────┘    └──────────┘            │
│        │                               │                    │
│        │                               ▼                    │
│        │                        ┌──────────┐               │
│        │                        │ WISSEN & │               │
│        │                        │  GELD    │               │
│        │                        └──────────┘               │
│        │                               │                    │
│        ▼                               ▼                    │
│   ┌──────────┐                  ┌──────────┐               │
│   │  PFLANZEN │◀─────────────────│  AUSBAU  │               │
│   │          │                  │          │               │
│   └──────────┘                  └──────────┘               │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

### 3.1 Detaillierter Loop

1. **Erkunden** – Spieler durchstreifen den Wald, identifizieren Baumarten, finden besondere Bäume (Urwaldriesen, Fossilienstellen)
2. **Fällen** – Mit المناسبة Werkzeug Bäume fällen (von Nagelschere bis Harvester)
3. **Analysieren** – Jahresringe zählen → Alter bestimmen → Wissenspunkte sammeln
4. **Verkaufen** – Holz am Markt verkaufen → Geld verdienen
5. **Ausbauen** – Bessere Werkzeuge, Fahrzeuge, Gebäude freischalten
6. **Pflanzen** – Abgeholzte Flächen aufforsten → Waldgesundheit erhalten
7. **Forschen** – Unterirdische Fossilien finden → Zusätzliches Wissen

---

## 4. Progression System

### 4.1 Werkzeug-Progression

| Stufe | Werkzeug | Baumalter | Freischaltung | Beschreibung |
|-------|----------|-----------|---------------|--------------|
| 0 | **Nagelschere** | 1-3 Jahre | Start | Kleine Stecklinge schneiden |
| 1 | **Handsäge** | 3-10 Jahre | 100 WP | Junge Bäume fällen |
| 2 | **Axt** | 10-50 Jahre | 500 WP + 200€ | Mittelalte Bäume |
| 3 | **Motorsäge** | 50-200 Jahre | 2.000 WP + 2.000€ | Alte Bäume |
| 4 | **Harvester** | 200-500 Jahre | 10.000 WP + 20.000€ | Sehr alte Bäume, effizient |
| 5 | **Urwald-Gerät** | 500+ Jahre | 50.000 WP + Quest | Legendäre Urwaldriesen |

*WP = Wissenspunkte*

### 4.2 Wissens-Kategorien

| Kategorie | Beschreibung | Bonus |
|-----------|--------------|-------|
| **Dendrochronologie** | Jahresringe zählen und interpretieren | +Alter-Genauigkeit |
| **Botanik** | Baumarten bestimmen | +Holz-Wert |
| **Ökologie** | Waldgesundheit verstehen | +Wachstumsrate |
| **Paläontologie** | Fossilien finden und analysieren | +Forschungs-Punkte |
| **Forstwirtschaft** | Nachhaltige Bewirtschaftung | +Ertrag |

### 4.3 Waldgesundheit

```
Waldgesundheit (0-100%)
├── Baumdichte        (Wie viele Bäume pro Bereich?)
├── Artenvielfalt     (Wie viele verschiedene Arten?)
├── Altersstruktur    (Gibt es alle Altersklassen?)
├── Bodenqualität     (Wurde der Boden geschont?)
└── Wasserversorgung  (Sind Wasserquellen intakt?)
```

**Konsequenzen bei niedriger Gesundheit:**
- < 75%: Reduziertes Baumwachstum
- < 50%: Keine neuen Stecklinge spawnen
- < 25%: Spielwarnung, Ökosystem kollabiert droht
- 0%: Game Over (Wald stirbt)

---

## 5. Multiplayer Design

### 5.1 Session-Struktur

| Typ | Spieler | Dauer | Beschreibung |
|-----|---------|-------|--------------|
| **Solo** | 1 | ∞ | Friedensmodus, kein Zeitdruck |
| **Co-op** | 2-4 | 2-4 Std | Gemeinsame Welt, geteilte Ressourcen |
| **Team** | 4-8 | 4+ Std | Rollenverteilung, Wettbewerb um Ziel |

### 5.2 Rollen (optional für Team-Modus)

| Rolle | Fokus | Ability |
|-------|-------|---------|
| **Förster** | Pflanzen, Pflege | Schnelleres Wachstum |
| **Holzfäller** | Fälle, Transport | Mehr Holz pro Baum |
| **Forscher** | Analyse, Fossilien | Doppelte Wissenspunkte |
| **Händler** | Verkauf, Einkauf | Bessere Preise |

### 5.3 geteilte Systeme

- **Gemeinsame Waldgesundheit** – Alle beeinflussen denselben Wald
- **Geteiltes Lager** – Ressourcen werden gemeinsam verwaltet
- **Wissensdatenbank** – Entdeckungen werden für alle freigeschaltet
- **Marktplatz** – Dynamische Preise basierend auf Angebot/Nachfrage
- **Chat & Pings** – Kommunikation im Spiel

### 5.4 Networking (Technisch)

- **Netcode:** Unity Netcode for GameObjects (offiziell)
- **Hosting:** Dedizierter Server oder Player-Host
- **Synchronisation:** Baumzustände, Inventare, Waldgesundheit
- **Persistence:** Weltzustand wird auf Server gespeichert

---

## 6. Welt & Leveldesign

### 6.1 Weltstruktur

```
┌─────────────────────────────────────────┐
│           SPIELWELT (5x5 km)            │
├─────────────────────────────────────────┤
│                                         │
│   ┌─────────┐  ┌─────────┐  ┌────────┐ │
│   │  Licht- │  │  Mittel-│  │ Urwald │ │
│   │  wald   │  │  wald   │  │  Kern  │ │
│   │ (Jung)  │  │(Mittel) │  │ (Alt)  │ │
│   └─────────┘  └─────────┘  └────────┘ │
│                                         │
│   ┌─────────────────────────────────┐   │
│   │      Untergrund / Höhlen        │   │
│   │      (Fossilien, Erze)          │   │
│   └─────────────────────────────────┘   │
│                                         │
│   ┌─────────┐  ┌─────────┐              │
│   │  Säge-  │  │  Markt  │              │
│   │  werk   │  │  platz  │              │
│   └─────────┘  └─────────┘              │
│                                         │
└─────────────────────────────────────────┘
```

### 6.2 Zonen

| Zone | Baumalter | Besonderheit | Gefahr |
|------|-----------|--------------|--------|
| **Lightwald (Rand)** | 1-50 Jahre | Tutoring-Area, viele Stecklinge | Keine |
| **Mittelwald** | 50-200 Jahre | Gute Holzquelle, erste Herausforderungen | Stürzende Bäume |
| **Urwaldkern** | 200-1000+ Jahre | Urwaldriesen, beste Qualität | Schwere Ausrüstung nötig |
| **Untergrund** | - | Fossilien, Mineralien, Höhlen | Eingestürzte Tunnel |
| **Siedlung** | - | Sägewerk, Markt, Lager | Keine |

### 6.3 Prozedurale Generierung

- **Baumverteilung:** Perlin-Noise für natürliche Cluster
- **Baumarten:** Abhängig von Zone, Höhe, Bodenfeuchte
- **Alter:** Gewichtete Zufallsverteilung pro Zone
- **Besondere Bäume:** Seltene Urwaldriesen mit festen Spawn-Points
- **Fossilien:** Versteckt in Höhlensystemen

---

## 7. Bäume & Jahresringe System

### 7.1 Baumdatenmodell

```csharp
public class TreeData {
    public string Species;           // z.B. "Eiche", "Fichte", "Buche"
    public int Age;                  // Alter in Jahren
    public float Height;             // Höhe in Metern
    public float Diameter;           // Stammduchmesser in cm
    public float WoodQuality;        // 0.0 - 1.0
    public TreeHealth Health;        // Gesund, Krank, Totholz
    public Vector3 Position;
    public bool IsAncient;           // Urwaldriese?
    public FossilData[] Fossils;     // Eingeschlossene Fossilien
}
```

### 7.2 Jahresringe-Analyse Minispiel

Wenn ein Baum gefällt wird, öffnet sich die **Stammanalyse**:

1. **Querschnitt anzeigen** – Detaillierte Textur des Baumstamms
2. **Ringe markieren** – Spieler klickt auf jeden Jahresring
3. **Zählung** – System zählt mit, Spieler muss genau sein
4. **Interpretation** – Breite Ringe = gute Jahre, schmale = Dürre
5. **Belohnung** – Wissenspunkte basierend auf Genauigkeit

```
Beispiel-Baumquerschnitt:

     ╭─────────────────────────╮
    ╱  ○  ○  ○  ○  ○  ○  ○  ○  ╲
   │  ○  ○  ○  ○  ○  ○  ○  ○  ○ │
   │ ○  ○  ○  ○  ○  ○  ○  ○  ○ ○│
   │  ○  ○  ○  ○  ○  ○  ○  ○  ○ │
    ╲  ○  ○  ○  ○  ○  ○  ○  ○  ╱
     ╰─────────────────────────╯
           ↑ Markiere Ringe! ↑

Genauigkeit: 95% → +150 WP
Alter: 247 Jahre
Art: Eiche (Quercus robur)
Holzqualität: Hoch (0.85)
```

### 7.3 Baumarten

| Art | Wachstum | Holzwert | Max Alter | Besonderheit |
|-----|----------|----------|-----------|--------------|
| **Fichte** | Schnell | Mittel | 400 | Häufig, einfach |
| **Kiefer** | Schnell | Niedrig | 300 | Harzllieferant |
| **Buche** | Mittel | Hoch | 500 | Schattenbaum |
| **Eiche** | Langsam | Sehr hoch | 1000+ | Urwaldriese möglich |
| **Tanne** | Mittel | Hoch | 600 | Weihrauch |
| **Mammutbaum** | Sehr langsam | Legendär | 3000+ | Nur im Urwaldkern |

---

## 8. Wirtschaftssystem

### 8.1 Ressourcen

| Ressource | Verwendung |
|-----------|------------|
| **Geld (€)** | Werkzeuge, Fahrzeuge, Gebäude kaufen |
| **Wissenspunkte (WP)** | Fähigkeiten, Rezepte freischalten |
| **Holz** | Verkaufen oder zu Produkten verarbeiten |
| **Harz** | Nebenprodukt, für Spezialrezepte |
| **Fossilien** | Forschung, Museum ausbauen |

### 8.2 Marktplatz

- **Dynamische Preise** – Angebot und Nachfrage beeinflussen Preis
- **Holzqualitäts-Stufen** – Besseres Holz = besserer Preis
- **Tagespreise** – Preise ändern sich täglich
- **Spieler-Handel** – Spieler können untereinander handeln

### 8.3 Verarbeitung

```
Stamm ──▶ Sägewerk ──▶ Bretter ──▶ Möbel ──▶ Verkauf
   │         │          │          │
   │         │          │          └── Hoher Wert
   │         │          └───────────── Mittlerer Wert
   │         └──────────────────────── Niedriger Wert
   └────────────────────────────────── Direktverkauf
```

---

## 9. Untergrund & Fossilien

### 9.1 Höhlensystem

- **Eingänge:** Versteckt im Wald, oft unter alten Bäumen
- **Ebenen:** 3 Tiefenstufen (Flach, Mittel, Tief)
- **Inhalt:** Fossilien, Erze, alte Baumreste (versteinert)

### 9.2 Fossilien-System

| Fossil | Tiefe | Wert | Wissen |
|--------|-------|------|--------|
| **Blattabdruck** | Flach | 50€ | +100 WP (Paläontologie) |
| **Versteinerter Stamm** | Mittel | 500€ | +500 WP |
| **Dinosaurier-Knochen** | Tief | 5.000€ | +2.000 WP |
| **Urzeit-Insekt in Bernstein** | Tief | 10.000€ | +5.000 WP |

### 9.3 Forschungsstation

Spieler können eine Forschungsstation ausbauen:
- Fossilien analysieren
- Museum bauen (Touristen = passives Einkommen)
- Neue Werkzeuge erforschen

---

## 10. Grafik & Audio Direction

### 10.1 Grafikstil

- **Stil:** Stilisierter Realismus (wie "Firewatch" oder "The Long Dark")
- **Perspektive:** First-Person mit sichtbaren Händen/Werkzeugen
- **Beleuchtung:** Dynamisches Tageszeiten-System, Volumenlicht
- **Vegetation:** Unity Terrain System + SpeedTree
- **Wetter:** Regen, Nebel, Schnee (Jahreszeiten)

### 10.2 Audio

- **Ambient:** Vogelgezwitscher, Wind in den Bäumen, Bachrauschen
- **Interaktion:** Sägen, Äxte, fallende Bäume
- **Musik:** Ruhige, atmosphärische Tracks (exploration)
- **Multiplayer:** Spatial Audio für andere Spieler

---

## 11. UI/UX

### 11.1 HUD

```
┌─────────────────────────────────────────────────────────┐
│  🌲 Waldgesundheit: 87%     💰 1.250€    📚 3.450 WP   │
├─────────────────────────────────────────────────────────┤
│                                                         │
│                    [Fadenkreuz]                         │
│                                                         │
│  ┌─────────┐                                           │
│  │ Werkzeug│                                           │
│  │ Motorsäge│                                          │
│  └─────────┘                                           │
│                                                         │
├─────────────────────────────────────────────────────────┤
│  [E] Interact  [Tab] Inventar  [M] Karte  [T] Chat     │
└─────────────────────────────────────────────────────────┘
```

### 11.2Menus

- **Inventar:** Werkzeuge, Ressourcen, Fossilien
- **Karte:** Waldübersicht,.markierte Bäume, Mitspieler
- **Wissensdatenbank:** Baumarten, Entdeckungen, Fortschritte
- **Marktplatz:** Kaufen/Verkaufen
- **Team:** Mitspieler, Rollen, Chat

---

## 12. Technische Architektur

### 12.1 Unity Setup

```
Project: HowOldIsTheForest
├── Assets/
│   ├── _Project/
│   │   ├── Scripts/
│   │   │   ├── Core/           # GameManager, SaveSystem
│   │   │   ├── Player/         # Controller, Interaction
│   │   │   ├── Trees/          # TreeData, Growth, Cutting
│   │   │   ├── Economy/        # Market, Trading
│   │   │   ├── Multiplayer/    # Netcode, Sync
│   │   │   ├── World/          # ProcGen, Zones
│   │   │   └── UI/             # HUD, Menus
│   │   ├── Prefabs/
│   │   │   ├── Trees/
│   │   │   ├── Tools/
│   │   │   ├── Buildings/
│   │   │   └── Player/
│   │   ├── Scenes/
│   │   │   ├── MainMenu
│   │   │   ├── World
│   │   │   └── Underground
│   │   ├── ScriptableObjects/
│   │   │   ├── TreeSpecies/
│   │   │   ├── Tools/
│   │   │   └── Items/
│   │   └── Art/
│   │       ├── Models/
│   │       ├── Textures/
│   │       └── Audio/
│   └── Plugins/
├── Packages/
│   ├── com.unity.netcode.gameobjects
│   ├── com.unity.render-pipelines.urp
│   └── com.unity.terrain-tools
└── ProjectSettings/
```

### 12.2 Key Systems

| System | Beschreibung | Priorität |
|--------|--------------|-----------|
| **TreeSystem** | Wachstum, Fällen, Jahresringe | P0 |
| **PlayerController** | Bewegung, Interaktion | P0 |
| **InventorySystem** | Items, Werkzeuge | P0 |
| **NetworkManager** | Multiplayer Sync | P0 |
| **EconomySystem** | Markt, Handel | P1 |
| **WorldGen** | Prozedurale Generierung | P1 |
| **HealthSystem** | Waldgesundheit | P1 |
| **FossilSystem** | Untergrund, Forschung | P2 |

### 12.3 Multiplayer-Architektur

```
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│   Player 1  │     │   Player 2  │     │   Player N  │
│   (Client)  │     │   (Client)  │     │   (Client)  │
└──────┬──────┘     └──────┬──────┘     └──────┬──────┘
       │                   │                   │
       └───────────────────┼───────────────────┘
                           │
                    ┌──────▼──────┐
                    │   Server    │
                    │  (Host/Ded) │
                    ├─────────────┤
                    │ - WorldState│
                    │ - TreeData  │
                    │ - Economy   │
                    │ - Health    │
                    └─────────────┘
```

---

## 13. Entwicklungsroadmap

### Phase 1: Prototyp (Monat 1-2)
- [ ] Unity Projekt Setup
- [ ] Basic Player Controller (First-Person)
- [ ] Ein Baum prefab mit Fällen-Mechanik
- [ ] Jahresringe Minispiel (Prototype)
- [ ] Basic UI (HUD)

### Phase 2: Core Systems (Monat 3-4)
- [ ] TreeSystem (Wachstum, Altersklassen)
- [ ] Inventory & Werkzeug-Progression
- [ ] Economy (Verkauf, Marktplatz)
- [ ] Weltgenerierung (Basic)

### Phase 3: Multiplayer (Monat 5-6)
- [ ] Netcode Integration
- [ ] Spieler-Synchronisation
- [ ] Geteilte Welt
- [ ] Chat-System

### Phase 4: Content (Monat 7-8)
- [ ] Alle Baumarten
- [ ] Alle Werkzeuge
- [ ] Untergrund & Fossilien
- [ ] Gebäude & Verarbeitung

### Phase 5: Polish (Monat 9-10)
- [ ] Grafik-Polish
- [ ] Audio
- [ ] Balancing
- [ ] Bugfixing

### Phase 6: Release (Monat 11-12)
- [ ] Beta-Test
- [ ] Performance-Optimierung
- [ ] Launch

---

## 14. Offene Fragen / Entscheidungen

1. **Perspektive:** First-Person only oder Third-Person optional?
2. **Zeitdruck:** Gibt es Tageszeiten/Jahreszeiten mit Konsequenzen?
3. **PvP:** Soll es möglichen Konflikt zwischen Spielern geben?
4. **Persistence:** Wie lange bleibt die Welt bestehen? (Session vs. Persistent)
5. **Mobil:** Sind mobile Plattformen geplant?
6. **Monetarisierung:** Premium, F2P, oder Buy-to-Play?

---

## 15. Nächste Schritte

1. **Feedback zu diesem GDD** – Was fehlt, was ändern?
2. **Repository erstellen** – Wo soll das Projekt gehostet werden?
3. **Unity Version festlegen** – Unity 6 LTS empfohlen
4. **Erste Prototyp-Scripts** – Player Controller, Tree Interaction

---

*Document Version: 0.1 | Last Updated: 2024* 
*Autor: Game Design Team*
