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

    Avec -PiHost et -User, le script fait lui-même ces étapes : il copie l'archive sur le Pi, lance
    install.sh, puis supprime l'archive et le dossier extrait du Pi.

.PARAMETER Rebuild
    Reconstruit le front même s'il semble à jour.

.PARAMETER PiHost
    Adresse IP ou nom du Pi à mettre à jour (par exemple partygame.local).

.PARAMETER User
    Utilisateur SSH du Pi, requis avec -PiHost.

.PARAMETER Password
    Mot de passe SSH et sudo de l'utilisateur. Sans lui, ssh utilise la clé SSH ou demande le mot de passe.

.EXAMPLE
    .\scripts\publish-pi.ps1

.EXAMPLE
    .\scripts\publish-pi.ps1 -PiHost partygame.local -User pi -Password motdepasse
#>
[CmdletBinding()]
param(
    [switch] $Rebuild,
    [string] $PiHost,
    [string] $User,
    [string] $Password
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

if ($PiHost -and -not $User) {
    Stop-Publish '-User est requis avec -PiHost.'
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
    if (-not $PiHost) {
        Write-Host 'Sur le Pi (voir docs/installation.md) :'
        Write-Host "    scp `"$archive`" <utilisateur>@<ip-du-pi>:"
        Write-Host "    ssh -t <utilisateur>@<ip-du-pi> `"tar xzf $name.tar.gz && cd $name && sudo ./install.sh`""
        exit 0
    }

    $target = "$User@$PiHost"
    # accept-new: a first connection would otherwise ask to trust the Pi, a changed key still fails.
    $sshOptions = @('-o', 'StrictHostKeyChecking=accept-new')
    if ($Password) {
        # ssh reads a password only from a terminal or from SSH_ASKPASS: the helper prints it from the environment.
        # Delayed expansion keeps the special characters of cmd (& | < > %) out of the parsing.
        $askPass = Join-Path ([IO.Path]::GetTempPath()) "partygame-askpass-$PID.cmd"
        Set-Content $askPass "@setlocal enabledelayedexpansion`r`n@echo(!PARTYGAME_PI_PASSWORD!" -Encoding ascii
        $env:PARTYGAME_PI_PASSWORD = $Password
        $env:SSH_ASKPASS = $askPass
        $env:SSH_ASKPASS_REQUIRE = 'force'
    }

    Write-Step "Copie de l'archive sur $target"
    & scp @sshOptions $archive "${target}:"
    if ($LASTEXITCODE -ne 0) {
        Stop-Publish "la copie sur le Pi a échoué (code $LASTEXITCODE)."
    }

    Write-Step "Installation sur $target"
    $install = "tar xzf $name.tar.gz && cd $name && sudo {0}./install.sh; status=`$?; cd ~ && rm -rf $name $name.tar.gz; exit `$status"
    if ($Password) {
        # sudo -S reads the password from stdin, so it never appears in a command line on the Pi.
        # Windows PowerShell pipes to native programs in ASCII by default: an accent would become '?'.
        $OutputEncoding = New-Object System.Text.UTF8Encoding $false
        $Password | & ssh @sshOptions $target ($install -f "-S -p '' ")
    }
    else {
        & ssh -t @sshOptions $target ($install -f '')
    }
    if ($LASTEXITCODE -ne 0) {
        Stop-Publish "l'installation sur le Pi a échoué (code $LASTEXITCODE)."
    }
    Write-Host ''
    Write-Host "Pi $PiHost à jour." -ForegroundColor Green
}
finally {
    if ($askPass) {
        Remove-Item $askPass -ErrorAction SilentlyContinue
        Remove-Item Env:PARTYGAME_PI_PASSWORD, Env:SSH_ASKPASS, Env:SSH_ASKPASS_REQUIRE -ErrorAction SilentlyContinue
    }
    Pop-Location
    [Console]::OutputEncoding = $previousEncoding
}
