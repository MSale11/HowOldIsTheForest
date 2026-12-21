# Technische Architektur

## Übersicht

"How old is the forest" basiert auf Unity 6 mit URP (Universal Render Pipeline) und verwendet Unity Netcode for GameObjects für das Multiplayer-System.

## Projektstruktur

```
unity/
├── Assets/
│   ├── _Project/
│   │   ├── Scripts/
│   │   │   ├── Core/
│   │   │   │   ├── GameManager.cs
│   │   │   │   ├── SaveSystem.cs
│   │   │   │   └── SceneController.cs
│   │   │   ├── Player/
│   │   │   │   ├── PlayerController.cs
│   │   │   │   ├── PlayerInteraction.cs
│   │   │   │   ├── PlayerInventory.cs
│   │   │   │   └── PlayerNetwork.cs
│   │   │   ├── Trees/
│   │   │   │   ├── TreeData.cs
│   │   │   │   ├── TreeGrowth.cs
│   │   │   │   ├── TreeCutting.cs
│   │   │   │   ├── TreeSpecies.cs
│   │   │   │   └── AnnualRings.cs
│   │   │   ├── Tools/
│   │   │   │   ├── ToolBase.cs
│   │   │   │   ├── NailScissors.cs
│   │   │   │   ├── HandSaw.cs
│   │   │   │   ├── Axe.cs
│   │   │   │   ├── Chainsaw.cs
│   │   │   │   └── Harvester.cs
│   │   │   ├── Economy/
│   │   │   │   ├── MarketSystem.cs
│   │   │   │   ├── TradingSystem.cs
│   │   │   │   └── CurrencyManager.cs
│   │   │   ├── Multiplayer/
│   │   │   │   ├── NetworkManager.cs
│   │   │   │   ├── WorldStateSync.cs
│   │   │   │   ├── PlayerSync.cs
│   │   │   │   └── ChatSystem.cs
│   │   │   ├── World/
│   │   │   │   ├── WorldGenerator.cs
│   │   │   │   ├── ZoneManager.cs
│   │   │   │   ├── WeatherSystem.cs
│   │   │   │   └── DayNightCycle.cs
│   │   │   ├── Health/
│   │   │   │   ├── ForestHealth.cs
│   │   │   │   ├── EcosystemMonitor.cs
│   │   │   │   └── Reforestation.cs
│   │   │   ├── Underground/
│   │   │   │   ├── CaveGenerator.cs
│   │   │   │   ├── FossilSystem.cs
│   │   │   │   └── ResearchStation.cs
│   │   │   └── UI/
│   │   │       ├── HUDController.cs
│   │   │       ├── InventoryUI.cs
│   │   │       ├── MapSystem.cs
│   │   │       ├── KnowledgeDB.cs
│   │   │       └── RingCountingMinigame.cs
│   │   ├── Prefabs/
│   │   │   ├── Trees/
│   │   │   ├── Tools/
│   │   │   ├── Buildings/
│   │   │   ├── Player/
│   │   │   └── Environment/
│   │   ├── Scenes/
│   │   │   ├── MainMenu.unity
│   │   │   ├── World.unity
│   │   │   ├── Underground.unity
│   │   │   └── Loading.unity
│   │   ├── ScriptableObjects/
│   │   │   ├── TreeSpecies/
│   │   │   ├── Tools/
│   │   │   ├── Items/
│   │   │   └── Fossils/
│   │   └── Art/
│   │       ├── Models/
│   │       ├── Textures/
│   │       ├── Materials/
│   │       └── Audio/
│   └── Plugins/
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
└── ProjectSettings/
    ├── ProjectVersion.txt
    ├── TagManager.asset
    └── InputManager.asset
```

## Key Systems

### 1. TreeSystem
Verwaltet alle Bäume in der Welt:
- **TreeData:** ScriptableObject mit Baumarten-Informationen
- **TreeGrowth:** Wachstums-Simulation über Zeit
- **TreeCutting:** Fälle-Mechanik mit Werkzeugen
- **AnnualRings:** Jahresringe-Generierung und Zähl-Minispiel

### 2. PlayerController
First-Person Controller mit:
- Bewegung (WASD, Sprint, Crouch)
- Interaktion (E-Taste)
- Werkzeug-Wechsel (Mausrad, 1-5 Tasten)
- Inventar-Verwaltung

### 3. NetworkManager
Multiplayer mit Unity Netcode:
- **Host/Client Modell**
- **WorldStateSync:** Synchronisation von Baumzuständen
- **PlayerSync:** Spieler-Positionen und Aktionen
- **ChatSystem:** Text- und Voice-Chat

### 4. EconomySystem
- **MarketSystem:** Dynamische Preise basierend auf Angebot/Nachfrage
- **TradingSystem:** Spieler-zu-Spieler Handel
- **CurrencyManager:** Geld und Wissenspunkte verwalten

### 5. ForestHealth
- **EcosystemMonitor:** Überwacht Baumdichte, Artenvielfalt, Altersstruktur
- **Reforestation:** Pflanz-Mechanik für abgeholzte Flächen

## Dependencies

```json
{
  "dependencies": {
    "com.unity.render-pipelines.urp": "17.0.0",
    "com.unity.netcode.gameobjects": "1.9.0",
    "com.unity.terrain-tools": "5.1.0",
    "com.unity.inputsystem": "1.7.0",
    "com.unity.cinemachine": "2.10.0"
  }
}
```

## Nächste Schritte

1. Unity 6 LTS installieren
2. Projekt erstellen mit URP Template
3. Packages importieren
4. Ordnerstruktur anlegen
5. Erste Scripts implementieren (PlayerController, TreeData)
