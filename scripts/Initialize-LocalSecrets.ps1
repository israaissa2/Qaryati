$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

Push-Location $root

try {
    if (-not (Test-Path ".env")) {

        $sql = "Qa1!" + [Convert]::ToHexString(
            [Security.Cryptography.RandomNumberGenerator]::GetBytes(20))

        $redis = [Convert]::ToHexString(
            [Security.Cryptography.RandomNumberGenerator]::GetBytes(24))

        $jwt = [Convert]::ToHexString(
            [Security.Cryptography.RandomNumberGenerator]::GetBytes(32))

        $admin = "Qa1!" + [Convert]::ToHexString(
            [Security.Cryptography.RandomNumberGenerator]::GetBytes(16))

        @"
QARYATI_SQL_PASSWORD=$sql
QARYATI_REDIS_PASSWORD=$redis
QARYATI_JWT_KEY=$jwt
QARYATI_ADMIN_EMAIL=admin@qaryati.test
QARYATI_ADMIN_PASSWORD=$admin
"@ | Set-Content ".env" -Encoding utf8NoBOM
    }

    $values = @{}

    Get-Content ".env" | ForEach-Object {
        if ($_ -match '^([^=]+)=(.*)$') {
            $values[$Matches[1]] = $Matches[2]
        }
    }

    $required = @(
        "QARYATI_SQL_PASSWORD",
        "QARYATI_REDIS_PASSWORD",
        "QARYATI_JWT_KEY",
        "QARYATI_ADMIN_EMAIL",
        "QARYATI_ADMIN_PASSWORD"
    )

    foreach ($name in $required) {
        if ([string]::IsNullOrWhiteSpace($values[$name])) {
            throw "Missing configuration: $name"
        }
    }

    New-Item -ItemType Directory -Force -Path "secrets" | Out-Null

    $secretFiles = @{
        "Jwt__Key" = $values["QARYATI_JWT_KEY"]

        "BootstrapAdmin__Password" =
            $values["QARYATI_ADMIN_PASSWORD"]

        "ConnectionStrings__Qaryati" =
            "Server=sqlserver,1433;Database=Qaryati;User Id=sa;Password=$($values['QARYATI_SQL_PASSWORD']);Encrypt=True;TrustServerCertificate=True"

        "ConnectionStrings__Redis" =
            "redis:6379,password=$($values['QARYATI_REDIS_PASSWORD']),abortConnect=false,connectTimeout=1000,syncTimeout=1000"
    }

    foreach ($item in $secretFiles.GetEnumerator()) {
        Set-Content `
            -Path "secrets/$($item.Key)" `
            -Value $item.Value `
            -NoNewline `
            -Encoding utf8NoBOM
    }

    Write-Host "Local secrets initialized successfully." -ForegroundColor Green
}
finally {
    Pop-Location
}
