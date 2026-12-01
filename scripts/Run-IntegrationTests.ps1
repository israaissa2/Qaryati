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

    $env:QARYATI_TEST_ADMIN_EMAIL =
        $values["QARYATI_ADMIN_EMAIL"]

    $env:QARYATI_TEST_ADMIN_PASSWORD =
        $values["QARYATI_ADMIN_PASSWORD"]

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

    Pop-Location
}
