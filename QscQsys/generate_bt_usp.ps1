param(
    [string[]]$Module
)

$ErrorActionPreference = "Stop"
$btLibraryName = 'BT_QSC_V3'
$baseLibraryName = 'QscQsys'

function Get-ParameterBlockMap {
    param(
        [string]$Content
    )

    $map = @{}
    $matches = [regex]::Matches(
        $Content,
        '(?ms)#BEGIN_PARAMETER_PROPERTIES\s+(?<name>[^\r\n]+)\r?\n(?<body>.*?)#END_PARAMETER_PROPERTIES'
    )

    foreach ($match in $matches) {
        $name = $match.Groups['name'].Value.Trim()
        $body = $match.Groups['body'].Value -split "`r?`n" | Where-Object { $_.Trim().Length -gt 0 }
        $map[$name] = [ordered]@{}

        foreach ($line in $body) {
            $trimmed = $line.Trim()
            if ($trimmed -match '^(?<key>[^=]+)=') {
                $key = $matches = $null
                $key = ($trimmed -replace '=.*$', '').Trim()
                $map[$name][$key] = $trimmed
            }
        }
    }

    return $map
}

function Get-DeclaredParameterNames {
    param(
        [string]$Content
    )

    $names = New-Object System.Collections.Generic.List[string]
    $matches = [regex]::Matches(
        $Content,
        '(?ims)^\s*(?:string|integer|analog|digital|signed_integer)_parameter\b(?<decl>.*?);'
    )

    foreach ($match in $matches) {
        $declaration = $match.Groups['decl'].Value
        $parts = $declaration -split ','

        foreach ($part in $parts) {
            $trimmed = $part.Trim()
            if (-not $trimmed -or $trimmed -eq '_skip_') {
                continue
            }

            $name = $trimmed -replace '\[.*$', ''
            $name = $name.Trim()

            if ($name -and -not $names.Contains($name)) {
                $names.Add($name)
            }
        }
    }

    return $names
}

function Remove-ParameterBlocks {
    param(
        [string]$Content
    )

    return [regex]::Replace(
        $Content,
        '(?ms)\r?\n?#BEGIN_PARAMETER_PROPERTIES\s+[^\r\n]+\r?\n.*?#END_PARAMETER_PROPERTIES\r?\n?',
        "`r`n"
    )
}

function Merge-ParameterBlocks {
    param(
        [hashtable]$SourceBlocks,
        [hashtable]$DonorBlocks,
        [System.Collections.Generic.List[string]]$DeclaredParameters
    )

    $blocks = New-Object System.Collections.Generic.List[string]

    foreach ($name in $DeclaredParameters) {
        $merged = [ordered]@{}

        if ($SourceBlocks.ContainsKey($name)) {
            foreach ($entry in $SourceBlocks[$name].GetEnumerator()) {
                $merged[$entry.Key] = $entry.Value
            }
        }

        if ($DonorBlocks.ContainsKey($name)) {
            foreach ($entry in $DonorBlocks[$name].GetEnumerator()) {
                $merged[$entry.Key] = $entry.Value
            }
        }

        if ($name -eq 'CoreID') {
            $merged['propValidUnits'] = 'propValidUnits = unitString;'
            $merged['propDefaultUnit'] = 'propDefaultUnit = unitString;'
            $merged['propDefaultValue'] = 'propDefaultValue = "av-dsp01";'
        }

        if ($merged.Count -eq 0) {
            continue
        }

        $lines = New-Object System.Collections.Generic.List[string]
        $lines.Add("#BEGIN_PARAMETER_PROPERTIES $name")
        foreach ($entry in $merged.GetEnumerator()) {
            $lines.Add("   $($entry.Value)")
        }
        $lines.Add("#END_PARAMETER_PROPERTIES")
        $blocks.Add(($lines -join "`r`n"))
    }

    return $blocks
}

function Insert-ParameterBlocks {
    param(
        [string]$Content,
        [System.Collections.Generic.List[string]]$Blocks
    )

    if ($Blocks.Count -eq 0) {
        return $Content
    }

    $parameterMatches = [regex]::Matches(
        $Content,
        '(?ims)^\s*(?:string|integer|analog|digital|signed_integer)_parameter\b.*?;'
    )

    if ($parameterMatches.Count -eq 0) {
        return $Content
    }

    $lastMatch = $parameterMatches[$parameterMatches.Count - 1]
    $insertAt = $lastMatch.Index + $lastMatch.Length
    $blockText = "`r`n`r`n" + ($Blocks -join "`r`n") + "`r`n"

    return $Content.Insert($insertAt, $blockText)
}

function Get-BodyFromSource {
    param(
        [string]$Content
    )

    $match = [regex]::Match($Content, '(?m)^#(?:DEFINE_CONSTANT|ENABLE_TRACE|USER_SIMPLSHARP_LIBRARY)\b.*$')
    if (-not $match.Success) {
        throw "Kein passender Compiler-Direktiven-Start gefunden."
    }

    return $Content.Substring($match.Index).TrimStart("`r", "`n")
}

function Add-IncludePaths {
    param(
        [string]$Content,
        [string]$LibraryName
    )

    $includeBlock = @(
        '#INCLUDEPATH "."',
        '#INCLUDEPATH "..\\SIMPL"',
        ''
    ) -join "`r`n"

    if ($Content -match '(?m)^#INCLUDEPATH\s+') {
        return $Content
    }

    $userLibraryMatch = [regex]::Match($Content, '(?m)^#USER_SIMPLSHARP_LIBRARY.*$')
    if ($userLibraryMatch.Success) {
        $libraryLine = '#USER_SIMPLSHARP_LIBRARY "{0}"' -f $LibraryName
        $updatedContent = $Content.Remove($userLibraryMatch.Index, $userLibraryMatch.Length).Insert($userLibraryMatch.Index, $libraryLine)

        return $updatedContent.Substring(0, $userLibraryMatch.Index) +
            $includeBlock +
            $updatedContent.Substring($userLibraryMatch.Index)
    }

    return $includeBlock + $Content
}

function New-BtHeader {
    param(
        [string]$OutputFileName,
        [string]$SymbolName,
        [string]$SourceFileName,
        [string]$DonorFileName,
        [string]$VersionTag,
        [string]$Today
    )

    $donorLine = if ($DonorFileName) {
        '-BT-Formatierung und kompatible Parameter-Properties aus "{0}" uebernommen' -f $DonorFileName
    }
    else {
        '-BT-Formatierung generiert, kein Legacy-BT-Modul vorhanden'
    }

    return @"
/**************************************************************************************************
  SIMPL+ Module Information
***************************************************************************************************/
/*
Dealer Name     :   B+T BILD+TON AG
File Name       :   $OutputFileName
Erzeugt         :   $Today
Letztes Update  :   $Today
Version         :   3.0
Def. Version    :   Ja
Programierer    :   pawy / stwu
Spezielles      :
Memo            :
*/

/**************************************************************************************************
  Compiler Directives
***************************************************************************************************/
  #SYMBOL_NAME "$SymbolName"  //Entspricht File-Name
  #CATEGORY    "46" "Q-SYS"  // Custom

#HELP_BEGIN
$SymbolName
Programmierer: pawy / stwu

Versionsdokumentation:

$VersionTag / $Today
-uebernommen aus "$SourceFileName"
$donorLine

#HELP_END
"@
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$moduleDir = Join-Path $root 'Module'
$donorDir = Join-Path $root 'old_BT_Modules'
$outputDir = Join-Path $root 'BT_Modules'
$moduleSPlsWorkDir = Join-Path $moduleDir 'SPlsWork'
$outputSPlsWorkDir = Join-Path $outputDir 'SPlsWork'
$simplDir = Join-Path $root 'SIMPL'
$btBuiltLibraryPath = Join-Path $simplDir "$btLibraryName.dll"

$mappings = @(
    @{ Source = 'Qsys Camera.usp'; Donor = 'BT_Q-SYS_Camera_ V1-00.usp'; Output = 'BT_Q-SYS_Camera_V3-00.usp'; Symbol = 'BT_Q-SYS_Camera_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Core.usp'; Donor = 'BT_Q-SYS_Core_V1-00.usp'; Output = 'BT_Q-SYS_Core_V3-00.usp'; Symbol = 'BT_Q-SYS_Core_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Fader.usp'; Donor = 'BT_Q-SYS_Volume_Control_V1-00.usp'; Output = 'BT_Q-SYS_Volume_Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Volume_Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Boolean Component Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-Boolean-Component-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Boolean-Component-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Boolean Named Control.usp'; Donor = 'BT_Q-SYS_Generic-Boolean-Named-Control_V1-01.usp'; Output = 'BT_Q-SYS_Generic-Boolean-Named-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Boolean-Named-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Integer Component Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-Integer-Component-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Integer-Component-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Integer Named Control.usp'; Donor = 'BT_Q-SYS_Generic-Integer-Named-Control_V1-00.usp'; Output = 'BT_Q-SYS_Generic-Integer-Named-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Integer-Named-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic ListBox Component Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-ListBox-Component-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-ListBox-Component-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic ListBox Named Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-ListBox-Named-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-ListBox-Named-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic String Component Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-String-Component-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-String-Component-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic String Named Control.usp'; Donor = 'BT_Q-SYS_Generic-String-Named-Control_V1-00.usp'; Output = 'BT_Q-SYS_Generic-String-Named-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-String-Named-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Trigger Component Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-Trigger-Component-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Trigger-Component-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Generic Trigger Named Control.usp'; Donor = $null; Output = 'BT_Q-SYS_Generic-Trigger-Named-Control_V3-00.usp'; Symbol = 'BT_Q-SYS_Generic-Trigger-Named-Control_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Matrix Mixer Crosspoint.usp'; Donor = 'BT_Q-SYS_Matrix-Mixer-Crosspoint_V1-00.usp'; Output = 'BT_Q-SYS_Matrix-Mixer-Crosspoint_V3-00.usp'; Symbol = 'BT_Q-SYS_Matrix-Mixer-Crosspoint_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Matrix Mixer Input Fader.usp'; Donor = $null; Output = 'BT_Q-SYS_Matrix-Mixer-Input-Fader_V3-00.usp'; Symbol = 'BT_Q-SYS_Matrix-Mixer-Input-Fader_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Matrix Mixer Output All Crosspoints.usp'; Donor = $null; Output = 'BT_Q-SYS_Matrix-Mixer-Output-All-Crosspoints_V3-00.usp'; Symbol = 'BT_Q-SYS_Matrix-Mixer-Output-All-Crosspoints_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Matrix Mixer Output Fader.usp'; Donor = $null; Output = 'BT_Q-SYS_Matrix-Mixer-Output-Fader_V3-00.usp'; Symbol = 'BT_Q-SYS_Matrix-Mixer-Output-Fader_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Mediacast Router.usp'; Donor = $null; Output = 'BT_Q-SYS_Mediacast-Router_V3-00.usp'; Symbol = 'BT_Q-SYS_Mediacast-Router_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Meter.usp'; Donor = 'BT_Q-SYS_Meter_V1-00.usp'; Output = 'BT_Q-SYS_Meter_V3-00.usp'; Symbol = 'BT_Q-SYS_Meter_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Nv32h Decoder.usp'; Donor = 'BT_Q-SYS_Nv32h-Decoder_V1-00.usp'; Output = 'BT_Q-SYS_Nv32h-Decoder_V3-00.usp'; Symbol = 'BT_Q-SYS_Nv32h-Decoder_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Pots Controller.usp'; Donor = $null; Output = 'BT_Q-SYS_Pots-Controller_V3-00.usp'; Symbol = 'BT_Q-SYS_Pots-Controller_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Room Combiner.usp'; Donor = 'BT_Q-SYS_Room-Combiner_V1-00.usp'; Output = 'BT_Q-SYS_Room-Combiner_V3-00.usp'; Symbol = 'BT_Q-SYS_Room-Combiner_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Router.usp'; Donor = 'BT_Q-SYS_Router_V1-00.usp'; Output = 'BT_Q-SYS_Router_V3-00.usp'; Symbol = 'BT_Q-SYS_Router_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Router AutoMute.usp'; Donor = $null; Output = 'BT_Q-SYS_Router-AutoMute_V3-00.usp'; Symbol = 'BT_Q-SYS_Router-AutoMute_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Signal Presence.usp'; Donor = $null; Output = 'BT_Q-SYS_Signal-Presence_V3-00.usp'; Symbol = 'BT_Q-SYS_Signal-Presence_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Snapshot Controller.usp'; Donor = 'BT_Q-SYS_Snapshot-Controller_V1-00.usp'; Output = 'BT_Q-SYS_Snapshot-Controller_V3-00.usp'; Symbol = 'BT_Q-SYS_Snapshot-Controller_V3-00'; Version = 'V3-00' },
    @{ Source = 'Qsys Softphone Controller.usp'; Donor = 'BT_Q-SYS_Softphone-Controller_V1-00.usp'; Output = 'BT_Q-SYS_Softphone-Controller_V3-00.usp'; Symbol = 'BT_Q-SYS_Softphone-Controller_V3-00'; Version = 'V3-00' }
)

if ($Module -and $Module.Count -gt 0) {
    $selectedMappings = New-Object System.Collections.Generic.List[object]

    foreach ($moduleName in $Module) {
        $matches = @(
            $mappings | Where-Object {
                $_.Source -eq $moduleName -or
                $_.Output -eq $moduleName -or
                $_.Symbol -eq $moduleName -or
                $_.Source -like "*$moduleName*" -or
                $_.Output -like "*$moduleName*" -or
                $_.Symbol -like "*$moduleName*"
            }
        )

        if ($matches.Count -eq 0) {
            throw "Kein Mapping fuer Modulfilter gefunden: $moduleName"
        }

        foreach ($match in $matches) {
            if (-not ($selectedMappings | Where-Object { $_.Output -eq $match.Output })) {
                $selectedMappings.Add($match)
            }
        }
    }

    $mappings = $selectedMappings.ToArray()
}

$today = Get-Date -Format 'dd.MM.yyyy'
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

foreach ($mapping in $mappings) {
    $sourcePath = Join-Path $moduleDir $mapping.Source
    $donorPath = if ($mapping.Donor) { Join-Path $donorDir $mapping.Donor } else { $null }
    $outputPath = Join-Path $outputDir $mapping.Output

    if (-not (Test-Path $sourcePath)) {
        throw "Quelldatei nicht gefunden: $sourcePath"
    }

    if ($donorPath -and -not (Test-Path $donorPath)) {
        throw "Altdatei nicht gefunden: $donorPath"
    }

    $sourceContent = [System.IO.File]::ReadAllText($sourcePath)
    $donorContent = if ($donorPath) { [System.IO.File]::ReadAllText($donorPath) } else { '' }

    $body = Get-BodyFromSource -Content $sourceContent
    $sourceBlocks = Get-ParameterBlockMap -Content $body
    $donorBlocks = Get-ParameterBlockMap -Content $donorContent
    $bodyWithoutBlocks = Remove-ParameterBlocks -Content $body
    $declaredParameters = Get-DeclaredParameterNames -Content $bodyWithoutBlocks
    $mergedBlocks = Merge-ParameterBlocks -SourceBlocks $sourceBlocks -DonorBlocks $donorBlocks -DeclaredParameters $declaredParameters
    $mergedBody = Insert-ParameterBlocks -Content $bodyWithoutBlocks.TrimEnd() -Blocks $mergedBlocks
    $mergedBody = Add-IncludePaths -Content $mergedBody -LibraryName $btLibraryName
    $header = New-BtHeader -OutputFileName $mapping.Output -SymbolName $mapping.Symbol -SourceFileName $mapping.Source -DonorFileName $mapping.Donor -VersionTag $mapping.Version -Today $today

    $finalContent = ($header.TrimEnd() + "`r`n`r`n" + $mergedBody.TrimStart("`r", "`n") + "`r`n")
    [System.IO.File]::WriteAllText($outputPath, $finalContent, $utf8NoBom)
    Write-Host "Generated $($mapping.Output)"
}

if (Test-Path $outputSPlsWorkDir) {
    Get-ChildItem $outputSPlsWorkDir -File -Filter "$baseLibraryName.*" -ErrorAction SilentlyContinue | Remove-Item -Force
    Write-Host "Removed legacy QscQsys artifacts from BT_Modules\\SPlsWork"
}

$outputClzPath = Join-Path $outputDir "$btLibraryName.clz"
if (Test-Path $outputClzPath) {
    Write-Host "Preserved existing $btLibraryName.clz"
}
else {
    Write-Warning "$btLibraryName.clz fehlt. Der Generator erzeugt keine BT-CLZ mehr automatisch aus QscQsys.clz."
}