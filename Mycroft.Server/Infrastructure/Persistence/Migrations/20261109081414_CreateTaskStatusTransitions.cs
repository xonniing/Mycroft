using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycroft.Server.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateTaskStatusTransitions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskStatusTransitions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    NewStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorName = table.Column<string>(type: "nvarchar(150)", nullable: false),
                    TaskTitleSnapshot = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(255)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskStatusTransitions", x => x.Id);
                    table.CheckConstraint("CK_TaskStatusTransitions_BlockedReason", "([NewStatus] <> 5 OR ([Reason] IS NOT NULL AND LEN(LTRIM(RTRIM([Reason]))) > 0))");
                    table.ForeignKey(
                        name: "FK_TaskStatusTransitions_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskStatusTransitions_OrganizationId",
                table: "TaskStatusTransitions",
                column: "OrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskStatusTransitions");
        }
    }
}
