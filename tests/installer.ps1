#requires -Version 5.1
# Load only the validation functions. Never run the installer or touch the registry.
$ErrorActionPreference = 'Stop'
$installer = Join-Path $PSScriptRoot '..\Install.ps1'
$ast = [scriptblock]::Create([IO.File]::ReadAllText($installer)).Ast
foreach ($node in $ast.EndBlock.Statements) {
    if ($node -is [System.Management.Automation.Language.FunctionDefinitionAst] -and
        $node.Name -in 'Localized', 'Assert-Backup', 'Assert-InkpointPaths') {
        . ([scriptblock]::Create($node.Extent.Text))
    }
}

function Expect-Rejection($Action, $Message) {
    try { & $Action }
    catch {
        if ($_.Exception.Message -like $Message) { return }
        throw
    }
    throw "Expected rejection for $Action"
}

$Language = 'en'
$names = 1..19
$valid = @([pscustomobject]@{Kind='ExpandString'; Value='%SystemRoot%\Cursors\arrow.cur'}) * 17
$valid[1] = [pscustomobject]@{Kind=$null; Value=$null}
$valid += [pscustomobject]@{Kind='String'; Value=''}
$valid += [pscustomobject]@{Kind='DWord'; Value=1}
Assert-Backup ($valid | ConvertTo-Json | ConvertFrom-Json)
Expect-Rejection { Assert-Backup $valid[0..17] } 'Incomplete backup.'
foreach ($bad in @($null, @{}, @{Value=$null}, @{Kind=$null}, @{Kind=$null; Value='file.cur'})) {
    $rows = $valid.Clone()
    $rows[18] = [pscustomobject]$bad
    Expect-Rejection { Assert-Backup $rows } 'Invalid cursor backup entry.'
}

$root = 'C:\Local\Cursors\Inkpoint'
$owned = "$root\ABCDEF0123456789\Arrow.cur"
Assert-InkpointPaths @($owned, "$root\ABCDEF0123456789\Hand.cur")
Expect-Rejection { Assert-InkpointPaths @($owned, 'C:\Local\Cursors\InkpointOther\Hand.cur') } 'Another scheme*'
Expect-Rejection { Assert-InkpointPaths @("$root\..\Other\Hand.cur") } 'Another scheme*'
'Installer validation passed.'
