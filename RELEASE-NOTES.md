# Release Notes

## Version 1.1.3

### Behoben
- **Feiertage bleiben erhalten:** Liefert der Feiertagsdienst eine leere oder unvollständige Liste, wurden die gespeicherten Feiertage des Jahres bisher trotzdem gelöscht. Jetzt wird der gespeicherte Stand nur ersetzt, wenn die neue Liste mindestens die neun bundesweiten Feiertage enthält (darunter Neujahr, 1. Mai, 3. Oktober und beide Weihnachtstage).
- **Verständliche Meldung beim Feiertagsabruf:** Ist die Antwort unlesbar (zum Beispiel eine Wartungsseite statt der Feiertagsliste), zeigen die Einstellungen jetzt „Die Feiertage konnten nicht gelesen werden oder sind unvollständig. Der gespeicherte Stand bleibt erhalten.“ statt eines allgemeinen Fehlers.
- **Fester Datenordner:** Der Ordner für Datenbank, Sicherungen und Logs wird nur noch einmal beim Start ermittelt. Ändern sich die Schreibrechte während die App läuft, landen die Dateien nicht mehr in verschiedenen Ordnern.

### Technik
- Tests: 81 bestanden (13 neu für Feiertagsprüfung, Fehlerformat und Datenordner).

## Version 1.1.2

### Behoben
- **Ist-Zeit mit Pausen ohne Kunde:** Eine Pause in der Lücke zwischen zwei Buchungen wurde bisher trotzdem von der Arbeitszeit abgezogen. Jetzt mindert eine Pause die Zeit nur noch, soweit sie in eine Buchung fällt. Beispiel: Buchungen 07:00–12:00 und 12:30–16:00 mit Pause 12:00–12:30 ergeben 8:30 Stunden (vorher 8:00).

### Technik
- Tests: 68 bestanden (2 neu für Pausen in Lücken und Teilüberlappung).

## Version 1.1.1

### Änderungen
- **Pause-Feld entfernt:** Im Formular für Kundenbuchungen gibt es kein Feld „Pause (Minuten)“ mehr. Pausen trägst du im Bereich „Pause (ohne Kunde)“ mit Beginn und Ende ein. Beim Bearbeiten einer Buchung bleibt die vorhandene Pause erhalten.
- **Feiertagsabruf begrenzt:** Die Antwort von date.nager.at wird auf 1 MiB begrenzt. Größere Antworten werden abgelehnt.
- **Logbuch ohne Datenpfad:** Das Startlogbuch enthält keinen Datenordner mehr.
- **Hilfetext angepasst:** Die Anleitung beschreibt die Pausen im neuen Bereich.

### Technik
- Tests: 66 bestanden (3 neu für die Größenbegrenzung).
- Build: `dotnet publish src/Zeiterfassung/Zeiterfassung.csproj -c Release -r win-x64 --self-contained true -o publish-neu`

## Version 1.1.0

### Neu
- **Hilfe-Menü** neben „Einstellungen“ mit Anleitung und Versionsnummer.
- **Monat-Ansicht überarbeitet:** Zusammenfassung in Klartext, Saldo groß dargestellt, Tageszeilen mit Kundenstunden im Hinweis.
- **Abwesenheiten neu geregelt:**
  - Pro Tag ist nur eine Abwesenheit erlaubt.
  - Ausnahme: halber Urlaub und halber Freizeitausgleich am selben Tag.
  - Halber Urlaub und halber Krankentag dürfen mit Arbeitszeit kombiniert werden, Freizeitausgleich ebenfalls.
  - Ganzer Urlaub oder ganzer Krankentag sperrt Buchungen und Pausen an diesem Tag.
- **Kompakte Zeitfelder:** Start, Ende und Pause-Beginn/-Ende nehmen nur Ziffern und einen Doppelpunkt an (max. 5 Zeichen).

### Behoben
- Button-Text bei „Speichern“, „Pause eintragen“ und „Eintragen“ war auf hellem Hintergrund nicht lesbar.
- Hilfe-Menü war im Dunkelmodus nicht lesbar.
- Versionsnummer im Hilfe-Dialog war nicht lesbar.

## Version 1.0.0

Erstversion mit Heute, Monat, Erfassung, Abwesenheit, Einstellungen und Datensicherung.
