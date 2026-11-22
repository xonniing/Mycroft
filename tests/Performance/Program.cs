using System.Collections.Concurrent;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;
using Project = Mycroft.Server.Domain.Entities.Workspace.Project;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using Mycroft.Server.Infrastructure.Persistence;

internal static class Program
{
    private const int USER_COUNT = 50;
    private const int TASK_COUNT = 100;
    private const int ENTRIES_PER_USER = 10_000;
    private const int VIRTUAL_USER_COUNT = 30;
    private const int REQUESTS_PER_SECOND_PER_USER = 1;
    private const int WARM_UP_SECONDS = 120;
    private const int MEASUREMENT_SECONDS = 300;
    private const int RUN_COUNT = 3;
    private const int SEED_BATCH_SIZE = 5_000;
    private const string RESULTS_FILE_NAME = "core-tracking-performance-results.json";
    private static int _userCount = USER_COUNT;
    private static int _taskCount = TASK_COUNT;
    private static int _entriesPerUser = ENTRIES_PER_USER;
    private static int _virtualUserCount = VIRTUAL_USER_COUNT;
    private static int _warmUpSeconds = WARM_UP_SECONDS;
    private static int _measurementSeconds = MEASUREMENT_SECONDS;
    private static int _runCount = RUN_COUNT;
    private static bool _smokeMode;

    private static readonly JsonSerializerOptions JSON_OPTIONS = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private static async Task<int> Main(string[] args)
    {
        try
        {
            ConfigureRun(args.Contains("--smoke", StringComparer.Ordinal));
            await RunAsync();
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static void ConfigureRun(bool smokeMode)
    {
        _smokeMode = smokeMode;
        if (!smokeMode)
        {
            return;
        }

        _userCount = 2;
        _taskCount = 4;
        _entriesPerUser = 60;
        _virtualUserCount = 2;
        _warmUpSeconds = 1;
        _measurementSeconds = 10;
        _runCount = 1;
    }

    private static async Task RunAsync()
    {
        string baseConnectionString = RequiredEnvironmentVariable("MYCROFT_TEST_SQLSERVER_CONNECTION_STRING");
        string runnerProfile = RequiredEnvironmentVariable("CORE_TRACKING_PERF_RUNNER_PROFILE");
        string databaseName = $"MycroftPerformance_{Guid.NewGuid():N}";
        SqlConnectionStringBuilder masterConnectionString = new(baseConnectionString)
        {
            InitialCatalog = "master"
        };
        SqlConnectionStringBuilder databaseConnectionString = new(baseConnectionString)
        {
            InitialCatalog = databaseName
        };

        await CreateDatabaseAsync(masterConnectionString.ConnectionString, databaseName);
        try
        {
            PerformanceFixture fixture = await CreateFixtureAsync(databaseConnectionString.ConnectionString);
            using RSA signingKey = RSA.Create(3072);
            string issuer = "mycroft-core-tracking-performance";
            string audience = "mycroft-core-tracking-performance";
            string keyId = "performance-ephemeral-key";
            string signingKeyPem = signingKey.ExportRSAPrivateKeyPem();
            IReadOnlyList<PerformanceUser> users = fixture.Users
                .Select(user => user with { AccessToken = CreateAccessToken(user, fixture.OrganizationId, issuer, audience, keyId, signingKey) })
                .ToArray();
            int port = GetAvailablePort();
            string baseAddress = $"http://127.0.0.1:{port}";
            string serverPath = GetServerAssemblyPath();
            using Process serverProcess = StartServer(
                serverPath,
                databaseConnectionString.ConnectionString,
                baseAddress,
                issuer,
                audience,
                keyId,
                signingKeyPem);

            try
            {
                using HttpClient client = new()
                {
                    BaseAddress = new Uri(baseAddress),
                    Timeout = TimeSpan.FromSeconds(30)
                };
                await WaitForServerAsync(serverProcess, client, users[0].AccessToken);

                List<PerformanceRunResult> runResults = [];
                for (int runNumber = 1; runNumber <= _runCount; runNumber++)
                {
                    await RunLoadWindowAsync(client, users, fixture, _warmUpSeconds, captureSamples: false);
                    PerformanceRunResult runResult = await RunMeasurementAsync(
                        client,
                        users,
                        fixture,
                        runnerProfile,
                        databaseName,
                        runNumber);
                    runResults.Add(runResult);
                    Console.WriteLine(
                        $"Run {runNumber}/{_runCount}: {runResult.Endpoints.Count} endpoints, " +
                        $"{runResult.Endpoints.Sum(endpoint => endpoint.RequestCount)} measured requests, " +
                        $"{(runResult.Passed ? "passed" : "failed")}");
                }

                PerformanceReport report = new(
                    DateTimeOffset.UtcNow,
                    Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local",
                    _smokeMode,
                    runnerProfile,
                    Environment.ProcessorCount,
                    GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
                    _userCount,
                    _taskCount,
                    _entriesPerUser,
                    _virtualUserCount,
                    _virtualUserCount * REQUESTS_PER_SECOND_PER_USER,
                    runResults);
                string resultsPath = Path.GetFullPath(
                    Environment.GetEnvironmentVariable("CORE_TRACKING_PERF_RESULTS_PATH") ?? RESULTS_FILE_NAME);
                await File.WriteAllTextAsync(resultsPath, JsonSerializer.Serialize(report, JSON_OPTIONS));
                Console.WriteLine($"Performance report: {resultsPath}");

                if (runResults.Any(run => !run.Passed))
                {
                    throw new InvalidOperationException("One or more performance runs did not meet the approved thresholds.");
                }
            }
            finally
            {
                if (!serverProcess.HasExited)
                {
                    serverProcess.Kill(entireProcessTree: true);
                    await serverProcess.WaitForExitAsync();
                }
            }
        }
        finally
        {
            await DropDatabaseAsync(masterConnectionString.ConnectionString, databaseName);
        }
    }

    private static async Task<PerformanceFixture> CreateFixtureAsync(string connectionString)
    {
        DbContextOptions<MycroftDbContext> contextOptions = new DbContextOptionsBuilder<MycroftDbContext>()
            .UseSqlServer(connectionString, options => options.EnableRetryOnFailure(maxRetryCount: 5))
            .Options;
        Guid organizationId = Guid.NewGuid();
        DateTime utcNow = DateTime.UtcNow;
        List<PerformanceUser> users = Enumerable.Range(0, _userCount)
            .Select(index => new PerformanceUser(Guid.NewGuid(), index))
            .ToList();
        Guid projectId = Guid.NewGuid();
        List<WorkspaceTask> tasks = Enumerable.Range(0, _taskCount)
            .Select(index => CreateTask(Guid.NewGuid(), projectId, organizationId, users[index % users.Count].Id, index))
            .ToList();

        await using MycroftDbContext context = new(contextOptions);
        await context.Database.MigrateAsync();
        context.Organizations.Add(new Organization(
            organizationId,
            "Core Tracking Performance Organization",
            "performance.example",
            isPersonal: false));
        context.Users.AddRange(users.Select(user => new User(
            user.Id,
            $"perf-{user.Index:D2}@performance.example",
            "performance-test-password-hash",
            $"Performance User {user.Index:D2}",
            organizationId,
            UserRole.Employee,
            AccountType.Corporate)));
        context.Projects.Add(new Project
        {
            Id = projectId,
            Name = "Core Tracking Performance Project",
            OrganizationId = organizationId,
            CreatedAt = utcNow
        });
        context.Tasks.AddRange(tasks);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        await BulkInsertTimeEntriesAsync(connectionString, organizationId, users, tasks, utcNow);

        return new PerformanceFixture(organizationId, users, tasks.Select(task => task.Id).ToArray());
    }

    private static async Task BulkInsertTimeEntriesAsync(
        string connectionString,
        Guid organizationId,
        IReadOnlyList<PerformanceUser> users,
        IReadOnlyList<WorkspaceTask> tasks,
        DateTime utcNow)
    {
        await using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();
        using SqlBulkCopy bulkCopy = new(connection, SqlBulkCopyOptions.CheckConstraints, null)
        {
            DestinationTableName = "[dbo].[TimeEntries]",
            BatchSize = SEED_BATCH_SIZE,
            BulkCopyTimeout = 300
        };
        DataTable batch = CreateTimeEntryDataTable();
        foreach (DataColumn column in batch.Columns)
        {
            bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        }

        for (int userIndex = 0; userIndex < users.Count; userIndex++)
        {
            PerformanceUser user = users[userIndex];
            Guid taskId = tasks[userIndex % tasks.Count].Id;
            for (int batchStart = 0; batchStart < _entriesPerUser; batchStart += SEED_BATCH_SIZE)
            {
                int batchEnd = Math.Min(batchStart + SEED_BATCH_SIZE, _entriesPerUser);
                for (int entryIndex = batchStart; entryIndex < batchEnd; entryIndex++)
                {
                    DateOnly localDate = new DateOnly(2000, 1, 1).AddDays(entryIndex / 6);
                    TimeOnly startTime = new(8 + entryIndex % 6, 0);
                    DateTime startUtc = DateTime.SpecifyKind(localDate.ToDateTime(startTime), DateTimeKind.Utc);
                    TimeEntry entry = TimeEntry.Create(
                        Guid.NewGuid(),
                        taskId,
                        user.Id,
                        organizationId,
                        startUtc,
                        startUtc.AddMinutes(30),
                        utcNow);
                    batch.Rows.Add(
                        entry.Id,
                        entry.TaskId,
                        entry.UserId,
                        entry.OrganizationId,
                        entry.StartTime,
                        entry.EndTime,
                        entry.DurationMinutes,
                        entry.CreatedAt);
                }

                await bulkCopy.WriteToServerAsync(batch);
                batch.Clear();
            }
        }
    }

    private static DataTable CreateTimeEntryDataTable()
    {
        DataTable dataTable = new();
        dataTable.Columns.Add(nameof(TimeEntry.Id), typeof(Guid));
        dataTable.Columns.Add(nameof(TimeEntry.TaskId), typeof(Guid));
        dataTable.Columns.Add(nameof(TimeEntry.UserId), typeof(Guid));
        dataTable.Columns.Add(nameof(TimeEntry.OrganizationId), typeof(Guid));
        dataTable.Columns.Add(nameof(TimeEntry.StartTime), typeof(DateTime));
        dataTable.Columns.Add(nameof(TimeEntry.EndTime), typeof(DateTime));
        dataTable.Columns.Add(nameof(TimeEntry.DurationMinutes), typeof(int));
        dataTable.Columns.Add(nameof(TimeEntry.CreatedAt), typeof(DateTime));
        return dataTable;
    }

    private static WorkspaceTask CreateTask(
        Guid taskId,
        Guid projectId,
        Guid organizationId,
        Guid creatorId,
        int index)
    {
        WorkspaceTask task = new()
        {
            Id = taskId,
            Title = $"Performance Task {index:D3}",
            ProjectId = projectId,
            OrganizationId = organizationId,
            CreatedById = creatorId,
            CreatedAt = DateTime.UtcNow,
            StartDate = DateTime.UtcNow
        };
        task.SetEstimatedHours(8);
        return task;
    }

    private static async Task<PerformanceRunResult> RunMeasurementAsync(
        HttpClient client,
        IReadOnlyList<PerformanceUser> users,
        PerformanceFixture fixture,
        string runnerProfile,
        string databaseName,
        int runNumber)
    {
        List<RequestSample> samples = await RunLoadWindowAsync(
            client,
            users,
            fixture,
            _measurementSeconds,
            captureSamples: true);
        List<EndpointResult> endpointResults = samples
            .GroupBy(sample => sample.Endpoint)
            .Select(group => CreateEndpointResult(group.Key, group.ToArray(), !_smokeMode))
            .OrderBy(result => result.Endpoint, StringComparer.Ordinal)
            .ToList();
        string[] requiredEndpoints =
        [
            "GET /api/v1/time-entries/context",
            "GET /api/v1/time-entries/eligible-tasks",
            "GET /api/v1/time-entries/daily",
            "POST /api/v1/time-entries",
            "POST /api/v1/user-absences"
        ];
        if (endpointResults.Select(result => result.Endpoint).Except(requiredEndpoints).Any()
            || requiredEndpoints.Except(endpointResults.Select(result => result.Endpoint)).Any())
        {
            throw new InvalidOperationException("The benchmark did not collect samples for every required endpoint.");
        }

        bool passed = endpointResults.All(result => result.Passed);
        return new PerformanceRunResult(
            runNumber,
            DateTimeOffset.UtcNow,
            runnerProfile,
            databaseName,
            Environment.ProcessorCount,
            GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
            endpointResults,
            passed);
    }

    private static async Task<List<RequestSample>> RunLoadWindowAsync(
        HttpClient client,
        IReadOnlyList<PerformanceUser> users,
        PerformanceFixture fixture,
        int durationSeconds,
        bool captureSamples)
    {
        using CancellationTokenSource cancellation = new(TimeSpan.FromSeconds(durationSeconds));
        ConcurrentBag<RequestSample> samples = [];
        long operationIndex = 0;
        Task[] workers = Enumerable.Range(0, _virtualUserCount)
            .Select(workerIndex => RunVirtualUserAsync(
                workerIndex,
                client,
                users,
                fixture,
                cancellation.Token,
                captureSamples,
                samples,
                () => Interlocked.Increment(ref operationIndex) - 1))
            .ToArray();
        await Task.WhenAll(workers);
        return samples.ToList();
    }

    private static async Task RunVirtualUserAsync(
        int workerIndex,
        HttpClient client,
        IReadOnlyList<PerformanceUser> users,
        PerformanceFixture fixture,
        CancellationToken cancellationToken,
        bool captureSamples,
        ConcurrentBag<RequestSample> samples,
        Func<long> getOperationIndex)
    {
        PerformanceUser user = users[workerIndex % users.Count];
        while (!cancellationToken.IsCancellationRequested)
        {
            long operationIndex = getOperationIndex();
            RequestDefinition request = CreateRequest(operationIndex, user, fixture);
            using HttpRequestMessage httpRequest = new(request.Method, request.Path)
            {
                Content = request.Content
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", user.AccessToken);

            try
            {
                using HttpResponseMessage response = await client.SendAsync(
                    httpRequest,
                    HttpCompletionOption.ResponseContentRead,
                    cancellationToken);
                _ = await response.Content.ReadAsByteArrayAsync(cancellationToken);
                double? serverDurationMilliseconds = GetServerDurationMilliseconds(response);
                if (captureSamples)
                {
                    int expectedStatusCode = request.Method == HttpMethod.Get
                        ? (int)HttpStatusCode.OK
                        : (int)HttpStatusCode.Created;
                    string? failureReason = response.StatusCode != (HttpStatusCode)expectedStatusCode
                        ? $"Expected HTTP {expectedStatusCode}; got {(int)response.StatusCode}."
                        : serverDurationMilliseconds is null
                            ? $"Missing or invalid Server-Timing header. Response headers: {string.Join(",", response.Headers.Select(header => header.Key))}."
                            : null;
                    samples.Add(new RequestSample(
                        request.Endpoint,
                        serverDurationMilliseconds ?? double.MaxValue,
                        response.StatusCode == (HttpStatusCode)expectedStatusCode && serverDurationMilliseconds.HasValue,
                        (int)response.StatusCode >= 500,
                        (int)response.StatusCode,
                        failureReason));
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                request.Content?.Dispose();
                return;
            }
            catch (HttpRequestException)
            {
                if (captureSamples)
                {
                    samples.Add(new RequestSample(request.Endpoint, double.MaxValue, false, false, 0, "HTTP transport failed."));
                }
            }
            finally
            {
                request.Content?.Dispose();
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(1d / REQUESTS_PER_SECOND_PER_USER), cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private static RequestDefinition CreateRequest(long operationIndex, PerformanceUser user, PerformanceFixture fixture)
    {
        int requestSlot = (int)(operationIndex % 10);
        if (requestSlot < 8)
        {
            int readType = requestSlot % 3;
            return readType switch
            {
                0 => new RequestDefinition(
                    HttpMethod.Get,
                    "/api/v1/time-entries/context",
                    "GET /api/v1/time-entries/context",
                    null),
                1 => new RequestDefinition(
                    HttpMethod.Get,
                    "/api/v1/time-entries/eligible-tasks",
                    "GET /api/v1/time-entries/eligible-tasks",
                    null),
                _ => CreateDailySummaryRequest(user)
            };
        }

        if (requestSlot == 8)
        {
            int sequence = Interlocked.Increment(ref user.TimeEntryWriteCount) - 1;
            DateOnly localDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1000 + sequence);
            DateTime startTime = DateTime.SpecifyKind(localDate.ToDateTime(new TimeOnly(9, 0)), DateTimeKind.Unspecified);
            DateTime endTime = startTime.AddMinutes(30);
            Guid taskId = fixture.TaskIds[sequence % fixture.TaskIds.Count];
            HttpContent content = JsonContent.Create(new
            {
                taskId,
                startTime,
                endTime
            });
            return new RequestDefinition(
                HttpMethod.Post,
                "/api/v1/time-entries",
                "POST /api/v1/time-entries",
                content);
        }

        int absenceSequence = Interlocked.Increment(ref user.AbsenceWriteCount) - 1;
        DateOnly absenceDate = new DateOnly(2006, 1, 1).AddDays(absenceSequence);
        return new RequestDefinition(
            HttpMethod.Post,
            "/api/v1/user-absences",
            "POST /api/v1/user-absences",
            JsonContent.Create(new
            {
                startDate = absenceDate,
                endDate = absenceDate,
                absenceType = "Vacation"
            }));
    }

    private static RequestDefinition CreateDailySummaryRequest(PerformanceUser user)
    {
        int sequence = Interlocked.Increment(ref user.DailyQueryCount) - 1;
        DateOnly localDate = new DateOnly(2000, 1, 1).AddDays(sequence % 1667);
        string date = localDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new RequestDefinition(
            HttpMethod.Get,
            $"/api/v1/time-entries/daily?date={date}",
            "GET /api/v1/time-entries/daily",
            null);
    }

    private static EndpointResult CreateEndpointResult(string endpoint, RequestSample[] samples, bool enforceThreshold)
    {
        double[] durations = samples.Select(sample => sample.DurationMilliseconds).Order().ToArray();
        int requestCount = samples.Length;
        int failedRequests = samples.Count(sample => !sample.IsSuccessful);
        int serverErrors = samples.Count(sample => sample.IsServerError);
        double serverErrorPercent = (double)serverErrors / requestCount * 100;
        double p50 = GetPercentile(durations, 0.50);
        double p95 = GetPercentile(durations, 0.95);
        double threshold = endpoint.StartsWith("GET ", StringComparison.Ordinal) ? 300 : 600;
        Dictionary<string, int> statusCounts = samples
            .GroupBy(sample => sample.StatusCode.ToString(CultureInfo.InvariantCulture))
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        Dictionary<string, int> failureReasons = samples
            .Where(sample => sample.FailureReason is not null)
            .GroupBy(sample => sample.FailureReason!, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        bool passed = requestCount > 0
            && failedRequests == 0
            && serverErrorPercent < 1
            && (!enforceThreshold || p95 < threshold);
        return new EndpointResult(
            endpoint,
            requestCount,
            failedRequests,
            serverErrors,
            serverErrorPercent,
            statusCounts,
            failureReasons,
            p50,
            p95,
            durations[^1],
            threshold,
            passed);
    }

    private static double GetPercentile(double[] sortedValues, double percentile)
    {
        if (sortedValues.Length == 0)
        {
            return double.MaxValue;
        }

        int index = (int)Math.Ceiling(percentile * sortedValues.Length) - 1;
        return sortedValues[Math.Clamp(index, 0, sortedValues.Length - 1)];
    }

    private static double? GetServerDurationMilliseconds(HttpResponseMessage response)
    {
        if (!response.Headers.TryGetValues("Server-Timing", out IEnumerable<string>? values))
        {
            return null;
        }

        string? durationValue = values
            .SelectMany(value => value.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            .FirstOrDefault(value => value.StartsWith("dur=", StringComparison.Ordinal));
        return durationValue is not null
            && double.TryParse(
                durationValue.AsSpan("dur=".Length),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double duration)
            ? duration
            : null;
    }

    private static string CreateAccessToken(
        PerformanceUser user,
        Guid organizationId,
        string issuer,
        string audience,
        string keyId,
        RSA signingKey)
    {
        RsaSecurityKey securityKey = new(signingKey) { KeyId = keyId };
        SigningCredentials credentials = new(securityKey, SecurityAlgorithms.RsaSha256);
        Claim[] claims =
        [
            new Claim("UserId", user.Id.ToString()),
            new Claim("OrganizationId", organizationId.ToString()),
            new Claim("Role", ((byte)UserRole.Employee).ToString(CultureInfo.InvariantCulture)),
            new Claim("AccountType", ((byte)AccountType.Corporate).ToString(CultureInfo.InvariantCulture))
        ];
        JwtSecurityToken token = new(
            issuer,
            audience,
            claims,
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            credentials);
        token.Header[JwtHeaderParameterNames.Kid] = keyId;
        token.Header[JwtHeaderParameterNames.Typ] = "JWT";
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static Process StartServer(
        string serverPath,
        string connectionString,
        string baseAddress,
        string issuer,
        string audience,
        string keyId,
        string signingKeyPem)
    {
        ProcessStartInfo startInfo = new("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(serverPath)!
        };
        startInfo.ArgumentList.Add(serverPath);
        Console.WriteLine($"Starting API from {serverPath}");
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
        startInfo.Environment["ASPNETCORE_URLS"] = baseAddress;
        startInfo.Environment["ConnectionStrings__DefaultConnection"] = connectionString;
        startInfo.Environment["TimeTracking__TimeZoneId"] = "UTC";
        startInfo.Environment["AttachmentStorage__DirectoryPath"] = Path.Combine(Path.GetTempPath(), "mycroft-perf-attachments");
        startInfo.Environment["Authentication__Jwt__Issuer"] = issuer;
        startInfo.Environment["Authentication__Jwt__Audience"] = audience;
        startInfo.Environment["Authentication__Jwt__ActiveKeyId"] = keyId;
        startInfo.Environment["Authentication__Jwt__ActivePrivateKeyPem"] = signingKeyPem;
        startInfo.Environment["CORE_TRACKING_PERF_ENABLE_SERVER_TIMING"] = "true";

        Process process = new() { StartInfo = startInfo, EnableRaisingEvents = true };
        process.Start();
        _ = process.StandardOutput.ReadToEndAsync();
        _ = process.StandardError.ReadToEndAsync();
        return process;
    }

    private static async Task WaitForServerAsync(Process serverProcess, HttpClient client, string accessToken)
    {
        using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(60));
        while (!timeout.IsCancellationRequested)
        {
            if (serverProcess.HasExited)
            {
                throw new InvalidOperationException($"The API process exited before becoming ready (code {serverProcess.ExitCode}).");
            }

            using HttpRequestMessage request = new(HttpMethod.Get, "/api/v1/time-entries/context");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            try
            {
                using HttpResponseMessage response = await client.SendAsync(request, timeout.Token);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), timeout.Token);
        }

        throw new TimeoutException("The API did not become ready within 60 seconds.");
    }

    private static string GetServerAssemblyPath()
    {
        string? configuredPath = Environment.GetEnvironmentVariable("MYCROFT_SERVER_DLL");
        if (!string.IsNullOrWhiteSpace(configuredPath))
        {
            return Path.GetFullPath(configuredPath);
        }

        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Mycroft.slnx")))
        {
            directory = directory.Parent;
        }

        if (directory is null)
        {
            throw new DirectoryNotFoundException("Could not locate the Mycroft repository root.");
        }

        string configuration = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar)).Parent?.Name
            ?? "Release";
        return Path.Combine(directory.FullName, "Mycroft.Server", "bin", configuration, "net10.0", "Mycroft.Server.dll");
    }

    private static int GetAvailablePort()
    {
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private static string RequiredEnvironmentVariable(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException($"Environment variable {name} is required.");
    }

    private static async Task CreateDatabaseAsync(string masterConnectionString, string databaseName)
    {
        await using SqlConnection connection = new(masterConnectionString);
        await connection.OpenAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE [{databaseName}]";
        await command.ExecuteNonQueryAsync();
    }

    private static async Task DropDatabaseAsync(string masterConnectionString, string databaseName)
    {
        await using SqlConnection connection = new(masterConnectionString);
        await connection.OpenAsync();
        await using SqlCommand command = connection.CreateCommand();
        command.CommandText = $"ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{databaseName}]";
        await command.ExecuteNonQueryAsync();
    }

    private sealed record PerformanceFixture(Guid OrganizationId, IReadOnlyList<PerformanceUser> Users, IReadOnlyList<Guid> TaskIds);

    private sealed record RequestDefinition(HttpMethod Method, string Path, string Endpoint, HttpContent? Content);

    private sealed record RequestSample(
        string Endpoint,
        double DurationMilliseconds,
        bool IsSuccessful,
        bool IsServerError,
        int StatusCode,
        string? FailureReason);

    private sealed record EndpointResult(
        string Endpoint,
        int RequestCount,
        int FailedRequests,
        int ServerErrors,
        double ServerErrorPercent,
        IReadOnlyDictionary<string, int> StatusCounts,
        IReadOnlyDictionary<string, int> FailureReasons,
        double P50Milliseconds,
        double P95Milliseconds,
        double MaximumMilliseconds,
        double ThresholdMilliseconds,
        bool Passed);

    private sealed record PerformanceRunResult(
        int RunNumber,
        DateTimeOffset CompletedAtUtc,
        string RunnerProfile,
        string DatabaseName,
        int ProcessorCount,
        long AvailableMemoryBytes,
        IReadOnlyList<EndpointResult> Endpoints,
        bool Passed);

    private sealed record PerformanceReport(
        DateTimeOffset CreatedAtUtc,
        string CommitSha,
        bool IsSmokeRun,
        string RunnerProfile,
        int ProcessorCount,
        long AvailableMemoryBytes,
        int UserCount,
        int TaskCount,
        int EntriesPerUser,
        int VirtualUserCount,
        int MaximumRequestsPerSecond,
        IReadOnlyList<PerformanceRunResult> Runs);

    private sealed record PerformanceUser(Guid Id, int Index)
    {
        public string AccessToken { get; init; } = string.Empty;
        public int DailyQueryCount;
        public int TimeEntryWriteCount;
        public int AbsenceWriteCount;
    }
}