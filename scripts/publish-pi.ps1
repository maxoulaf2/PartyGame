<#
.SYNOPSIS
    Prépare l'archive d'installation de PartyGame pour un Raspberry Pi.

.DESCRIPTION
    Construit le front (mêmes vérifications que start.ps1), publie le serveur pour linux-arm64 en
    mode autonome (aucun SDK .NET sur le Pi), puis produit artifacts\partygame-linux-arm64-<version>.tar.gz,
    qui contient le serveur, le front, le script install.sh et les packs de packs\ (sur le Pi, ils
    remplacent tous les packs : un pack retiré de packs\ y est supprimé).

    Sur le Pi :
        tar xzf partygame-linux-arm64-<version>.tar.gz
        cd partygame-linux-arm64-<version>
        sudo ./install.sh

.PARAMETER Rebuild
    Reconstruit le front même s'il semble à jour.

.EXAMPLE
    .\scripts\publish-pi.ps1
#>
[CmdletBinding()]
param(
    [switch] $Rebuild
)

$ErrorActionPreference = 'Stop'
$previousEncoding = [Console]::OutputEncoding
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$root = Split-Path -Parent $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'

function Write-Step([string] $message) {
    Write-Host "==> $message" -ForegroundColor Cyan
}

function Stop-Publish([string] $message) {
    Write-Host ''
    Write-Host "Publication impossible : $message" -ForegroundColor Red
    exit 1
}

Push-Location $root
try {
    & (Join-Path $PSScriptRoot 'start.ps1') -BuildOnly -Rebuild:$Rebuild
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    # The date orders the archives, the commit says what they contain.
    $commit = (& git rev-parse --short HEAD 2>$null)
    if ($LASTEXITCODE -ne 0) {
        $commit = 'sans-git'
    }
    elseif (& git status --porcelain) {
        $commit += '-modifie'
    }
    $name = 'partygame-linux-arm64-{0:yyyyMMdd}-{1}' -f (Get-Date), $commit
    $staging = Join-Path $artifacts $name
    $archive = Join-Path $artifacts "$name.tar.gz"

    Write-Step 'Publication du serveur (linux-arm64, autonome)'
    if (Test-Path $staging) {
        Remove-Item -Recurse -Force $staging
    }
    & dotnet publish (Join-Path $root 'src\PartyGame.Server') -c Release -r linux-arm64 --self-contained -o (Join-Path $staging 'app') --nologo -v quiet
    if ($LASTEXITCODE -ne 0) {
        Stop-Publish "dotnet publish a échoué (code $LASTEXITCODE)."
    }
    if (-not (Test-Path (Join-Path $staging 'app\wwwroot\index.html'))) {
        Stop-Publish 'le front est absent de la publication (app\wwwroot\index.html).'
    }

    Write-Step 'Scripts d''installation'
    Copy-Item (Join-Path $PSScriptRoot 'pi\install.sh') $staging
    Copy-Item (Join-Path $PSScriptRoot 'pi\kiosk.sh') $staging

    # The packs of the Pi become a copy of packs/ (install.sh).
    Write-Step 'Packs'
    $packs = @(Get-ChildItem (Join-Path $root 'packs') -Exclude '.gitkeep')
    New-Item -ItemType Directory (Join-Path $staging 'packs') | Out-Null
    $packs | Copy-Item -Destination (Join-Path $staging 'packs') -Recurse
    Write-Host "    $($packs.Count) pack(s) : $(($packs | ForEach-Object Name) -join ', ')"

    Write-Step 'Archive'
    # The tar of Windows records no Unix permissions: install.sh and the server would not be executable.
    & dotnet run (Join-Path $PSScriptRoot 'pi\CreateTarball.cs') -- $staging $archive $name
    if ($LASTEXITCODE -ne 0) {
        Stop-Publish "la création de l'archive a échoué (code $LASTEXITCODE)."
    }
    Remove-Item -Recurse -Force $staging

    $size = '{0:N0} Mo' -f ((Get-Item $archive).Length / 1MB)
    Write-Host ''
    Write-Host "Archive prête : $archive ($size)" -ForegroundColor Green
    Write-Host 'Sur le Pi (voir docs/installation.md) :'
    Write-Host "    scp `"$archive`" <utilisateur>@<ip-du-pi>:"
    Write-Host "    ssh -t <utilisateur>@<ip-du-pi> `"tar xzf $name.tar.gz && cd $name && sudo ./install.sh`""
}
finally {
    Pop-Location
    [Console]::OutputEncoding = $previousEncoding
}
