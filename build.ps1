# Rebuild the cursor pack with the .NET Framework compiler shipped with Windows.
$ErrorActionPreference='Stop'
$fw=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$exe=Join-Path $env:TEMP ("Inkpoint-" + [guid]::NewGuid().ToString('N') + '.exe')
Push-Location -LiteralPath $PSScriptRoot
try {
    & "$fw\csc.exe" /nologo /optimize+ /codepage:65001 /out:$exe /r:"$fw\WPF\PresentationCore.dll" /r:"$fw\WPF\WindowsBase.dll" /r:"$fw\System.Xaml.dll" src\Inkpoint.cs src\Web.cs src\Preview.cs
    if ($LASTEXITCODE) { throw 'Could not compile the cursor generator.' }
    & $exe
    if ($LASTEXITCODE) { throw 'The generator failed.' }
} finally {
    Pop-Location
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe }
}
