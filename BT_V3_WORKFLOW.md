# BT V3 Workflow

## Uebersicht

Dieses Repo basiert auf dem Open-Source-Projekt [QscQsys](https://github.com/artnavsegda/QscQsys) (C#-Library fuer Crestron/Q-SYS).
Die C#-Klassen bleiben unveraendert im Namespace `QscQsys`, damit Upstream-Aenderungen problemlos gemerged werden koennen.

Der Build erzeugt die Library unter dem Namen **BT_QSC_V3** (DLL, CLZ, XML). Das Renaming passiert vollstaendig ueber MSBuild-Parameter und das Build-Script — kein C#-Code wird dafuer geaendert.

## Verzeichnisstruktur

```
Qsys/QscQsys/
  QscQsys/              C#-Quellcode (Upstream-kompatibel, nicht umbenennen)
  QscQsys.sln           Visual-Studio-Solution
  build.ps1             Build-Script (kompiliert, CLZ-Update, Deploy)
  generate_bt_usp.ps1   Generator: erzeugt BT-Module aus Module/-Vorlagen
  BT_Modules/           Fuehrender Ort fuer BT V3 Module + Artefakte
  BT_Modules_3-Series/  3-Series-Pendants, gleiche Logik mit 3-Series-Librarynamen
  Module/               Upstream-Originaldateien (USP-Vorlagen)
  old_BT_Modules/       Legacy V1-Module (Donor fuer Generator)
  SIMPL/                SIMPL-Testprogramme und compiled-Pakete
```

## Kompilieren

### 1. C#-Library bauen (BT_QSC_V3)

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Oder ueber VS Code: Task **"Build BT_QSC_V3 Release"**.

Das Script macht:
1. Kompiliert `QscQsys.csproj` immer als `BT_QSC_V3` im Release-Modus
2. Kopiert `BT_QSC_V3.dll` + `.xml` nach `BT_Modules/`
3. Aktualisiert `BT_QSC_V3.clz` (DLL, XML, manifest.info, manifest.ser, config)
4. Aktualisiert `BT_QSC_V3_Output/` und alle `*_compiled`-Pakete

### 2. BT-Module kompilieren (SIMPL+)

Einzelnes Modul:

```powershell
& "C:\Program Files (x86)\Crestron\SIMPL\SPlusCC.exe" /rebuild .\BT_Modules\BT_Q-SYS_Core_V3-00.usp /target series4
```

Alle V3-Module auf einmal ueber VS Code: Task **"Compile all BT USP V3 Series 4"**.

Fuer 3-Series gilt dasselbe Prinzip mit `BT_Modules_3-Series`.
Die Module werden inhaltlich wie `BT_Modules` behandelt, verwenden aber in den `.usp`-Dateien eine andere `#USER_SIMPLSHARP_LIBRARY`.
Statt `BT_QSC_V3` wird dort `BT_QSC_V3_3-Series` referenziert.
Technisch basiert das auf derselben Qsys-Library, die fuer 3-Series nur unter einem anderen Namen bereitgestellt wird.

Einzelnes 3-Series-Modul:

```powershell
& "C:\Program Files (x86)\Crestron\SIMPL\SPlusCC.exe" /rebuild .\BT_Modules_3-Series\BT_Q-SYS_Volume_Control_V3-00_3-Series.usp /target series3
```

Alle 3-Series-Module auf einmal ueber VS Code: Task **"Compile all BT USP V3 Series 3"**.

### 3. Reihenfolge bei Aenderungen

| Aenderung an...          | Vorgehen                                  |
|--------------------------|-------------------------------------------|
| Nur `.usp` / `.ush`     | Nur Schritt 2 (SIMPL+ Compile)            |
| C#-Code (`QscQsys/*.cs`) | Schritt 1, dann Schritt 2                 |

## BT-Module generieren (optional)

Der Generator leitet BT-Module aus den Upstream-Dateien in `Module/` ab:

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1
```

Oder fuer einzelne Module:

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1 -Module "Router-AutoMute"
```

**Achtung:** Der Generator ueberschreibt Dateien in `BT_Modules/`. Wer manuell in `BT_Modules/` aendert und danach erneut generiert, verliert diese Anpassungen.

## Upstream-Aenderungen uebernehmen

Das Upstream-Repo ist [github.com/artnavsegda/QscQsys](https://github.com/artnavsegda/QscQsys).

### Einmalig: Upstream Remote hinzufuegen

```bash
git remote add upstream https://github.com/artnavsegda/QscQsys.git
```

### Aenderungen holen und mergen

```bash
git fetch upstream
git merge upstream/master
```

Da die C#-Dateien nicht umbenannt sind, gibt es in `QscQsys/*.cs` normalerweise keine Konflikte. Moegliche Konfliktstellen:
- `QscQsys.csproj` (falls Upstream die Condition auf AssemblyName aendert)
- `build.ps1` / `generate_bt_usp.ps1` (existieren nur in diesem Fork)
- Dateien in `Module/` (Upstream-Originale, kein Problem)

### Nach dem Merge

1. `build.ps1` ausfuehren
2. Optional `generate_bt_usp.ps1` ausfuehren um BT-Module zu aktualisieren
3. BT-Module kompilieren

## Technische Details

### Warum funktioniert das Renaming?

Die `.csproj` hat eine bedingte Deklaration:

```xml
<AssemblyName Condition=" '$(AssemblyName)' == '' ">QscQsys</AssemblyName>
```

`build.ps1` baut fest den Release-Output `BT_QSC_V3`. Der Namespace bleibt intern `QscQsys`, nur der Output-Dateiname aendert sich.

### CLZ-Inhalt

Die `BT_QSC_V3.clz` enthaelt:

| Datei                  | Beschreibung                       |
|------------------------|------------------------------------|
| `BT_QSC_V3.dll`       | Kompilierte Library                |
| `BT_QSC_V3.xml`       | XML-Dokumentation                  |
| `BT_QSC_V3.config`    | Crestron Programm-Info             |
| `manifest.info`        | Abhaengigkeiten + MD5-Hashes       |
| `manifest.ser`         | Serialisiertes Manifest (GZip/JSON)|
| `SimplSharp*.dll`      | Crestron Runtime-Dependencies      |
| `Newtonsoft.Json.*.dll`| JSON-Library                       |

### VS Code Tasks

| Task                                  | Beschreibung                          |
|---------------------------------------|---------------------------------------|
| Build BT_QSC_V3 Release              | C#-Build + CLZ-Update                 |
| Regenerate BT V3 Modules             | Generator ausfuehren                  |
| Compile all BT USP V3 Series 4       | Alle V3 USP-Module kompilieren        |
| Compile active BT USP Series 4       | Aktuell offene USP-Datei kompilieren  |

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1 -Module "Router-AutoMute","Snapshot-Controller"
```

Hinweis: Auch bei Einzelmodul-Generierung wird `BT_QSC_V3.clz` weiterhin mit synchronisiert. Legacy-Dateien `QscQsys.*` in `BT_Modules\SPlsWork` werden dabei entfernt.

Hinweis: Der Generator sorgt fuer den BT-Dateisatz. Wenn aber C#-Logik geaendert wurde, ersetzt das den anschliessenden `BT_QSC_V3`-Build nicht.

## Empfohlene Entscheidungshilfe

Wenn du kuenftig wirklich nicht mehr generieren willst, dann ist der sauberste Weg:

1. nur noch `BT_Modules` pflegen,
2. `Module` nur als Historie/Basis stehen lassen,
3. den Generator nur noch in Ausnahmefaellen verwenden.

Wenn du doch noch gelegentlich generieren willst, dann vorher entscheiden, welches Modul der Master ist:

1. `Module` ist Master: Aenderung dort machen und gezielt mit `-Module` nach `BT_Modules` uebernehmen.
2. `BT_Modules` ist Master: direkt dort aendern und dieses Modul nicht erneut generieren.

## Nuetzliche Tasks in VS Code

Vorhanden in `QSYS-Makros_2026/.vscode/tasks.json`:

1. `Build BT_QSC_V3 Release`
2. `Compile active BT USP Series 4`
3. `Regenerate BT V3 Modules`
4. `Compile all BT USP V3 Series 4`
5. `Compile all BT USP V3 Series 3`

Fuer Aenderungen an der C#-Library kann jetzt entweder der Task oder direkt der Befehl verwendet werden:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

## Fehlersuche

Typische Faelle bei spaeteren Aenderungen:

1. Fehler wie `Class or Structure does not contain member` in einem BT-Modul trotz angepasster C#-Library:
  Dann ist fast immer `BT_QSC_V3` nicht neu gebaut worden oder die CLZ enthaelt noch eine alte eingebettete DLL. Zuerst `Build BT_QSC_V3 Release` ausfuehren, danach das BT-Modul erneut kompilieren.
2. `BT_QSC_V3.h` sieht korrekt aus, der Compile findet Member aber trotzdem nicht:
  Dann nicht nur auf `BT_Modules` schauen. Entscheidend ist auch der Inhalt von `BT_QSC_V3.clz`, weil die BT-Module ueber `clz1=BT_QSC_V3` daran haengen.
3. Reine BT-Modul-Aenderung in `.usp` oder `.ush` compiliert nicht wie erwartet:
  Zuerst pruefen, ob wirklich nur BT-Dateien geaendert wurden. Wenn doch C# mit betroffen war, muss vorher `BT_QSC_V3` neu gebaut werden.
4. Build laeuft mit MSBuild-Warnung wegen gesperrter DLL:
  Das kam hier bei geoeffneten Reflection-Zugriffen auf `QscQsys.dll` vor. Offene Prozesse oder Shells auf die Release-DLL schliessen und den Build erneut ausfuehren.
5. Der Kontrollordner `BT_QSC_V3_Output` weicht vom produktiven Verhalten ab:
  Der Ordner dient nur zum Vergleich. Massgeblich fuer den BT-Compile sind `BT_Modules` und `BT_Modules\BT_QSC_V3.clz`.
6. `SPlusCC.exe` meldet `Total Error(s): 0` und `Total Warning(s): 0`, aber der VS-Code-Task endet mit Exit Code `111`:
  Das ist in diesem Setup ein erfolgreicher 4-Series-Compile-Rueckgabecode von `SPlusCC.exe`. Die Workspace-Tasks behandeln `111` deshalb jetzt wie Erfolg.

## Aktueller Status

Der aktuelle V3-Satz kompiliert fuer Series 4 mit `0 Fehlern` und `0 Warnungen`.