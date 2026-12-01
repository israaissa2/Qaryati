using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Qaryati.IntegrationTests.Api;

public sealed class ApiIntegrationTests : IDisposable
{
    private readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("http://localhost:8080"),
        Timeout = TimeSpan.FromSeconds(30)
    };

    [Fact]
    public async Task HealthAndSwagger_AreAvailable()
    {
        using var health = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, health.StatusCode);

        Assert.Equal(
            "Healthy",
            await health.Content.ReadAsStringAsync());

        var swagger = await SendAsync(
            HttpMethod.Get,
            "/swagger/v1/swagger.json",
            HttpStatusCode.OK);

        Assert.True(swagger.GetProperty("paths")
            .TryGetProperty("/api/v1/villages", out _));
    }

    [Fact]
    public async Task AnonymousUser_CanReadButCannotWrite()
    {
        await SendAsync(
            HttpMethod.Get,
            "/api/v1/villages",
            HttpStatusCode.OK);

        await SendAsync(
            HttpMethod.Post,
            "/api/v1/governorates",
            HttpStatusCode.Unauthorized,
            new
            {
                nameAr = "Unauthorized",
                nameEn = "Unauthorized"
            });
    }

    [Fact]
    public async Task VillageWorkflow_EnforcesBusinessRules()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var adminEmail = RequiredEnvironment(
            "QARYATI_TEST_ADMIN_EMAIL");

        var adminPassword = RequiredEnvironment(
            "QARYATI_TEST_ADMIN_PASSWORD");

        var adminToken = await LoginAsync(
            adminEmail, adminPassword);

        // Register a normal reader.

        var readerEmail = $"reader-{suffix}@qaryati.test";
        var readerPassword = $"Qa1!{suffix}";

        var registered = await SendAsync(
            HttpMethod.Post,
            "/api/v1/auth/register",
            HttpStatusCode.Created,
            new
            {
                email = readerEmail,
                password = readerPassword
            });

        var readerId = registered
            .GetProperty("userId").GetString()!;

        Assert.Equal(
            "Reader",
            registered.GetProperty("role").GetString());

        var readerToken = await LoginAsync(
            readerEmail, readerPassword);

        // Reader cannot create governorates.

        await SendAsync(
            HttpMethod.Post,
            "/api/v1/governorates",
            HttpStatusCode.Forbidden,
            new
            {
                nameAr = "Forbidden",
                nameEn = "Forbidden"
            },
            readerToken);

        // Admin promotes reader to editor.

        await SendAsync(
            HttpMethod.Put,
            $"/api/v1/auth/users/{readerId}/role",
            HttpStatusCode.NoContent,
            new { role = "Editor" },
            adminToken);

        // Previous token must be invalidated.

        await SendAsync(
            HttpMethod.Get,
            "/api/v1/auth/me",
            HttpStatusCode.Unauthorized,
            token: readerToken);

        var editorToken = await LoginAsync(
            readerEmail, readerPassword);

        // Create governorate.

        var governorate = await SendAsync(
            HttpMethod.Post,
            "/api/v1/governorates",
            HttpStatusCode.Created,
            new
            {
                nameAr = $"Governorate AR {suffix}",
                nameEn = $"Governorate EN {suffix}"
            },
            adminToken);

        var governorateId = GetId(governorate);

        // Create source.

        var source = await SendAsync(
            HttpMethod.Post,
            "/api/v1/sources",
            HttpStatusCode.Created,
            new
            {
                title = $"Integration Test Source {suffix}",
                publisher = "Test Publisher",
                url = "https://example.org"
            },
            editorToken);

        var sourceId = GetId(source);

        // Create village.

        var village = await SendAsync(
            HttpMethod.Post,
            "/api/v1/villages",
            HttpStatusCode.Created,
            new
            {
                nameAr = $"Village AR {suffix}",
                nameEn = $"Village EN {suffix}",
                governorateId,
                municipality = "Test Municipality",
                latitude = 32.221m,
                longitude = 35.254m,
                locationDescription = "Integration test location"
            },
            editorToken);

        var villageId = GetId(village);

        // Verify Dapper search and pagination.

        var search = await SendAsync(
            HttpMethod.Get,
            $"/api/v1/villages?search={suffix}&page=1&pageSize=10",
            HttpStatusCode.OK);

        Assert.Contains(
            search.GetProperty("items").EnumerateArray(),
            item => GetId(item) == villageId);

        // Create population record.

        var populationPath =
            $"/api/v1/villages/{villageId}/population";

        var populationRequest = new
        {
            year = 2020,
            population = 3500,
            sourceId,
            notes = "Integration test"
        };

        var population = await SendAsync(
            HttpMethod.Post,
            populationPath,
            HttpStatusCode.Created,
            populationRequest,
            editorToken);

        var populationId = GetId(population);

        // Duplicate year and source must be rejected.

        await SendAsync(
            HttpMethod.Post,
            populationPath,
            HttpStatusCode.Conflict,
            populationRequest,
            editorToken);

        // Draft population records are not public.

        var drafts = await SendAsync(
            HttpMethod.Get,
            populationPath,
            HttpStatusCode.OK);

        Assert.Empty(drafts.EnumerateArray());

        // Editors cannot verify their own records.

        await SendAsync(
            HttpMethod.Put,
            $"{populationPath}/{populationId}/review",
            HttpStatusCode.Forbidden,
            new
            {
                status = 1,
                note = "Verification",
                version = GetVersion(population)
            },
            editorToken);

        // Admin verifies the record.
        // ReviewStatus.Verified = 1.

        var verified = await SendAsync(
            HttpMethod.Put,
            $"{populationPath}/{populationId}/review",
            HttpStatusCode.OK,
            new
            {
                status = 1,
                note = "Source verified",
                version = GetVersion(population)
            },
            adminToken);

        var publicRecords = await SendAsync(
            HttpMethod.Get,
            populationPath,
            HttpStatusCode.OK);

        Assert.Single(publicRecords.EnumerateArray());

        // Outdated version must be rejected.

        await SendAsync(
            HttpMethod.Put,
            $"{populationPath}/{populationId}",
            HttpStatusCode.Conflict,
            new
            {
                year = 2020,
                population = 3600,
                sourceId,
                notes = "Outdated update",
                version = GetVersion(population)
            },
            editorToken);

        // Database must protect referenced sources.

        await SendAsync(
            HttpMethod.Delete,
            $"/api/v1/sources/{sourceId}?version={GetVersion(source)}",
            HttpStatusCode.Conflict,
            token: adminToken);

        // Database must protect referenced governorates.

        await SendAsync(
            HttpMethod.Delete,
            $"/api/v1/governorates/{governorateId}?version={GetVersion(governorate)}",
            HttpStatusCode.Conflict,
            token: adminToken);

        // Failed deletion must not create a committed audit entry.

        var sourceHistory = await SendAsync(
            HttpMethod.Get,
            $"/api/v1/audit/Source/{sourceId}",
            HttpStatusCode.OK,
            token: adminToken);

        Assert.DoesNotContain(
            sourceHistory.EnumerateArray(),
            item => item.GetProperty("action").GetString() == "Delete");

        // Verify population audit history.

        var history = await SendAsync(
            HttpMethod.Get,
            $"/api/v1/audit/PopulationRecord/{populationId}",
            HttpStatusCode.OK,
            token: adminToken);

        Assert.Contains(
            history.EnumerateArray(),
            item => item.GetProperty("action").GetString() == "Create");

        Assert.Contains(
            history.EnumerateArray(),
            item => item.GetProperty("action").GetString() == "Review");

        // Remove generated domain data in dependency order.

        await SendAsync(
            HttpMethod.Delete,
            $"{populationPath}/{populationId}?version={GetVersion(verified)}",
            HttpStatusCode.NoContent,
            token: adminToken);

        await SendAsync(
            HttpMethod.Delete,
            $"/api/v1/villages/{villageId}?version={GetVersion(village)}",
            HttpStatusCode.NoContent,
            token: adminToken);

        await SendAsync(
            HttpMethod.Delete,
            $"/api/v1/sources/{sourceId}?version={GetVersion(source)}",
            HttpStatusCode.NoContent,
            token: adminToken);

        await SendAsync(
            HttpMethod.Delete,
            $"/api/v1/governorates/{governorateId}?version={GetVersion(governorate)}",
            HttpStatusCode.NoContent,
            token: adminToken);
    }

    private async Task<string> LoginAsync(
        string email,
        string password)
    {
        var response = await SendAsync(
            HttpMethod.Post,
            "/api/v1/auth/login",
            HttpStatusCode.OK,
            new { email, password });

        return response
            .GetProperty("accessToken").GetString()!;
    }

    private async Task<JsonElement> SendAsync(
        HttpMethod method,
        string path,
        HttpStatusCode expectedStatus,
        object? body = null,
        string? token = null)
    {
        using var request = new HttpRequestMessage(
            method, path);

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (token is not null)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", token);
        }

        using var response =
            await _client.SendAsync(request);

        Assert.True(
            response.StatusCode == expectedStatus,
            $"{method} {path}: expected {(int)expectedStatus}, " +
            $"received {(int)response.StatusCode}");

        if (!response.IsSuccessStatusCode ||
            response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        return await response.Content
            .ReadFromJsonAsync<JsonElement>();
    }

    private static Guid GetId(JsonElement value)
        => value.GetProperty("id").GetGuid();

    private static Guid GetVersion(JsonElement value)
        => value.GetProperty("version").GetGuid();

    private static string RequiredEnvironment(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException(
                $"Missing test configuration: {name}");
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}
