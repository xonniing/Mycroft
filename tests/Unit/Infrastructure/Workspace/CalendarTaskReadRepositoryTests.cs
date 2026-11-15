using System.Diagnostics.CodeAnalysis;
using System.Data.Common;
using FluentAssertions;
using Mycroft.Server.Application.Contracts.Calendar;
using Mycroft.Server.Domain.Entities.Workspace;
using Mycroft.Server.Infrastructure.Persistence;
using Mycroft.Server.Infrastructure.Repositories.Workspace;
using Task = System.Threading.Tasks.Task;
using Xunit;
using WorkspaceTaskStatus = Mycroft.Server.Domain.Entities.Workspace.TaskStatus;

    using System.Collections;
    using System.Data;
    using Moq;
    using Moq.Protected;

    public sealed class CalendarTaskReadRepositoryTests
    {
        [Fact]
        public async Task GetTasksAsync_ShouldUseTenantRangeDefaultAssigneeAndExcludeDeletedTasks()
        {
            Guid organizationId = Guid.NewGuid();
            Guid defaultAssigneeId = Guid.NewGuid();
            DateTime startDate = new(2026, 11, 16, 8, 0, 0);
            DateTime endDate = new(2026, 11, 22, 18, 30, 0);
            RepositoryHarness harness = CreateRepositoryHarness();

            IReadOnlyList<CalendarTaskResponse> result = await harness.Repository.GetTasksAsync(
                CreateRequest(startDate, endDate),
                organizationId,
                defaultAssigneeId);

            result.Should().ContainSingle();
            harness.Command.Object.CommandText.Should().Contain("t.OrganizationId = @OrganizationId")
                .And.Contain("t.IsDeleted = 0")
                .And.Contain("t.DueDate >= @StartDate")
                .And.Contain("t.DueDate < @EndDateExclusive")
                .And.Contain("t.AssigneeId = @DefaultAssigneeId")
                .And.NotContain("t.Status = @Status");
            harness.ParameterCollection.Get<Guid>("OrganizationId").Should().Be(organizationId);
            harness.ParameterCollection.Get<DateTime>("StartDate").Should().Be(startDate.Date);
            harness.ParameterCollection.Get<DateTime>("EndDateExclusive").Should().Be(endDate.Date.AddDays(1));
            harness.ParameterCollection.Get<Guid>("DefaultAssigneeId").Should().Be(defaultAssigneeId);
            harness.ParameterCollection.Contains("Status").Should().BeFalse();
        }

        [Fact]
        public async Task GetTasksAsync_ShouldUseExplicitStatusAssigneeAndProjectWithoutDefaultAssignee()
        {
            Guid organizationId = Guid.NewGuid();
            Guid defaultAssigneeId = Guid.NewGuid();
            Guid assigneeId = Guid.NewGuid();
            Guid projectId = Guid.NewGuid();
            CalendarTasksRequest request = CreateRequest(
                new DateTime(2026, 11, 16),
                new DateTime(2026, 11, 22));
            request.Status = nameof(WorkspaceTaskStatus.Done);
            request.AssigneeId = assigneeId;
            request.ProjectId = projectId;
            RepositoryHarness harness = CreateRepositoryHarness();

            IReadOnlyList<CalendarTaskResponse> result = await harness.Repository.GetTasksAsync(
                request,
                organizationId,
                defaultAssigneeId);

            result.Should().ContainSingle();
            harness.Command.Object.CommandText.Should().Contain("t.Status = @Status")
                .And.Contain("t.AssigneeId = @AssigneeId")
                .And.Contain("t.ProjectId = @ProjectId")
                .And.NotContain("t.AssigneeId = @DefaultAssigneeId");
            harness.ParameterCollection.Get<WorkspaceTaskStatus>("Status").Should().Be(WorkspaceTaskStatus.Done);
            harness.ParameterCollection.Get<Guid>("AssigneeId").Should().Be(assigneeId);
            harness.ParameterCollection.Get<Guid>("ProjectId").Should().Be(projectId);
            harness.ParameterCollection.Contains("DefaultAssigneeId").Should().BeFalse();
        }

        private static RepositoryHarness CreateRepositoryHarness()
        {
            DataTable response = new();
            response.Columns.Add("Id", typeof(Guid));
            response.Columns.Add("Title", typeof(string));
            response.Columns.Add("Status", typeof(WorkspaceTaskStatus));
            response.Columns.Add("DueDate", typeof(DateTime));
            response.Columns.Add("UpdatedAt", typeof(DateTime));
            response.Columns["UpdatedAt"]!.AllowDBNull = true;
            response.Columns.Add("AssigneeId", typeof(Guid));
            response.Columns.Add("CanReschedule", typeof(bool));
            response.Rows.Add(
                Guid.NewGuid(),
                "Mapped task",
                WorkspaceTaskStatus.Done,
                new DateTime(2026, 11, 18),
                DBNull.Value,
                Guid.NewGuid(),
                false);

            Mock<DbCommand> command = new(MockBehavior.Loose);
            TestDbParameterCollection parameterCollection = new();
            command.SetupProperty(item => item.CommandText);
            command.SetupProperty(item => item.CommandTimeout);
            command.SetupProperty(item => item.CommandType);
            command.Protected()
                .Setup<DbParameterCollection>("DbParameterCollection")
                .Returns(parameterCollection);
            command.Protected()
                .Setup<DbParameter>("CreateDbParameter")
                .Returns(() => new TestDbParameter());
            command.Protected()
                .Setup<DbDataReader>("ExecuteDbDataReader", ItExpr.IsAny<CommandBehavior>())
                .Returns(() => response.CreateDataReader());
            command.Protected()
                .Setup<Task<DbDataReader>>(
                    "ExecuteDbDataReaderAsync",
                    ItExpr.IsAny<CommandBehavior>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(() => response.CreateDataReader());

            Mock<DbConnection> connection = new(MockBehavior.Loose);
            connection.SetupGet(item => item.State).Returns(ConnectionState.Open);
            connection.Protected().Setup<DbCommand>("CreateDbCommand").Returns(command.Object);

            return new RepositoryHarness(
                new CalendarTaskReadRepository(new TestDbConnectionFactory(connection.Object)),
                command,
                parameterCollection);
        }

        private static CalendarTasksRequest CreateRequest(DateTime startDate, DateTime endDate)
        {
            return new CalendarTasksRequest { StartDate = startDate, EndDate = endDate };
        }

        private sealed record RepositoryHarness(
            CalendarTaskReadRepository Repository,
            Mock<DbCommand> Command,
            TestDbParameterCollection ParameterCollection);

        private sealed class TestDbConnectionFactory(DbConnection connection) : IDbConnectionFactory
        {
            public DbConnection CreateConnection() => connection;
        }

        private sealed class TestDbParameter : DbParameter
        {
            public override DbType DbType { get; set; }
            public override ParameterDirection Direction { get; set; } = ParameterDirection.Input;
            public override bool IsNullable { get; set; }
            [AllowNull]
            public override string ParameterName { get; set; } = string.Empty;
            public override int Size { get; set; }
            [AllowNull]
            public override string SourceColumn { get; set; } = string.Empty;
            public override bool SourceColumnNullMapping { get; set; }
            public override object? Value { get; set; }
            public override DataRowVersion SourceVersion { get; set; } = DataRowVersion.Current;

            public override void ResetDbType() { }
        }

        private sealed class TestDbParameterCollection : DbParameterCollection
        {
            private readonly List<DbParameter> parameters = [];

            public override int Count => parameters.Count;
            public override object SyncRoot => ((ICollection)parameters).SyncRoot;

            public T Get<T>(string parameterName)
            {
                object? value = parameters.Single(parameter => Normalize(parameter.ParameterName) == parameterName).Value;
                return (T)value!;
            }

            public override int Add(object? value)
            {
                parameters.Add((DbParameter)value!);
                return parameters.Count - 1;
            }

            public override void AddRange(Array values)
            {
                foreach (object value in values) Add(value);
            }

            public override void Clear() => parameters.Clear();
            public override bool Contains(object? value) => value is DbParameter parameter && parameters.Contains(parameter);
            public override bool Contains(string value) => parameters.Any(parameter => Normalize(parameter.ParameterName) == value);
            public override void CopyTo(Array array, int index) => ((ICollection)parameters).CopyTo(array, index);
            public override IEnumerator GetEnumerator() => parameters.GetEnumerator();
            public override int IndexOf(object value) => parameters.IndexOf((DbParameter)value);
            public override int IndexOf(string parameterName) => parameters.FindIndex(
                parameter => Normalize(parameter.ParameterName) == parameterName);
            public override void Insert(int index, object value) => parameters.Insert(index, (DbParameter)value);
            public override void Remove(object value) => parameters.Remove((DbParameter)value);
            public override void RemoveAt(int index) => parameters.RemoveAt(index);
            public override void RemoveAt(string parameterName) => RemoveAt(IndexOf(parameterName));

            protected override DbParameter GetParameter(int index) => parameters[index];

            protected override DbParameter GetParameter(string parameterName)
            {
                return parameters.Single(parameter => Normalize(parameter.ParameterName) == parameterName);
            }

            protected override void SetParameter(int index, DbParameter value) => parameters[index] = value;

            protected override void SetParameter(string parameterName, DbParameter value)
            {
                int index = IndexOf(parameterName);
                if (index < 0) parameters.Add(value);
                else parameters[index] = value;
            }

            private static string Normalize(string parameterName) => parameterName.TrimStart('@', ':', '$');
        }
    }
