# Contributing to How Old Is The Forest

Vielen Dank für dein Interesse an diesem Projekt! 🌲

## Entwicklungsumgebung einrichten

### Voraussetzungen

- **Unity 6.0 LTS** (6000.0.23f1 oder höher)
- **Git**
- **IDE:** Rider, Visual Studio oder VS Code mit Unity Support

### Setup

1. Repository klonen:
   ```bash
   git clone https://github.com/MSale11/HowOldIsTheForest.git
   ```

2. Unity Hub öffnen und "Open" wählen

3. Den Ordner `unity/` aus dem Repository auswählen

4. Unity importiert das Projekt automatisch mit allen Packages

## Projektstruktur

```
unity/Assets/_Project/
├── Scripts/          # C# Scripts nach System gruppiert
├── Prefabs/          # Wiederverwendbare GameObjects
├── Scenes/           # Unity Szenen
├── ScriptableObjects/# Daten-Assets (Baumarten, Werkzeuge, etc.)
└── Art/              # Models, Textures, Audio
```

## Coding Conventions

- **Namespaces:** `HowOldIsTheForest.<System>` (z.B. `HowOldIsTheForest.Trees`)
- **Klassen:** PascalCase
- **Variablen:** camelCase
- **Konstanten:** UPPER_CASE
- **Dateien:** Eine Klasse pro Datei, Dateiname = Klassenname

## Branch Strategy

- `main` – Stabler Stand
- `vibe/*` – Feature-Branches für AI-Assisted Development
- `feature/*` – Manuelle Feature-Branches

## Commit Messages

```
<type>: <beschreibung>

Types:
- feat: Neues Feature
- fix: Bugfix
- docs: Dokumentation
- refactor: Code-Refactoring
- test: Tests
- chore: Build/Tools
```

## Aktueller Stand

Das Projekt befindet sich in der **Konzeptphase**. Das GDD ist vollständig, die Grundstruktur steht.

Nächste Schritte:
1. Unity Projekt in Unity öffnen
2. Erste Szene erstellen
3. Player Controller testen
4. Baum-Prefab erstellen

Bei Fragen: Issue erstellen oder Pull Request öffnen!
