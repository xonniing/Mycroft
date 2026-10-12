using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mycroft.Server.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCoreTrackingSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Users_Id_OrganizationId",
                table: "Users",
                columns: new[] { "Id", "OrganizationId" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Tasks_Id_OrganizationId",
                table: "Tasks",
                columns: new[] { "Id", "OrganizationId" });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.UniqueConstraint("AK_Comments_Id_OrganizationId", x => new { x.Id, x.OrganizationId });
                    table.ForeignKey(
                        name: "FK_Comments_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comments_Tasks_TaskId_OrganizationId",
                        columns: x => new { x.TaskId, x.OrganizationId },
                        principalTable: "Tasks",
                        principalColumns: new[] { "Id", "OrganizationId" });
                    table.ForeignKey(
                        name: "FK_Comments_Users_UserId_OrganizationId",
                        columns: x => new { x.UserId, x.OrganizationId },
                        principalTable: "Users",
                        principalColumns: new[] { "Id", "OrganizationId" });
                });

            migrationBuilder.CreateTable(
                name: "TimeEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeEntries_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TimeEntries_Tasks_TaskId_OrganizationId",
                        columns: x => new { x.TaskId, x.OrganizationId },
                        principalTable: "Tasks",
                        principalColumns: new[] { "Id", "OrganizationId" });
                    table.ForeignKey(
                        name: "FK_TimeEntries_Users_UserId_OrganizationId",
                        columns: x => new { x.UserId, x.OrganizationId },
                        principalTable: "Users",
                        principalColumns: new[] { "Id", "OrganizationId" });
                });

            migrationBuilder.CreateTable(
                name: "UserAbsence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    AbsenceType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAbsence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAbsence_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserAbsence_Users_UserId_OrganizationId",
                        columns: x => new { x.UserId, x.OrganizationId },
                        principalTable: "Users",
                        principalColumns: new[] { "Id", "OrganizationId" });
                });

            migrationBuilder.CreateTable(
                name: "Attachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GuidName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    OriginalName = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    FileSize = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachments", x => x.Id);
                    table.CheckConstraint("CK_Attachments_ExactlyOneParent", "([TaskId] IS NOT NULL AND [CommentId] IS NULL) OR ([TaskId] IS NULL AND [CommentId] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_Attachments_Comments_CommentId_OrganizationId",
                        columns: x => new { x.CommentId, x.OrganizationId },
                        principalTable: "Comments",
                        principalColumns: new[] { "Id", "OrganizationId" });
                    table.ForeignKey(
                        name: "FK_Attachments_Organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "Organizations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachments_Tasks_TaskId_OrganizationId",
                        columns: x => new { x.TaskId, x.OrganizationId },
                        principalTable: "Tasks",
                        principalColumns: new[] { "Id", "OrganizationId" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_CommentId_OrganizationId",
                table: "Attachments",
                columns: new[] { "CommentId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_GuidName",
                table: "Attachments",
                column: "GuidName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_OrganizationId",
                table: "Attachments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachments_TaskId_OrganizationId",
                table: "Attachments",
                columns: new[] { "TaskId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_OrganizationId",
                table: "Comments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TaskId_OrganizationId",
                table: "Comments",
                columns: new[] { "TaskId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId_OrganizationId",
                table: "Comments",
                columns: new[] { "UserId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IDX_TimeEntries_Overlap",
                table: "TimeEntries",
                columns: new[] { "UserId", "StartTime", "EndTime" });

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_OrganizationId",
                table: "TimeEntries",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_TaskId_OrganizationId",
                table: "TimeEntries",
                columns: new[] { "TaskId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_UserId_OrganizationId",
                table: "TimeEntries",
                columns: new[] { "UserId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserAbsence_OrganizationId",
                table: "UserAbsence",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAbsence_UserId_OrganizationId",
                table: "UserAbsence",
                columns: new[] { "UserId", "OrganizationId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attachments");

            migrationBuilder.DropTable(
                name: "TimeEntries");

            migrationBuilder.DropTable(
                name: "UserAbsence");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Users_Id_OrganizationId",
                table: "Users");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Tasks_Id_OrganizationId",
                table: "Tasks");
        }
    }
}
