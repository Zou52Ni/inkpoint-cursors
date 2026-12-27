#requires -Version 5.1
[CmdletBinding()]
param(
    [ValidateSet('en','zh-CN')][string]$Language = 'en',
    [switch]$Restore
)
$ErrorActionPreference = 'Stop'
function Localized($English, $Chinese) {
    if ($Language -eq 'zh-CN') { $Chinese } else { $English }
}

$root = Join-Path $env:LOCALAPPDATA 'Microsoft\Windows\Cursors\Inkpoint'
$backup = Join-Path $root 'previous.json'
$roles = 'Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person'.Split(' ')
$names = $roles + @('', 'Scheme Source')
$kinds = [Microsoft.Win32.RegistryValueKind]

if (-not ('Inkpoint.Native' -as [type])) {
    Add-Type -Namespace Inkpoint -Name Native -MemberDefinition @'
[DllImport("user32.dll", CharSet = CharSet.Unicode)]
public static extern IntPtr LoadCursorFromFile(string file);
[DllImport("user32.dll")]
public static extern bool DestroyCursor(IntPtr cursor);
[DllImport("user32.dll")]
public static extern bool SystemParametersInfoW(uint action, uint param, IntPtr data, uint flags);
[DllImport("user32.dll")]
public static extern bool SetSystemCursor(IntPtr cursor, uint id);
[DllImport("user32.dll")]
public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
'@
}

function Read-Entry($Key, $Name) {
    $value = $Key.GetValue($Name, $null, [Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames)
    $kind = $null
    if ($null -ne $value) { $kind = $Key.GetValueKind($Name).ToString() }
    [pscustomobject]@{ Kind = $kind; Value = $value }
}

function Write-Entry($Key, $Name, $Entry) {
    if ($null -eq $Entry.Kind) { $Key.DeleteValue($Name, $false) }
    else { $Key.SetValue($Name, $Entry.Value, [Microsoft.Win32.RegistryValueKind]$Entry.Kind) }
}

function Set-Entries($Entries) {
    for ($i = 0; $i -lt $names.Count; $i++) {
        Write-Entry $cursors $names[$i] $Entries[$i]
    }
}

function Assert-Backup($Entries) {
    if ($Entries -isnot [array] -or $Entries.Count -ne $names.Count) {
        throw (Localized 'Incomplete backup.' '指针备份不完整。')
    }
    foreach ($entry in $Entries) {
        # Only an explicit null pair means the original registry value was absent.
        if ($null -eq $entry -or $null -eq $entry.PSObject.Properties['Kind'] -or
            $null -eq $entry.PSObject.Properties['Value'] -or
            (($null -eq $entry.Kind) -ne ($null -eq $entry.Value))) {
            throw (Localized 'Invalid cursor backup entry.' '指针备份中的记录无效。')
        }
    }
}

function Assert-InkpointPaths($Paths) {
    foreach ($path in $Paths) {
        if (![IO.Path]::IsPathRooted($path) -or
            ![IO.Path]::GetFullPath($path).StartsWith("$root\", [StringComparison]::OrdinalIgnoreCase)) {
            throw (Localized 'Another scheme uses the name Inkpoint. Save it under a different name first.' '已有其他方案使用 Inkpoint 名称，请先将其另存为其他名称。')
        }
    }
}

function Update-Pointers {
    if (![Inkpoint.Native]::SystemParametersInfoW(87, 0, [IntPtr]::Zero, 2)) {
        throw (Localized 'Windows could not reload the cursors.' 'Windows 无法重新加载指针。')
    }
    # Some Windows builds leave the Person role at its default after SPI_SETCURSORS.
    $person = $cursors.GetValue('Person')
    if ($person -and (Test-Path -LiteralPath $person -PathType Leaf)) {
        $dpi = [Inkpoint.Native]::SetThreadDpiAwarenessContext([IntPtr](-4))
        try {
            $handle = [Inkpoint.Native]::LoadCursorFromFile($person)
            if ($handle -eq [IntPtr]::Zero -or ![Inkpoint.Native]::SetSystemCursor($handle, 32672)) {
                Write-Warning (Localized 'Windows did not refresh Person Select.' 'Windows 未能刷新人员选择指针。')
            }
        } finally {
            if ($dpi -ne [IntPtr]::Zero) { [void][Inkpoint.Native]::SetThreadDpiAwarenessContext($dpi) }
        }
    }
}

if ($Restore) {
    if (!(Test-Path -LiteralPath $backup -PathType Leaf)) {
        throw (Localized 'No previous cursor settings were saved.' '还没有可恢复的指针备份。')
    }
    $saved = Get-Content -LiteralPath $backup -Raw -Encoding UTF8 | ConvertFrom-Json
    Assert-Backup $saved
} else {
    $files = foreach ($role in $roles) {
        $ext = if ($role -in 'AppStarting','Wait') { '.ani' } else { '.cur' }
        Get-Item -LiteralPath (Join-Path $PSScriptRoot "cursors\$role$ext")
    }
    # Different builds get different paths. A failed update cannot replace the active files.
    $hashes = ($files | Get-FileHash -Algorithm SHA256).Hash -join ''
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $id = [BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::ASCII.GetBytes($hashes)), 0, 8).Replace('-', '') }
    finally { $sha.Dispose() }
    $folder = Join-Path $root $id
    [IO.Directory]::CreateDirectory($folder) | Out-Null
    $paths = foreach ($file in $files) {
        $target = Join-Path $folder $file.Name
        Copy-Item -LiteralPath $file.FullName -Destination $target -Force
        $handle = [Inkpoint.Native]::LoadCursorFromFile($target)
        if ($handle -eq [IntPtr]::Zero) {
            throw (Localized "Invalid cursor file $target" "无效的指针文件 $target")
        }
        [void][Inkpoint.Native]::DestroyCursor($handle)
        $target
    }
}

$schemes = $null
$cursors = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey('Control Panel\Cursors')
try {
    $before = foreach ($name in $names) { Read-Entry $cursors $name }
    if (!$Restore) {
        $schemes = $cursors.CreateSubKey('Schemes')
        $previousScheme = Read-Entry $schemes 'Inkpoint'
        if ($null -ne $previousScheme.Kind) {
            Assert-InkpointPaths ($previousScheme.Value -split ',')
        }
        if ($cursors.GetValue('') -eq 'Inkpoint') {
            Assert-InkpointPaths $before[0..($roles.Count - 1)].Value
        } else {
            $before | ConvertTo-Json | Set-Content -LiteralPath $backup -Encoding UTF8
        }
    }
    try {
        if ($Restore) {
            Set-Entries $saved
        } else {
            $schemes.SetValue('Inkpoint', ($paths -join ','), $kinds::ExpandString)
            for ($i = 0; $i -lt $roles.Count; $i++) {
                $cursors.SetValue($roles[$i], $paths[$i], $kinds::ExpandString)
            }
            $cursors.SetValue('', 'Inkpoint', $kinds::String)
            $cursors.SetValue('Scheme Source', 1, $kinds::DWord)
        }
        Update-Pointers
    } catch {
        Set-Entries $before
        if (!$Restore) { Write-Entry $schemes 'Inkpoint' $previousScheme }
        Update-Pointers
        throw
    }
} finally {
    if ($schemes) { $schemes.Close() }
    $cursors.Close()
}
if ($Restore) { Localized 'Previous cursor settings restored.' '已恢复之前的指针设置。' }
else { Localized 'Inkpoint applied. Use Restore.cmd to switch back.' '已应用 Inkpoint。双击 Restore.cmd 可恢复之前的指针。' }
