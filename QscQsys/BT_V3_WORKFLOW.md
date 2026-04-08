# BT V3 Workflow

## Zielbild

Der aktuelle BT-Stand liegt in `Qsys/QscQsys/BT_Modules` und ist auf `V3-00` sowie die Library `BT_QSC_V3` standardisiert.

Wenn kuenftig nur noch mit den neuen BT-Dateien gearbeitet werden soll, dann ist das moeglich. In diesem Fall sind die Dateien in `BT_Modules` der fuehrende Stand.

## Empfohlener Alltag ohne Generator

Wenn keine automatische Ableitung aus `Module` mehr gewuenscht ist, dann so vorgehen:

1. Logik direkt in den Dateien unter `Qsys/QscQsys/BT_Modules` anpassen.
2. Wenn nur `.usp` oder `.ush` angepasst wurden: danach das betroffene Modul oder den gesamten V3-Satz kompilieren.
3. Wenn zusaetzlich C#-Logik in `QscQsys` angepasst wurde: zuerst `BT_QSC_V3` neu bauen, danach die BT-Module kompilieren.
4. Den Generator **nicht** erneut fuer dieses Modul laufen lassen, wenn die manuelle BT-Datei der neue Master sein soll.

Wichtig: `generate_bt_usp.ps1` ueberschreibt die erzeugten Dateien in `BT_Modules`. Wer manuell in `BT_Modules` aendert und danach erneut generiert, verliert diese manuellen Anpassungen im betroffenen Modul.

## Wann der Generator noch sinnvoll ist

Der Generator ist nur noch sinnvoll, wenn Aenderungen bewusst aus den Dateien in `Qsys/QscQsys/Module` in den BT-Stand uebernommen werden sollen, zum Beispiel:

1. neue Basislogik aus einem Modul nachziehen,
2. ein BT-Modul neu aufbauen,
3. Header- und Parameter-Block-Konventionen erneut konsistent erzeugen.

## Gesamten V3-Satz neu erzeugen

Arbeitsverzeichnis: `Qsys/QscQsys`

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1
```

Danach optional kompletter Compile:

```powershell
Get-ChildItem .\BT_Modules -Filter *V3-00.usp |
  Sort-Object Name |
  ForEach-Object { & "C:\Program Files (x86)\Crestron\SIMPL\SPlusCC.exe" /rebuild $_.FullName /target series4 }
```

## BT_QSC_V3 Build und CLZ

Fuer die BT-Module ist `BT_Modules` jetzt der fuehrende Ort fuer `BT_QSC_V3.dll`, `BT_QSC_V3.h`, `BT_QSC_V3.inf` und `BT_QSC_V3.xml`.

Die BT-`usp` referenzieren die Library direkt aus dem Modulordner. `BT_Modules\SPlsWork` ist damit kein gepflegter Quellort mehr fuer die BT-Library.

Die BT-Module referenzieren ueber `clz1=BT_QSC_V3` weiterhin die Datei `BT_QSC_V3.clz`. Fuer die BT-Linie gilt jetzt bewusst: Es gibt keinen stillen Rueckfall mehr auf `QscQsys.clz`.

Wenn `BT_QSC_V3.clz` fehlt oder intern weiter `QscQsys.dll` statt `BT_QSC_V3.dll` enthaelt, bricht der BT-Build jetzt mit einer klaren Fehlermeldung ab. Damit wird eine scheinbar erfolgreiche, technisch aber weiterhin QSC-basierte BT-Library vermieden.

Fuer `BT_QSC_V3` wird ausserdem eine frische XML-Dokumentation mit dem BT-Assemblynamen erzeugt und in die BT-Artefakte geschrieben.

Deshalb gilt fuer Aenderungen an der BT-Library:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -AssemblyName BT_QSC_V3
```

Dieser Build macht jetzt vier Dinge:

1. erzeugt `BT_QSC_V3.dll`,
2. synchronisiert DLL und XML nach `BT_Modules`,
3. aktualisiert die eingebettete Haupt-DLL in `BT_Modules\BT_QSC_V3.clz`, aber nur wenn diese CLZ bereits BT-nativ ist.
4. erzeugt eine frische XML-Dokumentation aus der aktuellen Assembly und schreibt sie in `BT_QSC_V3.clz` und `BT_QSC_V3_Output`.

Wichtig: `build.ps1 -AssemblyName BT_QSC_V3` erzeugt keine BT-CLZ mehr aus `QscQsys.clz`. Ebenso kopiert `generate_bt_usp.ps1` keine QSC-CLZ mehr nach `BT_Modules`.

Praktische Regel:

1. Aenderung nur in BT-Moduldateien: kein `BT_QSC_V3`-Build noetig.
2. Aenderung in `Qsys/QscQsys/QscQsys/*.cs`: immer zuerst `build.ps1 -AssemblyName BT_QSC_V3`, dann BT-Compile.

Optionaler Kontrollpfad:

`BT_Modules\BT_QSC_V3_Output`

Dort liegen die aktuell gestageten Dateien `dll`, `h`, `inf`, `xml` und `clz`, falls ein manueller Vergleich noetig ist. Der Ordner ist ein Kontrollpfad, nicht der produktive Quellort fuer den Compile.

## Nur einzelne Module generieren

Ja, das geht jetzt.

`generate_bt_usp.ps1` unterstuetzt den Parameter `-Module`.

Erlaubt sind zum Beispiel:

1. Source-Dateiname aus `Module`, z. B. `Qsys Router AutoMute.usp`
2. BT-Ausgabedatei, z. B. `BT_Q-SYS_Router-AutoMute_V3-00.usp`
3. ein markanter Teil des Namens, z. B. `Router-AutoMute`

Beispiele:

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1 -Module "Qsys Router AutoMute.usp"
```

```powershell
powershell -ExecutionPolicy Bypass -File .\generate_bt_usp.ps1 -Module "BT_Q-SYS_Core_V3-00.usp"
```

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

1. `Build QscQsys Release`
2. `Build BT_QSC_V3 Release`
3. `Compile active BT USP Series 4`
4. `Regenerate BT V3 Modules`
5. `Compile all BT USP V3 Series 4`

Fuer Aenderungen an der C#-Library kann jetzt entweder der Task oder direkt der Befehl verwendet werden:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -AssemblyName BT_QSC_V3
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