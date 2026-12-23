#requires -Version 5.1
[CmdletBinding()]
param([ValidateSet('en','zh-CN')][string]$Language = 'en')
& (Join-Path $PSScriptRoot 'Install.ps1') -Restore -Language $Language
