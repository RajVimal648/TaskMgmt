using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TaskDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    TaskDueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TaskStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending"),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    LastUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedByName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastUpdatedByName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastUpdatedByUserId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.TaskId);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "TaskId", "CreatedByName", "CreatedByUserId", "CreatedOn", "LastUpdatedByName", "LastUpdatedByUserId", "LastUpdatedOn", "Remarks", "TaskDescription", "TaskDueDate", "TaskStatus", "TaskTitle" },
                values: new object[,]
                {
                    { 1, "Admin User", "ADMIN001", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "Admin User", "ADMIN001", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "Focus on README.md and technical documentation", "Write comprehensive documentation for the Task Management Application including setup instructions and user guide", new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "In Progress", "Complete Project Documentation" },
                    { 2, "Admin User", "ADMIN001", new DateTime(2026, 2, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), "Admin User", "ADMIN001", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "ER Diagram created and approved", "Design and implement the database schema with proper relationships and constraints", new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", "Database Schema Design" },
                    { 3, "Developer", "DEV001", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "Developer", "DEV001", new DateTime(2026, 2, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "Consider adding advanced filters", "Add search feature to filter tasks by title, status, and due date", new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", "Implement Search Functionality" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskDueDate",
                table: "Tasks",
                column: "TaskDueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TaskStatus",
                table: "Tasks",
                column: "TaskStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Title_Status",
                table: "Tasks",
                columns: new[] { "TaskTitle", "TaskStatus" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
