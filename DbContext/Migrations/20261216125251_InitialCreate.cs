using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbContext.Migrations;

/// <inheritdoc />
public partial class _20261216125251_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Machines",
            columns: table => new
            {
                MachineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MachineName = table.Column<string>(type: "varchar(200)", nullable: false),
                Model = table.Column<string>(type: "varchar(200)", nullable: false),
                HourlyCost = table.Column<decimal>(type: "money", nullable: false),
                Status = table.Column<string>(type: "varchar(200)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Machines", x => x.MachineId);
            });

        migrationBuilder.CreateTable(
            name: "Materials",
            columns: table => new
            {
                MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "varchar(200)", nullable: false),
                Unit = table.Column<string>(type: "varchar(200)", nullable: false),
                UnitCost = table.Column<decimal>(type: "money", nullable: false),
                StockQuantity = table.Column<decimal>(type: "money", nullable: false),
                PurchaseLocation = table.Column<string>(type: "varchar(200)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Materials", x => x.MaterialId);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Role = table.Column<string>(type: "varchar(200)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserName = table.Column<string>(type: "varchar(200)", nullable: true),
                NormalizedUserName = table.Column<string>(type: "varchar(200)", nullable: true),
                Email = table.Column<string>(type: "varchar(200)", nullable: true),
                NormalizedEmail = table.Column<string>(type: "varchar(200)", nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "varchar(200)", nullable: true),
                SecurityStamp = table.Column<string>(type: "varchar(200)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "varchar(200)", nullable: true),
                PhoneNumber = table.Column<string>(type: "varchar(200)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserId);
            });

        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FirstName = table.Column<string>(type: "varchar(200)", nullable: false),
                LastName = table.Column<string>(type: "varchar(200)", nullable: false),
                Email = table.Column<string>(type: "varchar(200)", nullable: false),
                HourlyCost = table.Column<decimal>(type: "money", nullable: false),
                Role = table.Column<string>(type: "varchar(200)", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.EmployeeId);
                table.ForeignKey(
                    name: "FK_Employees_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId");
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "varchar(200)", nullable: false),
                Description = table.Column<string>(type: "varchar(200)", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "varchar(200)", nullable: false),
                TotalEstimatedCost = table.Column<decimal>(type: "money", nullable: false),
                TotalActualCost = table.Column<decimal>(type: "money", nullable: false),
                QuotedPrice = table.Column<decimal>(type: "money", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.ProjectId);
                table.ForeignKey(
                    name: "FK_Projects_Users_ProjectManagerId",
                    column: x => x.ProjectManagerId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkTasks",
            columns: table => new
            {
                WorkTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "varchar(200)", nullable: false),
                Description = table.Column<string>(type: "varchar(200)", nullable: true),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "varchar(200)", nullable: false),
                EstimatedHours = table.Column<decimal>(type: "money", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkTasks", x => x.WorkTaskId);
                table.ForeignKey(
                    name: "FK_WorkTasks_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "ProjectId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "EmployeeAssignments",
            columns: table => new
            {
                AssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WorkTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                HourlyCostAtQuote = table.Column<decimal>(type: "money", nullable: false),
                AllocatedHours = table.Column<decimal>(type: "money", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmployeeAssignments", x => x.AssignmentId);
                table.ForeignKey(
                    name: "FK_EmployeeAssignments_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "EmployeeId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EmployeeAssignments_WorkTasks_WorkTaskId",
                    column: x => x.WorkTaskId,
                    principalTable: "WorkTasks",
                    principalColumn: "WorkTaskId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MachineAssignments",
            columns: table => new
            {
                MachineAssignmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WorkTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MachineDbMMachineId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                HourlyCostAtQuote = table.Column<decimal>(type: "money", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MachineAssignments", x => x.MachineAssignmentId);
                table.ForeignKey(
                    name: "FK_MachineAssignments_Machines_MachineDbMMachineId",
                    column: x => x.MachineDbMMachineId,
                    principalTable: "Machines",
                    principalColumn: "MachineId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MachineAssignments_WorkTasks_WorkTaskId",
                    column: x => x.WorkTaskId,
                    principalTable: "WorkTasks",
                    principalColumn: "WorkTaskId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "MaterialUsages",
            columns: table => new
            {
                MaterialUsageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WorkTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                QuantityPlanned = table.Column<decimal>(type: "money", nullable: false),
                QuantityUsed = table.Column<decimal>(type: "money", nullable: false),
                UnitPriceAtQuote = table.Column<decimal>(type: "money", nullable: false),
                WastePercentage = table.Column<decimal>(type: "money", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MaterialUsages", x => x.MaterialUsageId);
                table.ForeignKey(
                    name: "FK_MaterialUsages_Materials_MaterialId",
                    column: x => x.MaterialId,
                    principalTable: "Materials",
                    principalColumn: "MaterialId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MaterialUsages_WorkTasks_WorkTaskId",
                    column: x => x.WorkTaskId,
                    principalTable: "WorkTasks",
                    principalColumn: "WorkTaskId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TimeReports",
            columns: table => new
            {
                TimeReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WorkTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                HoursWorked = table.Column<decimal>(type: "money", nullable: false),
                Description = table.Column<string>(type: "varchar(200)", nullable: false),
                Status = table.Column<string>(type: "varchar(200)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TimeReports", x => x.TimeReportId);
                table.ForeignKey(
                    name: "EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "EmployeeId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_TimeReports_WorkTasks_WorkTaskId",
                    column: x => x.WorkTaskId,
                    principalTable: "WorkTasks",
                    principalColumn: "WorkTaskId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EmployeeAssignments_EmployeeDbMEmployeeId",
            table: "EmployeeAssignments",
            column: "EmployeeDbMEmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_EmployeeAssignments_WorkTaskDbMWorkTaskId",
            table: "EmployeeAssignments",
            column: "WorkTaskDbMWorkTaskId");

        migrationBuilder.CreateIndex(
            name: "IX_Employees_UserId",
            table: "Employees",
            column: "UserId",
            unique: true,
            filter: "[UserId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_MachineAssignments_MachineDbMMachineId",
            table: "MachineAssignments",
            column: "MachineDbMMachineId");

        migrationBuilder.CreateIndex(
            name: "IX_MachineAssignments_WorkTaskDbMWorkTaskId",
            table: "MachineAssignments",
            column: "WorkTaskDbMWorkTaskId");

        migrationBuilder.CreateIndex(
            name: "IX_MaterialUsages_MaterialDbMMaterialId",
            table: "MaterialUsages",
            column: "MaterialDbMMaterialId");

        migrationBuilder.CreateIndex(
            name: "IX_MaterialUsages_WorkTaskDbMWorkTaskId",
            table: "MaterialUsages",
            column: "WorkTaskDbMWorkTaskId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_ProjectManagerIdDbMUserId",
            table: "Projects",
            column: "ProjectManagerIdDbMUserId");

        migrationBuilder.CreateIndex(
            name: "IX_TimeReports_EmployeeDbMEmployeeId",
            table: "TimeReports",
            column: "EmployeeDbMEmployeeId");

        migrationBuilder.CreateIndex(
            name: "IX_TimeReports_WorkTaskDbMWorkTaskId",
            table: "TimeReports",
            column: "WorkTaskDbMWorkTaskId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkTasks_ProjectDbMProjectId",
            table: "WorkTasks",
            column: "ProjectDbMProjectId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmployeeAssignments");

        migrationBuilder.DropTable(
            name: "MachineAssignments");

        migrationBuilder.DropTable(
            name: "MaterialUsages");

        migrationBuilder.DropTable(
            name: "TimeReports");

        migrationBuilder.DropTable(
            name: "Machines");

        migrationBuilder.DropTable(
            name: "Materials");

        migrationBuilder.DropTable(
            name: "Employees");

        migrationBuilder.DropTable(
            name: "WorkTasks");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
