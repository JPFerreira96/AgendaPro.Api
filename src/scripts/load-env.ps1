<#
.SYNOPSIS
  Carrega variáveis de um arquivo .env para a sessão atual do PowerShell.

.DESCRIPTION
  Este script lê pares KEY=VALUE de um arquivo (por padrão `.env`) e define cada
  variável como `$env:KEY` na sessão atual. Linhas em branco e comentários (`#`) são ignorados.

.PARAMETER Path
  Caminho para o arquivo .env (padrão: .env)

.PARAMETER Verbose
  Mostra as chaves carregadas.

.EXAMPLE
  .\scripts\load-env.ps1

.EXAMPLE (especificando arquivo)
  .\scripts\load-env.ps1 -Path .env.example -Verbose
#>

param(
    [string]$Path = ".env",
    [switch]$Verbose
)

if (-not (Test-Path $Path)) {
    Write-Error "Arquivo não encontrado: $Path"
    exit 1
}

Get-Content $Path | ForEach-Object {
    $line = $_.Trim()
    if ([string]::IsNullOrWhiteSpace($line)) { return }
    if ($line.StartsWith('#')) { return }

    # Captura KEY=VALUE (permite '=' no valor)
    if ($line -match '^[\s]*([A-Za-z0-9_]+)[\s]*=[\s]*(.*)$') {
        $key = $matches[1]
        $val = $matches[2].Trim()

        # Remove aspas externas simples ou duplas
        if ((($val.StartsWith('"') -and $val.EndsWith('"')) -or ($val.StartsWith("'") -and $val.EndsWith("'"))) -and $val.Length -ge 2) {
            $val = $val.Substring(1, $val.Length - 2)
        }

        # Define na sessão atual
        Set-Item -Path Env:$key -Value $val | Out-Null

        if ($Verbose) { Write-Host "Set $key = $val" }
    }
    else {
        if ($Verbose) { Write-Warning "Linha ignorada (não KEY=VALUE): $line" }
    }
}

Write-Host "Variáveis carregadas a partir de: $Path" -ForegroundColor Green
