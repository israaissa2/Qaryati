param(
    [ValidateSet("baseline", "optimized")]
    [string]$Phase = "baseline"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot

Push-Location $root

try {
    $baseUrl = "http://localhost:8080"

    $health = Invoke-RestMethod "$baseUrl/health"

    if ($health -ne "Healthy") {
        throw "Qaryati API is not healthy."
    }

    if (-not (Test-Path ".env")) {
        throw "Local .env file is missing."
    }

    $values = @{}

    Get-Content ".env" | ForEach-Object {
        if ($_ -match '^([^=]+)=(.*)$') {
            $values[$Matches[1]] = $Matches[2]
        }
    }

    $loginBody = @{
        email = $values["QARYATI_ADMIN_EMAIL"]
        password = $values["QARYATI_ADMIN_PASSWORD"]
    } | ConvertTo-Json

    $login = Invoke-RestMethod `
        -Uri "$baseUrl/api/v1/auth/login" `
        -Method Post `
        -ContentType "application/json" `
        -Body $loginBody

    $headers = @{
        Authorization = "Bearer $($login.accessToken)"
    }

    Write-Host "Authentication succeeded." -ForegroundColor Green

    $governorates = Invoke-RestMethod `
        "$baseUrl/api/v1/governorates"

    $governorate = $governorates |
        Where-Object {
            $_.nameEn -eq "Qaryati Performance Benchmark"
        } |
        Select-Object -First 1

    if (-not $governorate) {
        $governorate = Invoke-RestMethod `
            -Uri "$baseUrl/api/v1/governorates" `
            -Method Post `
            -Headers $headers `
            -ContentType "application/json" `
            -Body (@{
                nameAr = "Qaryati Performance Benchmark"
                nameEn = "Qaryati Performance Benchmark"
            } | ConvertTo-Json)
    }

    $governorateId = $governorate.id

    function Get-PerformanceVillages {
        $page = 1

        do {
            $url = "$baseUrl/api/v1/villages" +
                "?governorateId=$governorateId" +
                "&page=$page&pageSize=100&sortBy=name"

            $result = Invoke-RestMethod $url

            foreach ($item in $result.items) {
                $item
            }

            $page++
        }
        while ($page -le $result.totalPages)
    }

    $existing = @{}

    foreach ($village in (Get-PerformanceVillages)) {
        $existing[$village.nameEn] = $village
    }

    function Add-PerformanceVillage {
        param([string]$Name)

        if ($existing.ContainsKey($Name)) {
            return $existing[$Name]
        }

        $body = @{
            nameAr = $Name
            nameEn = $Name
            governorateId = $governorateId
            municipality = "Benchmark"
            latitude = 32.221
            longitude = 35.254
            locationDescription = "Synthetic performance test data"
        } | ConvertTo-Json

        $village = Invoke-RestMethod `
            -Uri "$baseUrl/api/v1/villages" `
            -Method Post `
            -Headers $headers `
            -ContentType "application/json" `
            -Body $body

        $existing[$Name] = $village

        return $village
    }

    Write-Host "Preparing 200 read benchmark villages..."

    for ($i = 1; $i -le 200; $i++) {

        $name = "QaryatiPerfRead-{0:D4}" -f $i

        $null = Add-PerformanceVillage -Name $name

        if ($i % 50 -eq 0) {
            Write-Host "Prepared $i / 200 villages."
        }
    }

    Write-Host "Preparing 5 independent write targets..."

    $writeVillages = @()

    for ($i = 1; $i -le 5; $i++) {

        $name = "QaryatiPerfWrite-{0:D4}" -f $i

        $village = Add-PerformanceVillage -Name $name

        $writeVillages += @{
            id = $village.id
            nameAr = $village.nameAr
            nameEn = $village.nameEn
            version = $village.version
        }
    }

    $env:QARYATI_PERF_DATA = @{
        governorateId = $governorateId
        writeVillages = $writeVillages
    } | ConvertTo-Json -Depth 5 -Compress

    $env:QARYATI_PERF_TOKEN = $login.accessToken

    $env:QARYATI_PERF_PHASE = $Phase

    $performancePath = (
        Resolve-Path "performance"
    ).Path

    $apiId = docker compose ps -q api

    if (-not $apiId) {
        throw "API container is not running."
    }

    $network = docker inspect `
        --format '{{range $name, $value := .NetworkSettings.Networks}}{{println $name}}{{end}}' `
        $apiId |
        Select-Object -First 1

    if (-not $network) {
        throw "Docker network was not found."
    }

    foreach ($mode in @("read", "write")) {

        $env:QARYATI_PERF_MODE = $mode

        Write-Host ""
        Write-Host "Running $Phase $mode scenario..." `
            -ForegroundColor Cyan

        docker run --rm `
            --network $network `
            --mount "type=bind,source=$performancePath,target=/work" `
            -e QARYATI_PERF_MODE `
            -e QARYATI_PERF_PHASE `
            -e QARYATI_PERF_TOKEN `
            -e QARYATI_PERF_DATA `
            grafana/k6:1.0.0 `
            run /work/load.js

        if ($LASTEXITCODE -ne 0) {
            throw "Performance test failed: $mode"
        }
    }

    Write-Host "Performance tests completed." `
        -ForegroundColor Green
}
finally {
    foreach ($name in @(
        "QARYATI_PERF_MODE",
        "QARYATI_PERF_PHASE",
        "QARYATI_PERF_TOKEN",
        "QARYATI_PERF_DATA"
    )) {
        Remove-Item "Env:$name" `
            -ErrorAction SilentlyContinue
    }

    Pop-Location
}
