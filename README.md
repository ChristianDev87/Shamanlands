# Shamanlands

*Shamanlands ist ein Arbeitstitel. Der endgültige Name steht noch nicht fest.*

Ein Lernprojekt in C++. Ich möchte verstehen, wie ein Echtzeit-Strategiespiel im Inneren funktioniert, am Beispiel eines Spiels, das ich mag: *Populous: The Beginning* von 1998.

Shamanlands setzt dafür auf dem gekauften Original auf, ähnlich wie eine Erweiterung. Es soll dessen Dateien lesen, sie mit eigenem Code deuten und das Spiel damit ablaufen lassen.

Im Vordergrund steht das Lernen. Das Projekt ist noch ganz am Anfang, mit Fehlern ist jederzeit zu rechnen. Wie weit es einmal kommt, weiß ich selbst noch nicht.

## Das Original ist Pflicht

Ohne eine eigene, gekaufte Kopie von *Populous: The Beginning* wird Shamanlands nicht laufen. Bilder, Töne, Modelle, Karten und Missionen kommen immer von dort. In diesem Projekt liegt nichts davon.

Die Installation des Originals bleibt unberührt: Shamanlands liest nur, ändert keine Datei und startet das Originalprogramm nicht. Entwickelt wird mit der Fassung von [GOG](https://www.gog.com).

Dass man das gekaufte Spiel selbst mitbringt, kennt man von [OpenRCT2](https://openrct2.io) oder [devilutionX](https://github.com/diasurgical/devilutionX).

## Nicht dekompiliert

Es wurde kein Programmcode des Originals zurückübersetzt oder übernommen. Wie sich das Spiel verhält, beobachte ich beim Spielen, zum Beispiel wie schnell jemand läuft oder wie lange ein Hausbau dauert. Das bilde ich dann in eigenem Code nach.

## Einsatz von KI

In meiner Ausbildung zum Softwareentwickler gehört KI inzwischen zum Alltag. Um den Umgang damit zu vertiefen, nutze ich sie (Claude) auch in diesem Projekt als Werkzeug, zum Beispiel für Tests und bei der Fehlersuche.

## Aufbau

Los geht es in [source/app/main.cpp](source/app/main.cpp).

| Ordner | Aufgabe |
|---|---|
| `source/core` | Rechenkern mit allen Regeln. Kennt keine Grafik und rechnet nur mit ganzen Zahlen, damit jeder Rechner auf dasselbe Ergebnis kommt |
| `source/session` | eine laufende Partie, macht aus der vergangenen Zeit Takte |
| `source/view` | Anzeige mit Godot |
| `source/app` | das Programm selbst, lädt Godot als Bibliothek |
| `tests` | Tests für Kern und Partie |
| `cmake` | Bauanleitung, holt und baut auch Godot |
| `tools` | Prüfungen für den Code |
| `libraries` | entsteht beim ersten Build, enthält Godot und die Werkzeuge dafür |

Das Programm ist vollständig in C++ geschrieben, nur die Prüfungen in `tools` sind in Python.

## Bauen und starten

Das ganze Programm läuft bisher nur unter Windows. Installiert sein müssen:

- [Git](https://git-scm.com)
- ein Compiler für C++23, geprüft sind Visual Studio 2026 und GCC 15
- CMake ab 3.25, das bringen Visual Studio und CLion schon mit

Dann das Projekt holen:

```sh
git clone https://github.com/ChristianDev87/Shamanlands.git
```

Den Ordner in Visual Studio oder CLion öffnen, `Shamanlands` auswählen und starten. Alles Weitere holt sich der Build selbst und legt es im Projektordner ab, installiert wird nichts.

**Der erste Build dauert länger.** Godot wird dabei einmal heruntergeladen und als Bibliothek gebaut, je nach Rechner in etwa 5 bis 60 Minuten. Im Build-Fenster sieht man dabei zu. Das Ergebnis liegt danach im Ordner `libraries` und wird bei jedem weiteren Build wiederverwendet, auch wenn man den Build-Ordner löscht.

Ohne Entwicklungsumgebung geht es genauso:

```sh
cmake -B build
cmake --build build --config Release
```

Das fertige Programm liegt dann in `build/game`.

### Nur die Tests

Dafür braucht man weder Godot noch das Original, und es geht auch unter Linux:

```sh
cmake -B build/tests -DTRIBES_BUILD_VIEW=OFF
cmake --build build/tests --config Release
ctest --test-dir build/tests -C Release --output-on-failure
```

## Mitmachen

Fragen und Fehler gern als Issue. Bitte keine Dateien, Bilder oder Töne des Originals hochladen.

## Rechtliches

Ein privates Lernprojekt ohne Gewinnabsicht, ohne Verbindung zu Electronic Arts. *Populous* ist eine Marke von Electronic Arts, alle Rechte am Original liegen bei seinen Inhabern.

Für den eigenen Code ist noch keine Lizenz festgelegt. Wer ihn verwenden möchte, fragt bitte vorher.

Benutzt werden [Godot](https://github.com/godotengine/godot), [godot-cpp](https://github.com/godotengine/godot-cpp) und für die Tests [doctest](https://github.com/doctest/doctest), alle unter der MIT-Lizenz.
