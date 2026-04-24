# Qsys
Qsys library for S#P and SIMPL

Note: Releases exclusively consist of compiled modules at the moment of their release. Within this repository, you can find exemplar programs situated in the SIMPL directory as well as the Q-Sys Designer File directory. Please bear in mind that these exemplary programs encompass the most up-to-date branch of compiled modules.

## Uebersicht

Dieses Repo basiert auf dem Open-Source-Projekt [QscQsys](https://github.com/artnavsegda/QscQsys) (C#-Library fuer Crestron/Q-SYS).

Der Build erzeugt die Library unter dem Namen **BT_QSC_V3** (DLL, CLZ, XML).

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
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1 -Module "Router-AutoMute","Snapshot-Controller"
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

Moegliche Konfliktstellen:
- `QscQsys.csproj` (falls Upstream die Condition auf AssemblyName aendert)
- `build.ps1` / `generate_bt_usp.ps1` (existieren nur in diesem Fork)
- Dateien in `Module/` (Upstream-Originale, kein Problem)

### Nach dem Merge

1. `build.ps1` ausfuehren
2. Optional `generate_bt_usp.ps1` ausfuehren um BT-Module zu aktualisieren
3. BT-Module kompilieren

## Gitea Releases

Der Workflow `.gitea/workflows/latest-modules-release.yml` laeuft automatisch, sobald ein Tag mit dem Schema `V*` gepusht wird.

### Release erstellen

```bash
git tag V3-00
git push gitea V3-00
```

Der Workflow erstellt dann automatisch einen Gitea-Release mit:
- `BT_Modules_V3-00.zip` (4-Series)
- `BT_Modules_3-Series_V3-00.zip` (3-Series)

### Tag/Release loeschen

```bash
git tag -d V3-00
git push gitea --delete V3-00
```

Den dazugehoerigen Release ggf. manuell in Gitea unter **Releases → Delete** entfernen.

**Voraussetzung:** Secret `GITEA_TOKEN` in den Gitea-Repository-Einstellungen mit Berechtigung zum Erstellen/Loeschen von Releases und Upload von Assets.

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
| Compile all BT USP V3 Series 3       | Alle 3-Series USP-Module kompilieren  |

## Fehlersuche

1. **`Class or Structure does not contain member`** trotz angepasster C#-Library:
   `Build BT_QSC_V3 Release` ausfuehren, danach BT-Modul erneut kompilieren.
2. **`BT_QSC_V3.h` korrekt, Member trotzdem nicht gefunden:**
   Inhalt von `BT_QSC_V3.clz` pruefen — BT-Module haengen ueber `clz1=BT_QSC_V3` daran.
3. **Reine `.usp`/`.ush`-Aenderung compiliert nicht wie erwartet:**
   Pruefen ob doch C# betroffen war; falls ja, zuerst `BT_QSC_V3` neu bauen.
4. **MSBuild-Warnung wegen gesperrter DLL:**
   Offene Prozesse/Shells auf die Release-DLL schliessen, Build erneut ausfuehren.
5. **`BT_QSC_V3_Output` weicht ab:**
   Nur Vergleichsordner — massgeblich sind `BT_Modules` und `BT_Modules\BT_QSC_V3.clz`.
