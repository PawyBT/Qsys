param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [ValidateSet("Build", "Rebuild", "Clean")]
    [string]$Target = "Build",

    [string]$AssemblyName = "BT_QSC_V3",

    [switch]$PublishToSimpl
)

$ErrorActionPreference = "Stop"

Add-Type -AssemblyName System.IO.Compression.FileSystem

function Sync-BuiltAssembly {
    param(
        [string]$SourceDllPath,
        [string]$DestinationDirectory,
        [string]$DestinationFileName
    )

    if (-not (Test-Path $SourceDllPath)) {
        throw "Build erfolgreich, aber DLL nicht gefunden: $SourceDllPath"
    }

    if (-not (Test-Path $DestinationDirectory)) {
        New-Item -ItemType Directory -Path $DestinationDirectory | Out-Null
    }

    $destinationPath = Join-Path $DestinationDirectory $DestinationFileName
    Copy-Item $SourceDllPath -Destination $destinationPath -Force
    Write-Host "Synchronized assembly: $destinationPath"
}

function Sync-OptionalArtifact {
    param(
        [string]$SourcePath,
        [string]$DestinationDirectory,
        [string]$DestinationFileName
    )

    if (-not (Test-Path $SourcePath)) {
        return
    }

    if (-not (Test-Path $DestinationDirectory)) {
        New-Item -ItemType Directory -Path $DestinationDirectory | Out-Null
    }

    $destinationPath = Join-Path $DestinationDirectory $DestinationFileName
    try {
        Copy-Item $SourcePath -Destination $destinationPath -Force
        Write-Host "Staged artifact: $destinationPath"
    }
    catch [System.IO.IOException] {
        Write-Warning "Optionales Artefakt konnte nicht geschrieben werden: $destinationPath"
    }
}

function Sync-AssemblyXmlArtifacts {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath,
        [string]$DestinationDirectory
    )

    if (-not (Test-Path $DestinationDirectory)) {
        New-Item -ItemType Directory -Path $DestinationDirectory | Out-Null
    }

    Sync-BuiltAssembly -SourceDllPath $OutputDllPath -DestinationDirectory $DestinationDirectory -DestinationFileName "$AssemblyName.dll"

    $xmlSourcePath = Get-AssemblyXmlSource -ScriptRoot $ScriptRoot -AssemblyName $AssemblyName -OutputDllPath $OutputDllPath
    if (Test-Path $xmlSourcePath) {
        Sync-OptionalArtifact -SourcePath $xmlSourcePath -DestinationDirectory $DestinationDirectory -DestinationFileName "$AssemblyName.xml"
    }
}

function Convert-ToXmlDocTypeName {
    param(
        [Type]$Type
    )

    if ($null -eq $Type) {
        return ""
    }

    if ($Type.IsByRef) {
        return (& ${function:Convert-ToXmlDocTypeName} -Type $Type.GetElementType()) + "@"
    }

    if ($Type.IsArray) {
        return (& ${function:Convert-ToXmlDocTypeName} -Type $Type.GetElementType()) + "[]"
    }

    if ($Type.IsGenericType) {
        $genericDefinitionName = $Type.GetGenericTypeDefinition().FullName
        $tickIndex = $genericDefinitionName.IndexOf('`')
        if ($tickIndex -ge 0) {
            $genericDefinitionName = $genericDefinitionName.Substring(0, $tickIndex)
        }

        $genericArguments = $Type.GetGenericArguments() | ForEach-Object {
            & ${function:Convert-ToXmlDocTypeName} -Type $_
        }

        return "$genericDefinitionName`{$(($genericArguments -join ','))}`"
    }

    return $Type.FullName
}

function Get-XmlDocMemberName {
    param(
        $Member
    )

    if ($Member -is [Type]) {
        return ('T:{0}' -f (& ${function:Convert-ToXmlDocTypeName} -Type $Member))
    }

    if ($Member -is [Reflection.PropertyInfo]) {
        return ('P:{0}.{1}' -f (& ${function:Convert-ToXmlDocTypeName} -Type $Member.DeclaringType), $Member.Name)
    }

    if ($Member -is [Reflection.MethodInfo] -or $Member -is [Reflection.ConstructorInfo]) {
        $memberPrefix = if ($Member -is [Reflection.ConstructorInfo]) { "#ctor" } else { $Member.Name }
        $baseName = ('M:{0}.{1}' -f (& ${function:Convert-ToXmlDocTypeName} -Type $Member.DeclaringType), $memberPrefix)
        $parameters = $Member.GetParameters()

        if ($parameters.Length -eq 0) {
            return $baseName
        }

        $parameterTypes = $parameters | ForEach-Object {
            & ${function:Convert-ToXmlDocTypeName} -Type $_.ParameterType
        }

        return "$baseName($(($parameterTypes -join ',')))"
    }

    return $null
}

function New-AssemblyXmlDoc {
    param(
        [string]$AssemblyPath,
        [string]$XmlPath,
        [string]$AssemblyDisplayName
    )

    function Local-ConvertToXmlDocTypeName {
        param(
            [Type]$Type
        )

        if ($null -eq $Type) {
            return ""
        }

        if ($Type.IsByRef) {
            return (Local-ConvertToXmlDocTypeName -Type $Type.GetElementType()) + "@"
        }

        if ($Type.IsArray) {
            return (Local-ConvertToXmlDocTypeName -Type $Type.GetElementType()) + "[]"
        }

        if ($Type.IsGenericType) {
            return $Type.FullName
        }

        return $Type.FullName
    }

    function Local-GetXmlDocMemberName {
        param(
            $Member
        )

        if ($Member -is [Type]) {
            return ('T:{0}' -f (Local-ConvertToXmlDocTypeName -Type $Member))
        }

        if ($Member -is [Reflection.PropertyInfo]) {
            return ('P:{0}.{1}' -f (Local-ConvertToXmlDocTypeName -Type $Member.DeclaringType), $Member.Name)
        }

        if ($Member -is [Reflection.MethodInfo] -or $Member -is [Reflection.ConstructorInfo]) {
            $memberPrefix = if ($Member -is [Reflection.ConstructorInfo]) { '#ctor' } else { $Member.Name }
            $baseName = ('M:{0}.{1}' -f (Local-ConvertToXmlDocTypeName -Type $Member.DeclaringType), $memberPrefix)
            $parameters = $Member.GetParameters()

            if ($parameters.Length -eq 0) {
                return $baseName
            }

            $parameterTypes = $parameters | ForEach-Object {
                Local-ConvertToXmlDocTypeName -Type $_.ParameterType
            }

            return ($baseName + '(' + ($parameterTypes -join ',') + ')')
        }

        return $null
    }

    $assembly = [Reflection.Assembly]::LoadFrom($AssemblyPath)
    $members = New-Object System.Collections.Generic.List[string]

    foreach ($type in $assembly.GetExportedTypes() | Sort-Object FullName) {
        $typeMemberName = Local-GetXmlDocMemberName -Member $type
        if ($typeMemberName) {
            $members.Add($typeMemberName)
        }

        $bindingFlags = [Reflection.BindingFlags]::Public -bor [Reflection.BindingFlags]::Instance -bor [Reflection.BindingFlags]::Static -bor [Reflection.BindingFlags]::DeclaredOnly

        foreach ($constructor in $type.GetConstructors($bindingFlags)) {
            $memberName = Local-GetXmlDocMemberName -Member $constructor
            if ($memberName) {
                $members.Add($memberName)
            }
        }

        foreach ($method in $type.GetMethods($bindingFlags) | Where-Object { -not $_.IsSpecialName }) {
            $memberName = Local-GetXmlDocMemberName -Member $method
            if ($memberName) {
                $members.Add($memberName)
            }
        }

        foreach ($property in $type.GetProperties($bindingFlags)) {
            $memberName = Local-GetXmlDocMemberName -Member $property
            if ($memberName) {
                $members.Add($memberName)
            }
        }
    }

    $xmlLines = New-Object System.Collections.Generic.List[string]
    $xmlLines.Add('<?xml version="1.0"?>')
    $xmlLines.Add('<doc>')
    $xmlLines.Add('    <assembly>')
    $xmlLines.Add("        <name>$AssemblyDisplayName</name>")
    $xmlLines.Add('    </assembly>')
    $xmlLines.Add('    <members>')

    foreach ($memberName in $members | Sort-Object -Unique) {
        $escapedMemberName = [System.Security.SecurityElement]::Escape($memberName)
        $xmlLines.Add("        <member name=`"$escapedMemberName`" />")
    }

    $xmlLines.Add('    </members>')
    $xmlLines.Add('</doc>')

    [System.IO.File]::WriteAllLines($XmlPath, $xmlLines, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Generated XML documentation: $XmlPath"
}

function Get-AssemblyXmlSource {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath
    )

    if ($AssemblyName -eq "BT_QSC_V3") {
        $generatedXmlPath = Join-Path ([System.IO.Path]::GetTempPath()) ("$AssemblyName-" + [guid]::NewGuid().ToString("N") + ".xml")
        New-AssemblyXmlDoc -AssemblyPath $OutputDllPath -XmlPath $generatedXmlPath -AssemblyDisplayName "QscQsys"
        return $generatedXmlPath
    }

    $candidatePaths = @(
        [System.IO.Path]::ChangeExtension($OutputDllPath, ".xml"),
        (Join-Path $ScriptRoot "BT_Modules\$AssemblyName.xml"),
        (Join-Path $ScriptRoot "Module\SPlsWork\QscQsys.xml")
    ) | Select-Object -Unique

    foreach ($candidatePath in $candidatePaths) {
        if (Test-Path $candidatePath) {
            return $candidatePath
        }
    }

    $generatedXmlPath = Join-Path ([System.IO.Path]::GetTempPath()) ("$AssemblyName-" + [guid]::NewGuid().ToString("N") + ".xml")
    New-AssemblyXmlDoc -AssemblyPath $OutputDllPath -XmlPath $generatedXmlPath -AssemblyDisplayName "QscQsys"
    return $generatedXmlPath
}

function Stage-BtQscV3Output {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath
    )

    if ($AssemblyName -ne "BT_QSC_V3") {
        return
    }

    $stageDir = Join-Path $ScriptRoot "BT_Modules\BT_QSC_V3_Output"
    if (-not (Test-Path $stageDir)) {
        New-Item -ItemType Directory -Path $stageDir | Out-Null
    }

    Sync-BuiltAssembly -SourceDllPath $OutputDllPath -DestinationDirectory $stageDir -DestinationFileName "$AssemblyName.dll"

    $xmlSourcePath = Get-AssemblyXmlSource -ScriptRoot $ScriptRoot -AssemblyName $AssemblyName -OutputDllPath $OutputDllPath

    $optionalArtifacts = @(
        @{ Source = (Join-Path $ScriptRoot "BT_Modules\$AssemblyName.h"); FileName = "$AssemblyName.h" },
        @{ Source = (Join-Path $ScriptRoot "BT_Modules\$AssemblyName.inf"); FileName = "$AssemblyName.inf" },
        @{ Source = $xmlSourcePath; FileName = "$AssemblyName.xml" },
        @{ Source = (Join-Path $ScriptRoot "BT_Modules\$AssemblyName.clz"); FileName = "$AssemblyName.clz" }
    )

    foreach ($artifact in $optionalArtifacts) {
        Sync-OptionalArtifact -SourcePath $artifact.Source -DestinationDirectory $stageDir -DestinationFileName $artifact.FileName
    }
}

function Update-CompiledZipRuntimeDependency {
    param(
        [string]$ZipPath,
        [string]$RuntimeDllPath,
        [string]$RuntimeFileName
    )

    if (-not (Test-Path $ZipPath) -or -not (Test-Path $RuntimeDllPath)) {
        return
    }

    $outerTempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("bt_runtime_outer_" + [guid]::NewGuid().ToString("N"))
    New-Item -ItemType Directory -Path $outerTempDir | Out-Null

    try {
        [System.IO.Compression.ZipFile]::ExtractToDirectory($ZipPath, $outerTempDir)

        Copy-Item $RuntimeDllPath (Join-Path $outerTempDir $RuntimeFileName) -Force

        Get-ChildItem $outerTempDir -Filter *.lpz -File | ForEach-Object {
            $lpzPath = $_.FullName
            $lpzTempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("bt_runtime_lpz_" + [guid]::NewGuid().ToString("N"))
            New-Item -ItemType Directory -Path $lpzTempDir | Out-Null

            try {
                [System.IO.Compression.ZipFile]::ExtractToDirectory($lpzPath, $lpzTempDir)
                Copy-Item $RuntimeDllPath (Join-Path $lpzTempDir $RuntimeFileName) -Force
                Remove-Item $lpzPath -Force
                [System.IO.Compression.ZipFile]::CreateFromDirectory($lpzTempDir, $lpzPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
            }
            finally {
                if (Test-Path $lpzTempDir) {
                    Remove-Item $lpzTempDir -Recurse -Force
                }
            }
        }

        Remove-Item $ZipPath -Force
        [System.IO.Compression.ZipFile]::CreateFromDirectory($outerTempDir, $ZipPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
        Write-Host "Updated compiled package runtime dependency: $ZipPath"
    }
    finally {
        if (Test-Path $outerTempDir) {
            Remove-Item $outerTempDir -Recurse -Force
        }
    }
}

function Update-BtRuntimeDeployArtifacts {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath
    )

    if ($AssemblyName -ne "BT_QSC_V3" -or -not (Test-Path $OutputDllPath)) {
        return
    }

    $runtimeFileName = "$AssemblyName.dll"
    $searchRoots = @(
        (Join-Path $ScriptRoot "BT_Modules"),
        (Join-Path $ScriptRoot "SIMPL")
    )

    foreach ($searchRoot in $searchRoots) {
        if (-not (Test-Path $searchRoot)) {
            continue
        }

        Get-ChildItem $searchRoot -Directory -Filter *_compiled -ErrorAction SilentlyContinue | ForEach-Object {
            Copy-Item $OutputDllPath (Join-Path $_.FullName $runtimeFileName) -Force
            Write-Host "Updated compiled folder runtime dependency: $(Join-Path $_.FullName $runtimeFileName)"
        }

        Get-ChildItem $searchRoot -File -Filter *_compiled.zip -ErrorAction SilentlyContinue | ForEach-Object {
            Update-CompiledZipRuntimeDependency -ZipPath $_.FullName -RuntimeDllPath $OutputDllPath -RuntimeFileName $runtimeFileName
        }
    }
}

function Get-FileMd5Hash {
    param(
        [string]$Path
    )

    if (-not (Test-Path $Path)) {
        return $null
    }

    $md5 = [System.Security.Cryptography.MD5]::Create()
    try {
        $stream = [System.IO.File]::OpenRead($Path)
        try {
            $hashBytes = $md5.ComputeHash($stream)
        }
        finally {
            $stream.Dispose()
        }

        return ([System.BitConverter]::ToString($hashBytes)).Replace('-', '').ToLowerInvariant()
    }
    finally {
        $md5.Dispose()
    }
}

function Ensure-BtQscV3Clz {
    param(
        [string]$ScriptRoot
    )

    $clzPath = Join-Path $ScriptRoot "BT_Modules\BT_QSC_V3.clz"
    if (Test-Path $clzPath) {
        return $clzPath
    }

    $seedCandidates = @(
        (Join-Path $ScriptRoot "BT_Modules\BT_QSC_V3.clz.bak"),
        (Join-Path $ScriptRoot "BT_Modules\BT_QSC_V3_Output\BT_QSC_V3.clz"),
        (Join-Path $ScriptRoot "SIMPL\QscQsys.clz"),
        (Join-Path $ScriptRoot "Module\QscQsys.clz")
    ) | Select-Object -Unique

    foreach ($seedPath in $seedCandidates) {
        if (-not (Test-Path $seedPath)) {
            continue
        }

        Copy-Item $seedPath $clzPath -Force
        Write-Host "Created BT_QSC_V3.clz from seed: $seedPath"
        return $clzPath
    }

    Write-Warning "Keine CLZ-Basis zum Erzeugen von BT_QSC_V3.clz gefunden."
    return $null
}

function Update-QscQsysClz {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath
    )

    if ($AssemblyName -ne "QscQsys") {
        return
    }

    $clzPaths = @(
        (Join-Path $ScriptRoot "SIMPL\QscQsys.clz"),
        (Join-Path $ScriptRoot "Module\QscQsys.clz")
    ) | Select-Object -Unique

    $xmlSourcePath = Get-AssemblyXmlSource -ScriptRoot $ScriptRoot -AssemblyName $AssemblyName -OutputDllPath $OutputDllPath

    foreach ($clzPath in $clzPaths) {
        if (-not (Test-Path $clzPath)) {
            continue
        }

        $tempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("qscqsys_clz_" + [guid]::NewGuid().ToString("N"))
        $tempClzPath = Join-Path ([System.IO.Path]::GetTempPath()) ("qscqsys_clz_source_" + [guid]::NewGuid().ToString("N") + ".clz")
        New-Item -ItemType Directory -Path $tempDir | Out-Null

        try {
            Copy-Item $clzPath $tempClzPath -Force
            [System.IO.Compression.ZipFile]::ExtractToDirectory($tempClzPath, $tempDir)

            Copy-Item $OutputDllPath (Join-Path $tempDir "QscQsys.dll") -Force

            if (Test-Path $xmlSourcePath) {
                Copy-Item $xmlSourcePath (Join-Path $tempDir "QscQsys.xml") -Force
            }

            Remove-Item $clzPath -Force
            [System.IO.Compression.ZipFile]::CreateFromDirectory($tempDir, $clzPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
            Write-Host "Updated CLZ main assembly: $clzPath"
        }
        finally {
            if (Test-Path $tempDir) {
                Remove-Item $tempDir -Recurse -Force
            }

            if (Test-Path $tempClzPath) {
                Remove-Item $tempClzPath -Force
            }
        }
    }
}

function Update-BtQscV3Clz {
    param(
        [string]$ScriptRoot,
        [string]$AssemblyName,
        [string]$OutputDllPath
    )

    if ($AssemblyName -ne "BT_QSC_V3") {
        return
    }

    $clzPath = Ensure-BtQscV3Clz -ScriptRoot $ScriptRoot
    if (-not $clzPath -or -not (Test-Path $clzPath)) {
        Write-Warning "BT_QSC_V3.clz nicht gefunden: $clzPath"
        return
    }

    $backupPath = "$clzPath.bak"
    if (-not (Test-Path $backupPath)) {
        Copy-Item $clzPath $backupPath -Force
    }

    $tempDir = Join-Path ([System.IO.Path]::GetTempPath()) ("btqscv3_clz_" + [guid]::NewGuid().ToString("N"))
    $tempClzPath = Join-Path ([System.IO.Path]::GetTempPath()) ("btqscv3_clz_source_" + [guid]::NewGuid().ToString("N") + ".clz")
    New-Item -ItemType Directory -Path $tempDir | Out-Null

    try {
        Copy-Item $clzPath $tempClzPath -Force
        [System.IO.Compression.ZipFile]::ExtractToDirectory($tempClzPath, $tempDir)

        $legacyDllPath = Join-Path $tempDir "QscQsys.dll"
        if (Test-Path $legacyDllPath) {
            Remove-Item $legacyDllPath -Force
        }

        $legacyXmlPath = Join-Path $tempDir "QscQsys.xml"
        if (Test-Path $legacyXmlPath) {
            Remove-Item $legacyXmlPath -Force
        }

        Copy-Item $OutputDllPath (Join-Path $tempDir "$AssemblyName.dll") -Force

        $xmlSourcePath = Get-AssemblyXmlSource -ScriptRoot $ScriptRoot -AssemblyName $AssemblyName -OutputDllPath $OutputDllPath
        if (Test-Path $xmlSourcePath) {
            Copy-Item $xmlSourcePath (Join-Path $tempDir "$AssemblyName.xml") -Force
        }

        # Update manifest.info: replace filenames and MD5 hashes
        $manifestInfoPath = Join-Path $tempDir "manifest.info"
        if (Test-Path $manifestInfoPath) {
            $manifestContent = [System.IO.File]::ReadAllText($manifestInfoPath)

            $oldDllHash = if ($manifestContent -match 'MainAssembly=QscQsys\.dll:([a-f0-9]+)') { $matches[1] } else { $null }
            $oldXmlHash = if ($manifestContent -match 'MainAssemblyResource=QscQsys\.xml:([a-f0-9]+)') { $matches[1] } else { $null }

            $newDllHash = Get-FileMd5Hash -Path (Join-Path $tempDir "$AssemblyName.dll")
            $newXmlHash = Get-FileMd5Hash -Path (Join-Path $tempDir "$AssemblyName.xml")

            $manifestContent = $manifestContent -replace 'QscQsys\.dll', "$AssemblyName.dll"
            $manifestContent = $manifestContent -replace 'QscQsys\.xml', "$AssemblyName.xml"
            $manifestContent = $manifestContent -replace 'QscQsys\.clz', "$AssemblyName.clz"

            if ($oldDllHash -and $newDllHash) {
                $manifestContent = $manifestContent -replace $oldDllHash, $newDllHash
            }
            if ($oldXmlHash -and $newXmlHash) {
                $manifestContent = $manifestContent -replace $oldXmlHash, $newXmlHash
            }

            [System.IO.File]::WriteAllText($manifestInfoPath, $manifestContent, (New-Object System.Text.UTF8Encoding($false)))
            Write-Host "Updated manifest.info"
        }

        # Update manifest.ser: GZip-compressed JSON with same replacements
        $manifestSerPath = Join-Path $tempDir "manifest.ser"
        if (Test-Path $manifestSerPath) {
            $gzBytes = [System.IO.File]::ReadAllBytes($manifestSerPath)
            $msIn = New-Object System.IO.MemoryStream(,$gzBytes)
            $gzIn = New-Object System.IO.Compression.GZipStream($msIn, [System.IO.Compression.CompressionMode]::Decompress)
            $srIn = New-Object System.IO.StreamReader($gzIn)
            $jsonText = $srIn.ReadToEnd()
            $srIn.Dispose()

            $jsonText = $jsonText -replace 'QscQsys\.dll', "$AssemblyName.dll"
            $jsonText = $jsonText -replace 'QscQsys\.xml', "$AssemblyName.xml"
            $jsonText = $jsonText -replace 'QscQsys\.clz', "$AssemblyName.clz"

            if ($oldDllHash -and $newDllHash) {
                $jsonText = $jsonText -replace $oldDllHash, $newDllHash
            }
            if ($oldXmlHash -and $newXmlHash) {
                $jsonText = $jsonText -replace $oldXmlHash, $newXmlHash
            }

            $msOut = New-Object System.IO.MemoryStream
            $gzOut = New-Object System.IO.Compression.GZipStream($msOut, [System.IO.Compression.CompressionMode]::Compress)
            $swOut = New-Object System.IO.StreamWriter($gzOut, [System.Text.Encoding]::UTF8)
            $swOut.Write($jsonText)
            $swOut.Dispose()
            [System.IO.File]::WriteAllBytes($manifestSerPath, $msOut.ToArray())
            $msOut.Dispose()
            Write-Host "Updated manifest.ser"
        }

        # Rename QscQsys.config to BT_QSC_V3.config and update contents
        $oldConfigPath = Join-Path $tempDir "QscQsys.config"
        $newConfigPath = Join-Path $tempDir "$AssemblyName.config"
        if (Test-Path $oldConfigPath) {
            $configContent = [System.IO.File]::ReadAllText($oldConfigPath)
            $configContent = $configContent -replace '<FriendlyName>QscQsys</FriendlyName>', "<FriendlyName>$AssemblyName</FriendlyName>"
            $configContent = $configContent -replace '<SystemName>QscQsys</SystemName>', "<SystemName>$AssemblyName</SystemName>"
            $configContent = $configContent -replace '<EntryPoint>QscQsys</EntryPoint>', "<EntryPoint>$AssemblyName</EntryPoint>"
            [System.IO.File]::WriteAllText($newConfigPath, $configContent, (New-Object System.Text.UTF8Encoding($false)))
            Remove-Item $oldConfigPath -Force
            Write-Host "Renamed and updated config: $AssemblyName.config"
        }

        Remove-Item $clzPath -Force
        [System.IO.Compression.ZipFile]::CreateFromDirectory($tempDir, $clzPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
        Write-Host "Updated CLZ main assembly: $clzPath"
    }
    finally {
        if (Test-Path $tempDir) {
            Remove-Item $tempDir -Recurse -Force
        }

        if (Test-Path $tempClzPath) {
            Remove-Item $tempClzPath -Force
        }
    }
}

function Get-MSBuildPath {
    $preferredPaths = @(
        "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\17\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\18\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\17\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\18\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\17\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\17\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
    )

    foreach ($path in $preferredPaths) {
        if (Test-Path $path) {
            return $path
        }
    }

    $searchRoot = "C:\Program Files\Microsoft Visual Studio"
    if (Test-Path $searchRoot) {
        $match = Get-ChildItem $searchRoot -Recurse -Filter MSBuild.exe -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -like "*\MSBuild\Current\Bin\MSBuild.exe" } |
            Sort-Object FullName -Descending |
            Select-Object -First 1

        if ($match) {
            return $match.FullName
        }
    }

    throw "MSBuild.exe wurde nicht gefunden. Installiere Visual Studio oder Build Tools mit MSBuild."
}

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectPath = Join-Path $scriptRoot "QscQsys\QscQsys.csproj"

if (-not (Test-Path $projectPath)) {
    throw "Projektdatei nicht gefunden: $projectPath"
}

$msbuildPath = Get-MSBuildPath

Write-Host "MSBuild: $msbuildPath"
Write-Host "Projekt:  $projectPath"
Write-Host "Target:   $Target"
Write-Host "Config:   $Configuration"
Write-Host "Assembly: $AssemblyName"

& $msbuildPath $projectPath /t:$Target /p:Configuration=$Configuration /p:AssemblyName=$AssemblyName /nologo

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$outputDllPath = Join-Path $scriptRoot "QscQsys\bin\$Configuration\$AssemblyName.dll"

if ($Target -ne "Clean") {
    $syncTargets = @(
        @{ Directory = (Join-Path $scriptRoot "Module\SPlsWork"); FileName = "$AssemblyName.dll" }
    )

    if ($AssemblyName -eq "BT_QSC_V3") {
        $syncTargets += @{ Directory = (Join-Path $scriptRoot "BT_Modules"); FileName = "$AssemblyName.dll" }
    }

    foreach ($targetInfo in $syncTargets) {
        Sync-BuiltAssembly -SourceDllPath $outputDllPath -DestinationDirectory $targetInfo.Directory -DestinationFileName $targetInfo.FileName
    }

    if ($AssemblyName -eq "BT_QSC_V3") {
        Sync-AssemblyXmlArtifacts -ScriptRoot $scriptRoot -AssemblyName $AssemblyName -OutputDllPath $outputDllPath -DestinationDirectory (Join-Path $scriptRoot "BT_Modules")
    }

    Update-BtQscV3Clz -ScriptRoot $scriptRoot -AssemblyName $AssemblyName -OutputDllPath $outputDllPath
    Update-QscQsysClz -ScriptRoot $scriptRoot -AssemblyName $AssemblyName -OutputDllPath $outputDllPath
    Stage-BtQscV3Output -ScriptRoot $scriptRoot -AssemblyName $AssemblyName -OutputDllPath $outputDllPath
    Update-BtRuntimeDeployArtifacts -ScriptRoot $scriptRoot -AssemblyName $AssemblyName -OutputDllPath $outputDllPath
}

if ($PublishToSimpl -and $Target -ne "Clean") {
    $simplDir = Join-Path $scriptRoot "SIMPL"
    Sync-BuiltAssembly -SourceDllPath $outputDllPath -DestinationDirectory $simplDir -DestinationFileName "$AssemblyName.dll"
    Write-Host "Published to SIMPL: $(Join-Path $simplDir "$AssemblyName.dll")"
}

exit 0