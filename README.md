# Shamanlands

*Shamanlands ist ein Arbeitstitel. Der endgültige Name steht noch nicht fest.*

Ein Lernprojekt in C#. Ich möchte verstehen, wie ein Echtzeit-Strategiespiel im Inneren funktioniert, am Beispiel eines Spiels, das ich mag: *Populous: The Beginning* von 1998.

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

Los geht es in [src/Shamanlands/Program.cs](src/Shamanlands/Program.cs).

| Projekt | Aufgabe |
|---|---|
| `Shamanlands.Core` | Simulation mit allen Regeln. Kennt keine Grafik und rechnet nur mit ganzen Zahlen, damit jeder Rechner auf dasselbe Ergebnis kommt |
| `Shamanlands.Assets` | liest die Dateien des gekauften Originals |
| `Shamanlands.Game` | eine laufende Partie und das Laden der Level |
| `Shamanlands.Client` | Darstellung und Eingabe mit Godot |
| `Shamanlands` | das Programm selbst, startet Godot als Bibliothek |
| `Shamanlands.Tests` | automatische Tests |

Geschrieben ist alles in C#, nur die Shader für die Grafikkarte nicht.

## Bauen und starten

Installiert sein müssen:

- [Git](https://git-scm.com)
- das [.NET SDK 10](https://dotnet.microsoft.com/download)
- am besten eine Entwicklungsumgebung für C#:
  - [Visual Studio 2026](https://visualstudio.microsoft.com/de/) mit der Workload „.NET-Desktopentwicklung“, sie bringt das SDK schon mit
  - [Rider](https://www.jetbrains.com/rider/)

Dann das Projekt holen:

```sh
git clone https://github.com/ChristianDev87/Shamanlands.git
```

`Shamanlands.slnx` öffnen, `Shamanlands` auswählen und starten.

Beim ersten Mal lädt sich das Projekt Godot 4.7.1 als fertiges Paket ([2dog](https://github.com/outfox/2dog)). Weil Pakete für alle Systeme dabei sind, sind das etwa 1,4 GB.

Ausprobiert ist das Programm bisher nur unter Windows. Unter Linux laufen die Tests.

### Im Terminal

Im Projektordner:

```sh
dotnet run --project src/Shamanlands
dotnet test --project tests/Shamanlands.Tests
```

Für die Tests allein braucht man weder Godot noch das Original.

## Mitmachen

Fragen und Fehler gern als Issue. Bitte keine Dateien, Bilder oder Töne des Originals hochladen.

## Rechtliches

Ein privates Lernprojekt ohne Gewinnabsicht, ohne Verbindung zu Electronic Arts. *Populous* ist eine Marke von Electronic Arts, alle Rechte am Original liegen bei seinen Inhabern.

Für den eigenen Code ist noch keine Lizenz festgelegt. Wer ihn verwenden möchte, fragt bitte vorher.

Benutzt werden [Godot](https://github.com/godotengine/godot) und [2dog](https://github.com/outfox/2dog) unter der MIT-Lizenz, für die Tests [xUnit](https://github.com/xunit/xunit) unter der Apache-Lizenz 2.0.
