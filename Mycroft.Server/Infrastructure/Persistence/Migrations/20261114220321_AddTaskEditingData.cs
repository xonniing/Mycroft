using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycroft.Server.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskEditingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Changes",
                table: "TaskStatusTransitions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BlockedReason",
                table: "Tasks",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Changes",
                table: "ActivityFeedEvents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql(
                """
                ;WITH BlockedReasonCandidates AS
                (
                    SELECT event.TaskId, event.Reason, event.CreatedAt
                    FROM ActivityFeedEvents AS event
                    WHERE event.Action = N'TaskCreated'
                        AND event.NewStatus = N'Blocked'
                        AND NULLIF(LTRIM(RTRIM(event.Reason)), N'') IS NOT NULL

                    UNION ALL

                    SELECT transition.TaskId, transition.Reason, transition.CreatedAt
                    FROM TaskStatusTransitions AS transition
                    WHERE transition.NewStatus = 5
                        AND NULLIF(LTRIM(RTRIM(transition.Reason)), N'') IS NOT NULL
                ),
                LatestBlockedReasonTime AS
                (
                    SELECT TaskId, MAX(CreatedAt) AS CreatedAt
                    FROM BlockedReasonCandidates
                    GROUP BY TaskId
                ),
                LatestBlockedReason AS
                (
                    SELECT candidate.TaskId,
                        MAX(candidate.Reason) AS Reason,
                        COUNT(DISTINCT candidate.Reason COLLATE Latin1_General_100_BIN2) AS DistinctReasonCount
                    FROM BlockedReasonCandidates AS candidate
                    INNER JOIN LatestBlockedReasonTime AS latest
                        ON latest.TaskId = candidate.TaskId
                        AND latest.CreatedAt = candidate.CreatedAt
                    GROUP BY candidate.TaskId
                )
                UPDATE task
                SET BlockedReason = latest.Reason
                FROM Tasks AS task
                INNER JOIN LatestBlockedReason AS latest ON latest.TaskId = task.Id
                WHERE task.Status = 5
                    AND latest.DistinctReasonCount = 1;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Changes",
                table: "TaskStatusTransitions");

            migrationBuilder.DropColumn(
                name: "BlockedReason",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "Changes",
                table: "ActivityFeedEvents");
        }
    }
}
