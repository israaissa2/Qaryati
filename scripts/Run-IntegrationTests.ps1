$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

Push-Location $root

try {
    if (-not (Test-Path ".env")) {
        throw "Local .env file is missing."
    }

    $values = @{}

    Get-Content ".env" | ForEach-Object {
        if ($_ -match '^([^=]+)=(.*)$') {
            $values[$Matches[1]] = $Matches[2]
        }
    }

    $required = @(
        "QARYATI_ADMIN_EMAIL",
        "QARYATI_ADMIN_PASSWORD",
        "QARYATI_REDIS_PASSWORD"
    )

    foreach ($name in $required) {
        if ([string]::IsNullOrWhiteSpace($values[$name])) {
            throw "Missing configuration: $name"
        }
    }

    $env:QARYATI_TEST_ADMIN_EMAIL =
        $values["QARYATI_ADMIN_EMAIL"]

    $env:QARYATI_TEST_ADMIN_PASSWORD =
        $values["QARYATI_ADMIN_PASSWORD"]

    $env:QARYATI_TEST_REDIS_CONNECTION =
        "127.0.0.1:16379,password=$($values['QARYATI_REDIS_PASSWORD']),abortConnect=false,connectTimeout=5000,syncTimeout=5000"

    $health = Invoke-RestMethod `
        "http://localhost:8080/health"

    if ($health -ne "Healthy") {
        throw "Qaryati API is not healthy."
    }

    dotnet test tests/Qaryati.IntegrationTests/Qaryati.IntegrationTests.csproj

    if ($LASTEXITCODE -ne 0) {
        throw "Integration tests failed."
    }
}
finally {
    Remove-Item Env:QARYATI_TEST_ADMIN_EMAIL `
        -ErrorAction SilentlyContinue

    Remove-Item Env:QARYATI_TEST_ADMIN_PASSWORD `
        -ErrorAction SilentlyContinue

    Remove-Item Env:QARYATI_TEST_REDIS_CONNECTION `
        -ErrorAction SilentlyContinue

    Pop-Location
}
