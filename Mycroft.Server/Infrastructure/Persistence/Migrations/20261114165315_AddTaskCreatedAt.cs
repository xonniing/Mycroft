using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycroft.Server.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Tasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE task
                SET CreatedAt = COALESCE(creationEvent.CreatedAt, task.StartDate)
                FROM Tasks AS task
                OUTER APPLY
                (
                    SELECT TOP (1) activity.CreatedAt
                    FROM ActivityFeedEvents AS activity
                    WHERE activity.TaskId = task.Id
                        AND activity.OrganizationId = task.OrganizationId
                        AND activity.Action = N'TaskCreated'
                    ORDER BY activity.CreatedAt ASC, activity.Id ASC
                ) AS creationEvent
                WHERE task.CreatedAt IS NULL;
                """);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Tasks",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Tasks");
        }
    }
}
