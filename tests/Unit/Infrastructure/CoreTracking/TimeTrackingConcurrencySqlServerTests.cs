using System.Data.Common;
using FluentAssertions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mycroft.Server.Application.Contracts.CoreTracking;
using Mycroft.Server.Application.Ports.CoreTracking;
using Mycroft.Server.Domain.Entities.CoreTracking;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;
using Mycroft.Server.Infrastructure;
using Mycroft.Server.Infrastructure.Persistence;
using Project = Mycroft.Server.Domain.Entities.Workspace.Project;
using WorkspaceTask = Mycroft.Server.Domain.Entities.Workspace.Task;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;
using Xunit;

namespace Mycroft.Server.UnitTests.Infrastructure.CoreTracking;

public sealed class TimeTrackingConcurrencySqlServerTests
{
    private const string CONNECTION_STRING_ENVIRONMENT_VARIABLE = "MYCROFT_TEST_SQLSERVER_CONNECTION_STRING";

    [SqlServerFact]
    public async Task AddAsync_ShouldRejectOneOfTwoConcurrentOverlappingEntries()
    {
        string connectionString = Environment.GetEnvironmentVariable(CONNECTION_STRING_ENVIRONMENT_VARIABLE)!;
        string databaseName = $"MycroftTrackingTests_{Guid.NewGuid():N}";
        SqlConnectionStringBuilder masterConnectionString = new(connectionString)
        {
            InitialCatalog = "master"
        };
        await CreateDatabaseAsync(masterConnectionString.ConnectionString, databaseName);

        try
        {
            SqlConnectionStringBuilder isolatedConnectionString = new(connectionString)
            {
                InitialCatalog = databaseName
            };
            DbContextOptions<MycroftDbContext> contextOptions = new DbContextOptionsBuilder<MycroftDbContext>()
                .UseSqlServer(isolatedConnectionString.ConnectionString)
                .Options;

            await using (MycroftDbContext migrationContext = new(contextOptions))
            {
                await migrationContext.Database.MigrateAsync();
                await SeedDatabaseAsync(migrationContext);
            }

            ServiceProvider serviceProvider = CreateServiceProvider(isolatedConnectionString.ConnectionString);
            await using (serviceProvider)
            {
                await using AsyncServiceScope firstScope = serviceProvider.CreateAsyncScope();
                await using AsyncServiceScope secondScope = serviceProvider.CreateAsyncScope();
                MycroftDbContext firstContext = firstScope.ServiceProvider.GetRequiredService<MycroftDbContext>();
                MycroftDbContext secondContext = secondScope.ServiceProvider.GetRequiredService<MycroftDbContext>();
                await firstContext.Database.OpenConnectionAsync();
                await secondContext.Database.OpenConnectionAsync();

                SqlConnection firstConnection = (SqlConnection)firstContext.Database.GetDbConnection();
                SqlConnection secondConnection = (SqlConnection)secondContext.Database.GetDbConnection();
                firstConnection.ClientConnectionId.Should().NotBe(secondConnection.ClientConnectionId);

                ITimeEntryRepository firstRepository = firstScope.ServiceProvider.GetRequiredService<ITimeEntryRepository>();
                ITimeEntryRepository secondRepository = secondScope.ServiceProvider.GetRequiredService<ITimeEntryRepository>();
                (Guid userId, Guid organizationId, Guid taskId) = await GetSeedIdentifiersAsync(firstContext);
                DateTime intervalEnd = DateTime.UtcNow.AddMinutes(-30);
                DateTime intervalStart = intervalEnd.AddHours(-1);
                DateOnly localDate = DateOnly.FromDateTime(intervalStart);
                TimeEntry firstEntry = CreateEntry(Guid.NewGuid(), taskId, userId, organizationId, intervalStart, intervalEnd);
                TimeEntry secondEntry = CreateEntry(Guid.NewGuid(), taskId, userId, organizationId, intervalStart, intervalEnd);
                using Barrier startBarrier = new(2);

                Task<DomainRuleException?> firstAttempt = AddAfterBarrierAsync(
                    firstRepository,
                    firstEntry,
                    localDate,
                    startBarrier);
                Task<DomainRuleException?> secondAttempt = AddAfterBarrierAsync(
                    secondRepository,
                    secondEntry,
                    localDate,
                    startBarrier);
                DomainRuleException?[] outcomes = await Task.WhenAll(firstAttempt, secondAttempt);

                outcomes.Count(outcome => outcome is null).Should().Be(1);
                outcomes.Count(outcome => outcome is not null).Should().Be(1);
                int savedEntryCount = await firstContext.TimeEntries
                    .CountAsync(entry => entry.UserId == userId && entry.OrganizationId == organizationId);
                savedEntryCount.Should().Be(1);
            }
        }
        finally
        {
            await DropDatabaseAsync(masterConnectionString.ConnectionString, databaseName);
        }
    }

    [SqlServerFact]
    public async Task Repositories_ShouldEnforceTenantAndInclusiveDateCriteria()
    {
        string connectionString = Environment.GetEnvironmentVariable(CONNECTION_STRING_ENVIRONMENT_VARIABLE)!;
        string databaseName = $"MycroftTrackingTests_{Guid.NewGuid():N}";
        SqlConnectionStringBuilder masterConnectionString = new(connectionString)
        {
            InitialCatalog = "master"
        };
        await CreateDatabaseAsync(masterConnectionString.ConnectionString, databaseName);

        try
        {
            SqlConnectionStringBuilder isolatedConnectionString = new(connectionString)
            {
                InitialCatalog = databaseName
            };
            DbContextOptions<MycroftDbContext> contextOptions = new DbContextOptionsBuilder<MycroftDbContext>()
                .UseSqlServer(isolatedConnectionString.ConnectionString)
                .Options;
            DateOnly localDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3));
            DateTime dayStartUtc = DateTime.SpecifyKind(localDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            Guid otherOrganizationId = Guid.NewGuid();
            Guid otherUserId = Guid.NewGuid();
            Guid otherProjectId = Guid.NewGuid();
            Guid otherTaskId = Guid.NewGuid();
            Guid sameOrganizationOtherUserId = Guid.NewGuid();
            Guid eligibleEntryId = Guid.NewGuid();
            Guid outsideEntryId = Guid.NewGuid();
            Guid otherUserEntryId = Guid.NewGuid();
            Guid otherOrganizationEntryId = Guid.NewGuid();
            Guid absenceId = Guid.NewGuid();
            Guid seedOrganizationId = Guid.Empty;
            Guid seedUserId = Guid.Empty;
            Guid seedTaskId = Guid.Empty;

            await using (MycroftDbContext migrationContext = new(contextOptions))
            {
                await migrationContext.Database.MigrateAsync();
                await SeedDatabaseAsync(migrationContext);

                User user = await migrationContext.Users.SingleAsync();
                WorkspaceTask seedTask = await migrationContext.Tasks.SingleAsync();
                seedOrganizationId = user.OrganizationId;
                seedUserId = user.Id;
                seedTaskId = seedTask.Id;
                DateTime utcNow = DateTime.UtcNow;
                migrationContext.Users.Add(new User(
                    sameOrganizationOtherUserId,
                    $"{sameOrganizationOtherUserId:N}@core-tracking-test.example",
                    "test-password-hash",
                    "Other Tracking Test User",
                    user.OrganizationId));
                migrationContext.Organizations.Add(new Organization(
                    otherOrganizationId,
                    "Other Tracking Test Organization",
                    "other-core-tracking-test.example",
                    isPersonal: false));
                migrationContext.Users.Add(new User(
                    otherUserId,
                    $"{otherUserId:N}@other-core-tracking-test.example",
                    "test-password-hash",
                    "Other Organization Test User",
                    otherOrganizationId));
                migrationContext.Projects.Add(new Project
                {
                    Id = otherProjectId,
                    Name = "Other Tracking Test Project",
                    OrganizationId = otherOrganizationId,
                    CreatedAt = utcNow
                });
                migrationContext.Tasks.AddRange(
                    CreateTask(Guid.NewGuid(), seedTask.ProjectId, user.OrganizationId, user.Id, "In progress", WorkspaceTaskStatus.InProgress),
                    CreateTask(Guid.NewGuid(), seedTask.ProjectId, user.OrganizationId, user.Id, "In review", WorkspaceTaskStatus.InReview),
                    CreateTask(Guid.NewGuid(), seedTask.ProjectId, user.OrganizationId, user.Id, "Blocked", WorkspaceTaskStatus.Blocked),
                    CreateTask(Guid.NewGuid(), seedTask.ProjectId, user.OrganizationId, user.Id, "Done", WorkspaceTaskStatus.Done),
                    CreateTask(Guid.NewGuid(), seedTask.ProjectId, user.OrganizationId, user.Id, "Deleted", WorkspaceTaskStatus.ToDo, isDeleted: true));
                migrationContext.Tasks.Add(CreateTask(
                    otherTaskId,
                    otherProjectId,
                    otherOrganizationId,
                    otherUserId,
                    "Other organization task",
                    WorkspaceTaskStatus.ToDo));
                migrationContext.TimeEntries.AddRange(
                    CreateEntry(eligibleEntryId, seedTask.Id, user.Id, user.OrganizationId, dayStartUtc.AddHours(-1), dayStartUtc.AddHours(1)),
                    CreateEntry(outsideEntryId, seedTask.Id, user.Id, user.OrganizationId, dayStartUtc.AddHours(-3), dayStartUtc.AddHours(-2)),
                    CreateEntry(otherUserEntryId, seedTask.Id, sameOrganizationOtherUserId, user.OrganizationId, dayStartUtc.AddHours(1), dayStartUtc.AddHours(2)),
                    CreateEntry(otherOrganizationEntryId, otherTaskId, otherUserId, otherOrganizationId, dayStartUtc.AddHours(1), dayStartUtc.AddHours(2)));
                migrationContext.UserAbsences.AddRange(
                    UserAbsence.Create(
                        absenceId,
                        user.Id,
                        user.OrganizationId,
                        localDate,
                        localDate.AddDays(1),
                        AbsenceType.Vacation,
                        utcNow),
                    UserAbsence.Create(
                        Guid.NewGuid(),
                        sameOrganizationOtherUserId,
                        user.OrganizationId,
                        localDate,
                        localDate.AddDays(1),
                        AbsenceType.SickLeave,
                        utcNow));
                await migrationContext.SaveChangesAsync();
            }

            await using ServiceProvider serviceProvider = CreateServiceProvider(isolatedConnectionString.ConnectionString);
            await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
            ITrackingTaskReadRepository trackingTaskRepository = scope.ServiceProvider
                .GetRequiredService<ITrackingTaskReadRepository>();
            ITimeTrackingReadRepository timeTrackingReadRepository = scope.ServiceProvider
                .GetRequiredService<ITimeTrackingReadRepository>();
            ITimeZoneProvider timeZoneProvider = scope.ServiceProvider.GetRequiredService<ITimeZoneProvider>();
            IUserAbsenceRepository userAbsenceRepository = scope.ServiceProvider.GetRequiredService<IUserAbsenceRepository>();
            ITimeEntryRepository timeEntryRepository = scope.ServiceProvider.GetRequiredService<ITimeEntryRepository>();
            timeZoneProvider.TimeZoneId.Should().Be("UTC");

            IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.TrackingTaskDto> eligibleTasks =
                await trackingTaskRepository.GetEligibleTasksAsync(seedOrganizationId);
            eligibleTasks.Select(task => task.Status).Should().BeEquivalentTo("ToDo", "InProgress", "InReview", "Blocked");
            eligibleTasks.Select(task => task.Title).Should().NotContain("Done", "Deleted", "Other organization task");

            IReadOnlyList<Mycroft.Server.Application.Contracts.CoreTracking.DailyTimeEntryDto> entries =
                await timeTrackingReadRepository.GetEntriesIntersectingAsync(
                    seedUserId,
                    seedOrganizationId,
                    dayStartUtc,
                    dayStartUtc.AddDays(1));
            entries.Should().ContainSingle().Which.Id.Should().Be(eligibleEntryId);

            MonthlyTimeTrackingReadModel monthlyReadModel = await timeTrackingReadRepository.GetMonthlyReadModelAsync(
                seedUserId,
                seedOrganizationId,
                dayStartUtc.AddDays(-1),
                dayStartUtc.AddDays(2),
                localDate.AddDays(-1),
                localDate.AddDays(2));
            monthlyReadModel.Entries.Should().ContainSingle().Which.Should().BeEquivalentTo(
                new TimeTrackingInterval(dayStartUtc.AddHours(-1), dayStartUtc.AddHours(1)));
            monthlyReadModel.Absences.Should().ContainSingle().Which.Should().BeEquivalentTo(
                new TimeTrackingAbsenceRange(localDate, localDate.AddDays(1)));

            UserAbsenceDto? absenceOnFirstDate = await timeTrackingReadRepository.GetAbsenceForDateAsync(
                seedUserId,
                seedOrganizationId,
                localDate);
            UserAbsenceDto? absenceOnInclusiveEndDate = await timeTrackingReadRepository.GetAbsenceForDateAsync(
                seedUserId,
                seedOrganizationId,
                localDate.AddDays(1));
            UserAbsenceDto? absenceBeforeRange = await timeTrackingReadRepository.GetAbsenceForDateAsync(
                seedUserId,
                seedOrganizationId,
                localDate.AddDays(-1));
            UserAbsenceDto? absenceFromOtherTenant = await timeTrackingReadRepository.GetAbsenceForDateAsync(
                seedUserId,
                otherOrganizationId,
                localDate);
            absenceOnFirstDate!.Id.Should().Be(absenceId);
            absenceOnInclusiveEndDate!.Id.Should().Be(absenceId);
            absenceBeforeRange.Should().BeNull();
            absenceFromOtherTenant.Should().BeNull();

            UserAbsence overlappingAbsence = UserAbsence.Create(
                Guid.NewGuid(),
                seedUserId,
                seedOrganizationId,
                localDate.AddDays(1),
                localDate.AddDays(2),
                AbsenceType.SickLeave,
                DateTime.UtcNow);
            Func<Task> createOverlappingAbsence = () => userAbsenceRepository.AddAsync(overlappingAbsence);
            await createOverlappingAbsence.Should().ThrowAsync<DomainRuleException>();

            TimeEntry entryDuringAbsence = CreateEntry(
                Guid.NewGuid(),
                eligibleTasks.Single(task => task.Status == "ToDo").Id,
                seedUserId,
                seedOrganizationId,
                dayStartUtc.AddDays(1).AddHours(10),
                dayStartUtc.AddDays(1).AddHours(11));
            Func<Task> createEntryDuringAbsence = () => timeEntryRepository.AddAsync(
                entryDuringAbsence,
                localDate.AddDays(1),
                localDate.AddDays(1));
            await createEntryDuringAbsence.Should().ThrowAsync<DomainRuleException>();
        }
        finally
        {
            await DropDatabaseAsync(masterConnectionString.ConnectionString, databaseName);
        }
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

    private static async Task SeedDatabaseAsync(MycroftDbContext context)
    {
        Guid organizationId = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        Guid projectId = Guid.NewGuid();
        DateTime utcNow = DateTime.UtcNow;

        context.Organizations.Add(new Organization(
            organizationId,
            "Core Tracking Test Organization",
            "core-tracking-test.example",
            isPersonal: false));
        context.Users.Add(new User(
            userId,
            $"{userId:N}@core-tracking-test.example",
            "test-password-hash",
            "Core Tracking Test User",
            organizationId));
        context.Projects.Add(new Project
        {
            Id = projectId,
            Name = "Core Tracking Test Project",
            OrganizationId = organizationId,
            CreatedAt = utcNow
        });

        WorkspaceTask task = new()
        {
            Id = Guid.NewGuid(),
            Title = "Core Tracking Test Task",
            ProjectId = projectId,
            OrganizationId = organizationId,
            CreatedById = userId,
            CreatedAt = utcNow,
            StartDate = utcNow
        };
        task.SetEstimatedHours(1);
        context.Tasks.Add(task);

        await context.SaveChangesAsync();
    }

    private static WorkspaceTask CreateTask(
        Guid taskId,
        Guid projectId,
        Guid organizationId,
        Guid creatorId,
        string title,
        WorkspaceTaskStatus status,
        bool isDeleted = false)
    {
        WorkspaceTask task = new()
        {
            Id = taskId,
            Title = title,
            ProjectId = projectId,
            OrganizationId = organizationId,
            CreatedById = creatorId,
            CreatedAt = DateTime.UtcNow,
            StartDate = DateTime.UtcNow
        };
        task.SetEstimatedHours(1);
        task.SetInitialStatus(status, status == WorkspaceTaskStatus.Blocked ? "Blocked for testing" : null);
        if (isDeleted)
        {
            task.MarkAsDeleted();
        }

        return task;
    }

    private static ServiceProvider CreateServiceProvider(string connectionString)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["TimeTracking:TimeZoneId"] = "UTC",
                ["AttachmentStorage:DirectoryPath"] = Path.GetTempPath()
            })
            .Build();
        ServiceCollection services = new();
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Warning));
        services.AddSingleton(configuration);
        services.AddDbContext<MycroftDbContext>(options => options.UseSqlServer(connectionString));
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider(validateScopes: true);
    }

    private static async Task<(Guid UserId, Guid OrganizationId, Guid TaskId)> GetSeedIdentifiersAsync(
        MycroftDbContext context)
    {
        User user = await context.Users.SingleAsync();
        WorkspaceTask task = await context.Tasks.SingleAsync();
        return (user.Id, user.OrganizationId, task.Id);
    }

    private static TimeEntry CreateEntry(
        Guid entryId,
        Guid taskId,
        Guid userId,
        Guid organizationId,
        DateTime startTime,
        DateTime endTime)
    {
        return TimeEntry.Create(
            entryId,
            taskId,
            userId,
            organizationId,
            DateTime.SpecifyKind(startTime, DateTimeKind.Utc),
            DateTime.SpecifyKind(endTime, DateTimeKind.Utc),
            DateTime.UtcNow);
    }

    private static Task<DomainRuleException?> AddAfterBarrierAsync(
        ITimeEntryRepository repository,
        TimeEntry timeEntry,
        DateOnly localDate,
        Barrier barrier)
    {
        return Task.Run(async () =>
        {
            barrier.SignalAndWait(TimeSpan.FromSeconds(30)).Should().BeTrue();
            try
            {
                await repository.AddAsync(timeEntry, localDate, localDate);
                return null;
            }
            catch (DomainRuleException exception)
            {
                return exception;
            }
        });
    }
}

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(
            Environment.GetEnvironmentVariable("MYCROFT_TEST_SQLSERVER_CONNECTION_STRING")))
        {
            Skip = "Set MYCROFT_TEST_SQLSERVER_CONNECTION_STRING to run SQL Server integration tests.";
        }
    }
}