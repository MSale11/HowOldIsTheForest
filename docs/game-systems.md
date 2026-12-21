# Game Systems Dokumentation

## 1. TreeSystem

### Baumdatenmodell

Jeder Baum im Spiel wird durch ein `TreeData` ScriptableObject definiert:

```csharp
[CreateAssetMenu(fileName = "NewTreeSpecies", menuName = "Forest/Tree Species")]
public class TreeSpecies : ScriptableObject {
    public string speciesName;
    public int minAge;
    public int maxAge;
    public float growthRate;        // cm pro Jahr
    public float maxHeight;         // Meter
    public float woodValue;         // Basis-Wert pro m³
    public GameObject prefab;
    public Color ringColor;
    public AnimationCurve growthCurve;
}
```

### Wachstums-Simulation

Bäume wachsen über die Spielzeit:
- **Echtzeit-Wachstum:** 1 Spieltag = 1 Jahr
- **Wachstumsraten:** Abhängig von Baumart, Bodenqualität, Licht
- **Altersklassen:** Steckling (1-3), Jungbaum (3-10), Mittelalt (10-50), Alt (50-200), Uralt (200+)

### Fälle-Mechanik

| Werkzeug | Max. Alter | Geschwindigkeit | Effizienz |
|----------|-----------|-----------------|-----------|
| Nagelschere | 3 Jahre | Sehr langsam | 100% |
| Handsäge | 10 Jahre | Langsam | 100% |
| Axt | 50 Jahre | Mittel | 80% (Verlust) |
| Motorsäge | 200 Jahre | Schnell | 95% |
| Harvester | 500+ Jahre | Sehr schnell | 100% + Auto-Transport |

### Jahresringe Minispiel

Nach dem Fällen öffnet sich die Stammanalyse:

1. **Querschnitt anzeigen** – Procedural generierte Textur mit Jahresringen
2. **Ringe markieren** – Spieler klickt auf jeden sichtbaren Ring
3. **Genauigkeits-Check** – System vergleicht mit tatsächlichem Alter
4. **Belohnung:**
   - 100% Genauigkeit: +200 WP, +10% Holzwert
   - 80-99%: +100 WP
   - 50-79%: +50 WP
   - <50%: +10 WP

## 2. ForestHealth System

### Gesundheits-Faktoren

```
Waldgesundheit = (
    Baumdichte * 0.3 +
    Artenvielfalt * 0.25 +
    Altersstruktur * 0.25 +
    Bodenqualität * 0.1 +
    Wasserversorgung * 0.1
) * 100
```

### Konsequenzen

| Gesundheit | Effekt |
|------------|--------|
| 90-100% | Optimales Wachstum, +20% WP |
| 70-89% | Normales Wachstum |
| 50-69% | -25% Wachstumsrate |
| 25-49% | -50% Wachstum, keine neuen Stecklinge |
| 0-24% | Kritisch! Ökosystem kollabiert droht |
| 0% | Game Over |

### Aufforstung

Spieler können Setzlinge pflanzen:
- **Kosten:** 10€ pro Setzling
- **Wachstum:** Abhängig von Bodenqualität und Art
- **Bonus:** +5% Waldgesundheit pro gepflanzter Baum (bis Maximum)

## 3. Economy System

### Ressourcen

| Ressource | Symbol | Verwendung |
|-----------|--------|------------|
| Geld | 💰 | Werkzeuge, Gebäude, Setzlinge |
| Wissenspunkte | 📚 | Fähigkeiten, Rezepte, Werkzeug-Freischaltungen |
| Holz | 🪵 | Verkauf, Verarbeitung |
| Harz | 🟡 | Spezialrezepte, Medizin |
| Fossilien | 🦴 | Forschung, Museum |

### Marktplatz

Dynamische Preise basierend auf:
- **Angebot:** Wie viel Holz wurde heute verkauft?
- **Nachfrage:** Zufällige Events (Sturm → mehr Nachfrage nach Holz)
- **Qualität:** Besseres Holz = besserer Preis
- **Spieler-Handel:** Direkter Handel zwischen Spielern

### Preis-Formel

```
FinalerPreis = BasisPreis * QualitätsMultiplier * MarktMultiplier * TagesEventMultiplier

QualitätsMultiplier: 0.5 (schlecht) bis 2.0 (perfekt)
MarktMultiplier: 0.7 (Überschuss) bis 1.5 (Mangel)
TagesEventMultiplier: 0.8 bis 2.0 (Events)
```

## 4. Wissens-System

### Wissenskategorien

| Kategorie | Freischaltung | Bonus |
|-----------|--------------|-------|
| Dendrochronologie | 100 WP | +10% WP bei Ringzählung |
| Botanik | 250 WP | +15% Holzwert |
| Ökologie | 500 WP | +10% Wachstumsrate |
| Paläontologie | 1.000 WP | Fossilien identifizieren |
| Forstwirtschaft | 2.500 WP | +20% Aufforstungs-Effizienz |
| Urwald-Forschung | 10.000 WP | Urwaldriesen fällen |

### Wissensdatenbank

Spieler schalten Einträge frei durch:
- Jahresringe zählen
- Baumarten bestimmen
- Fossilien finden
- Experimente durchführen

## 5. Multiplayer System

### Session-Typen

| Typ | Spieler | Beschreibung |
|-----|---------|--------------|
| Solo | 1 | Friedensmodus |
| Co-op | 2-4 | Gemeinsame Welt |
| Team | 4-8 | Rollen + Wettbewerb |

### Rollen (Team-Modus)

| Rolle | Ability | Cooldown |
|-------|---------|----------|
| Förster | Sofort-Wachstum für Setzlinge | 5 min |
| Holzfäller | Doppelter Holzertrag | 3 min |
| Forscher | Doppelte WP | 5 min |
| Händler | +30% Verkaufspreis | 10 min |

### Synchronisation

- **Server-Autorität:** Server verwaltet Weltzustand
- **Client-Prediction:** Spieler-Bewegung wird vorhergesagt
- **Interpolation:** Andere Spieler werden interpoliert
- **Persistierung:** Weltzustand wird gespeichert

## 6. Untergrund & Fossilien

### Höhlengenerierung

- **Prozedural:** Perlin-Noise basierte Höhlensysteme
- **3 Ebenen:** Flach (0-10m), Mittel (10-50m), Tief (50m+)
- **Eingänge:** Versteckt unter alten Bäumen oder Felsformationen

### Fossilien-Typen

| Fossil | Tiefe | Seltenheit | Wert | WP |
|--------|-------|------------|------|-----|
| Blattabdruck | Flach | Häufig | 50€ | 100 |
| versteinerter Stamm | Mittel | Ungewöhnlich | 500€ | 500 |
| Ammonit | Mittel | Selten | 1.000€ | 1.000 |
| Dinosaurier-Knochen | Tief | Sehr selten | 5.000€ | 2.000 |
| Bernstein mit Insekt | Tief | Legendär | 10.000€ | 5.000 |

### Forschungsstation

Ausbaubar mit Fossilien und Geld:
- **Level 1:** Fossilien analysieren (+WP)
- **Level 2:** Museum bauen (Passives Einkommen)
- **Level 3:** Neue Werkzeuge erforschen
- **Level 4:** Urwald-Technologie freischalten
