# Super Focus Glow

> [!IMPORTANT]
> **Retired.** The complete focus-target renderer is now part of
> [Seiton Sense](https://github.com/kittenhaswares-ui/SeitonSense), together
> with an optional current-target highlight and a separate target-information
> HUD. This repository and its final package remain available only as a rollback
> path; use Seiton Sense for future updates.

Ein kleines Dalamud-Plugin für FFXIV, das dein **bereits gesetztes Fokusziel** mit einem sehr auffälligen Neon-Overlay markiert. Der normale Fokus-Pfeil des Spiels bleibt dabei unverändert sichtbar; Super Focus Glow legt zusätzlich einen pulsierenden Halo, einen leuchtenden Bodenring, große Chevrons und auf Wunsch den Schriftzug `FOCUS` darüber.

Kurz gesagt: Aus dem Fokusziel wird ein pinker Leuchtturm mit amtlicher Diskokugel-Zulassung.

## Funktionen

- Mehrlagiger Neon-Halo mit weißem Kern
- Leuchtender Ring entlang der Ziel-Hitbox
- Zwei große, nach unten zeigende Chevrons
- Optional rotierende Strahlen und Regenbogenmodus
- Einstellbare Farbe, Stärke, Größe, Pulsrate und vertikale Korrektur
- Statisches/reizarmes Preset ohne Animation
- Respektiert Dalamuds globale Einstellung für reduzierte Bewegung
- Blendet sich zusammen mit dem Spiel-UI aus
- Verwendet ausschließlich öffentliche, lesende Dalamud-APIs
- Keine Hooks, keine Signaturen, keine Zielautomatik, keine Eingabesimulation
- Funktioniert auch in Crystalline Conflict, Frontline, Rival Wings und Wolves' Den

## Hinweis zu PvP

Dieser Custom-Repository-Build zeichnet das Overlay auch in PvP. Er liest weiterhin ausschließlich dein bereits manuell gesetztes Fokusziel und automatisiert weder Zielwahl noch Eingaben. Die offiziellen Dalamud-Veröffentlichungsrichtlinien schließen PvP-Plugins dennoch vom offiziellen Repository aus. Das Projekt bleibt deshalb ein persönlicher Testing-/Custom-Repository-Build. Beachte außerdem, dass Square Enix Drittanbieter-Tools grundsätzlich nicht erlaubt. Die Nutzung erfolgt auf eigenes Risiko.

- Dalamud-Regeln: <https://dalamud.dev/plugin-publishing/restrictions/>
- Square Enix zu Drittanbieter-Tools: <https://na.finalfantasyxiv.com/lodestone/topics/detail/36c4d699763603fadd2e61482b0c5d56cb2e4547>

### Pluginfreie Alternative im Spiel

Für PvP kannst du die eingebaute **Focus Target Bar** im FFXIV-HUD-Layout auf maximale Größe stellen und direkt unter beziehungsweise über dein Fadenkreuz schieben. Das verändert zwar nicht den kleinen Pfeil über dem Charakter, macht aber Name, HP und Status deines Fokusziels erheblich schwerer zu übersehen — ganz ohne Plugin-Risiko. FFXIV erlaubt Position und Größe seiner HUD-Elemente ausdrücklich im HUD-Layout zu ändern; die offizielle UI-Übersicht beschreibt außerdem die Focus Target Bar und das Setzen per `Shift+F`.

- Offizielle HUD-Hilfe: <https://na.finalfantasyxiv.com/uiguide/know/know-hud/hud_about.html>
- Offizielle Focus-Target-Erklärung: <https://na.finalfantasyxiv.com/uiguide/know/know-hud/hud-name.html>

## Voraussetzungen

- Windows mit FFXIV, XIVLauncher und Dalamud
- Das Spiel wurde mindestens einmal mit Dalamud gestartet
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Dalamud API 15 (aktuell für Patch 7.5)

Wenn dein Dalamud-Entwicklungsordner nicht am Standardort liegt, setze vor dem Build die Umgebungsvariable `DALAMUD_HOME` auf den korrekten Ordner.

## Lokal bauen

Die gemütliche Variante:

1. Repo entpacken oder klonen.
2. `build.cmd` doppelklicken.
3. Das Skript stellt Abhängigkeiten wieder her und erstellt einen Release-Build.

Oder in PowerShell:

```powershell
.\Build-Release.ps1
```

Direkt mit `dotnet`:

```powershell
dotnet restore .\SuperFocusGlow\SuperFocusGlow.csproj --locked-mode -p:Platform=x64
dotnet build .\SuperFocusGlow\SuperFocusGlow.csproj -c Release --no-restore -p:Platform=x64
```

Das fertige Dev-Plugin landet normalerweise hier:

```text
SuperFocusGlow\bin\x64\Release\SuperFocusGlow.dll
```

## In Dalamud laden

1. FFXIV über XIVLauncher starten.
2. Im Chat `/xlsettings` eingeben.
3. Unter **Experimental** den vollständigen Pfad zur gebauten `SuperFocusGlow.dll` als **Dev Plugin Location** hinzufügen.
4. `/xlplugins` öffnen.
5. Unter **Dev Tools → Installed Dev Plugins** „Super Focus Glow“ aktivieren.
6. Ein Ziel auswählen und mit deiner normalen FFXIV-Taste oder `/focustarget <t>` als Fokusziel setzen.
7. `/focusglow` öffnet die Einstellungen.

## Als Custom Repository installieren

Sobald dieses Projekt nach `kittenhaswares-ui/SuperFocusGlow` gepusht wurde, kannst du es wie deine anderen Testing-Plugins direkt über Dalamud installieren:

1. `/xlsettings` öffnen.
2. Unter **Experimental → Custom Plugin Repositories** folgende Adresse eintragen:

   ```text
   https://raw.githubusercontent.com/kittenhaswares-ui/SuperFocusGlow/main/repo.json
   ```

3. Testing-Plugins aktivieren und die Einstellungen übernehmen.
4. `/xlplugins` öffnen und **Super Focus Glow** installieren.

Die `repo.json` verweist auf `dist/latest.zip`. Beide Dateien sind bereits Bestandteil dieses Repositories. Nach einem neuen Build aktualisiert `Update-CustomRepo.ps1` das Testpaket, die Versionsfelder und den Zeitstempel.

## Befehle

| Befehl | Wirkung |
| --- | --- |
| `/focusglow` | Einstellungsfenster öffnen/schließen |
| `/focusglow on` | Glow aktivieren |
| `/focusglow off` | Glow deaktivieren |
| `/focusglow toggle` | Glow umschalten |
| `/focusglow super` | Preset „SUPER GLOWY“ laden |
| `/focusglow static` | Statisches/reizarmes Preset laden |
| `/focusglow reset` | Standardwerte wiederherstellen |

## Build über GitHub Actions

Der Repo enthält bereits `.github/workflows/build.yml`. Nach einem Push auf `main` baut GitHub automatisch unter Windows mit .NET 10 und legt das fertige Plugin als Workflow-Artefakt **SuperFocusGlow** ab.

So schiebst du einen frisch erstellten GitHub-Repo hoch:

```powershell
git remote add origin https://github.com/kittenhaswares-ui/SuperFocusGlow.git
git push -u origin main
```

Danach findest du den Build im GitHub-Tab **Actions** beim neuesten Lauf. Das Artefakt ist 14 Tage verfügbar und enthält die vom Dalamud-Packager erzeugten Release-Dateien einschließlich `latest.zip`. Entpacke für den Test bei Bedarf auch diese ZIP.

Für ein Update des Custom Repositories lokal:

```powershell
.\Update-CustomRepo.ps1
git add repo.json dist/latest.zip
git commit -m "release: update Super Focus Glow"
git push
```

## Test-Checkliste

- Fokus auf Spieler, Gruppenmitglied, Trainingspuppe und Gegner setzen
- Kamera drehen und Entfernung ändern
- Fokusziel löschen: Overlay muss sofort verschwinden
- Zonenwechsel, Tod und Respawn testen
- UI mit `Scroll Lock` ausblenden: Overlay muss verschwinden
- Dalamud „Reduced Motion“ aktivieren: Animation muss stoppen
- PvP/Wolves' Den betreten: Overlay muss auf dem gesetzten Fokusziel sichtbar bleiben
- `/focusglow static` und `/focusglow super` vergleichen

## Technischer Aufbau

Der Renderer liest pro Draw-Frame genau `ITargetManager.FocusTarget`, prüft das Objekt mit `IsValid()` und projiziert dessen Weltposition über `IGameGui.WorldToScreen`. Der Bodenring besteht aus 48 Weltpunkten um `HitboxRadius`; Halo und Chevrons werden als ImGui-Vordergrundgeometrie gezeichnet. Die Zielreferenz wird nicht zwischen Frames gespeichert.

Projektbasis:

- `Dalamud.NET.Sdk/15.0.0`
- .NET 10 / `net10.0-windows7.0`
- `Dalamud.Bindings.ImGui`

## Veröffentlichungshinweis

Der Code wurde mit KI-Unterstützung erstellt. Dalamuds offizielles Repository verlangt eine ehrliche Offenlegung von KI-Nutzung und lehnt vollständig KI-generierte Einreichungen ab. Nutze diesen Repo daher zunächst als persönliches Dev-Projekt, teste und überarbeite ihn selbst, bevor du über eine offizielle Einreichung nachdenkst.

## Lizenz

MIT — siehe [LICENSE](LICENSE).
