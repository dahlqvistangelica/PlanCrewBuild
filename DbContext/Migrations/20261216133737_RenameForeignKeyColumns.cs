using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbContext.Migrations;

/// <inheritdoc />
public partial class _20261216133737_RenameForeignKeyColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmployeeAssignments_Employees_EmployeeDbMEmployeeId",
            table: "EmployeeAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_EmployeeAssignments_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "EmployeeAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MachineAssignments_Machines_MachineDbMMachineId",
            table: "MachineAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MachineAssignments_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "MachineAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MaterialUsages_Materials_MaterialDbMMaterialId",
            table: "MaterialUsages");

        migrationBuilder.DropForeignKey(
            name: "FK_MaterialUsages_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "MaterialUsages");

        migrationBuilder.DropForeignKey(
            name: "FK_Projects_Users_ProjectManagerIdDbMUserId",
            table: "Projects");

        migrationBuilder.DropForeignKey(
            name: "FK_TimeReports_Employees_EmployeeDbMEmployeeId",
            table: "TimeReports");

        migrationBuilder.DropForeignKey(
            name: "FK_TimeReports_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "TimeReports");

        migrationBuilder.DropForeignKey(
            name: "FK_WorkTasks_Projects_ProjectDbMProjectId",
            table: "WorkTasks");

        migrationBuilder.RenameColumn(
            name: "ProjectDbMProjectId",
            table: "WorkTasks",
            newName: "ProjectId");

        migrationBuilder.RenameIndex(
            name: "IX_WorkTasks_ProjectDbMProjectId",
            table: "WorkTasks",
            newName: "IX_WorkTasks_ProjectId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskDbMWorkTaskId",
            table: "TimeReports",
            newName: "WorkTaskId");

        migrationBuilder.RenameColumn(
            name: "EmployeeDbMEmployeeId",
            table: "TimeReports",
            newName: "EmployeeId");

        migrationBuilder.RenameIndex(
            name: "IX_TimeReports_WorkTaskDbMWorkTaskId",
            table: "TimeReports",
            newName: "IX_TimeReports_WorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_TimeReports_EmployeeDbMEmployeeId",
            table: "TimeReports",
            newName: "IX_TimeReports_EmployeeId");

        migrationBuilder.RenameColumn(
            name: "ProjectManagerIdDbMUserId",
            table: "Projects",
            newName: "ProjectManagerId");

        migrationBuilder.RenameIndex(
            name: "IX_Projects_ProjectManagerIdDbMUserId",
            table: "Projects",
            newName: "IX_Projects_ProjectManagerId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskDbMWorkTaskId",
            table: "MaterialUsages",
            newName: "WorkTaskId");

        migrationBuilder.RenameColumn(
            name: "MaterialDbMMaterialId",
            table: "MaterialUsages",
            newName: "MaterialId");

        migrationBuilder.RenameIndex(
            name: "IX_MaterialUsages_WorkTaskDbMWorkTaskId",
            table: "MaterialUsages",
            newName: "IX_MaterialUsages_WorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_MaterialUsages_MaterialDbMMaterialId",
            table: "MaterialUsages",
            newName: "IX_MaterialUsages_MaterialId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskDbMWorkTaskId",
            table: "MachineAssignments",
            newName: "WorkTaskId");

        migrationBuilder.RenameColumn(
            name: "MachineDbMMachineId",
            table: "MachineAssignments",
            newName: "MachineId");

        migrationBuilder.RenameIndex(
            name: "IX_MachineAssignments_WorkTaskDbMWorkTaskId",
            table: "MachineAssignments",
            newName: "IX_MachineAssignments_WorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_MachineAssignments_MachineDbMMachineId",
            table: "MachineAssignments",
            newName: "IX_MachineAssignments_MachineId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskDbMWorkTaskId",
            table: "EmployeeAssignments",
            newName: "WorkTaskId");

        migrationBuilder.RenameColumn(
            name: "EmployeeDbMEmployeeId",
            table: "EmployeeAssignments",
            newName: "EmployeeId");

        migrationBuilder.RenameIndex(
            name: "IX_EmployeeAssignments_WorkTaskDbMWorkTaskId",
            table: "EmployeeAssignments",
            newName: "IX_EmployeeAssignments_WorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_EmployeeAssignments_EmployeeDbMEmployeeId",
            table: "EmployeeAssignments",
            newName: "IX_EmployeeAssignments_EmployeeId");

        migrationBuilder.AddForeignKey(
            name: "FK_EmployeeAssignments_Employees_EmployeeId",
            table: "EmployeeAssignments",
            column: "EmployeeId",
            principalTable: "Employees",
            principalColumn: "EmployeeId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_EmployeeAssignments_WorkTasks_WorkTaskId",
            table: "EmployeeAssignments",
            column: "WorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MachineAssignments_Machines_MachineId",
            table: "MachineAssignments",
            column: "MachineId",
            principalTable: "Machines",
            principalColumn: "MachineId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MachineAssignments_WorkTasks_WorkTaskId",
            table: "MachineAssignments",
            column: "WorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MaterialUsages_Materials_MaterialId",
            table: "MaterialUsages",
            column: "MaterialId",
            principalTable: "Materials",
            principalColumn: "MaterialId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MaterialUsages_WorkTasks_WorkTaskId",
            table: "MaterialUsages",
            column: "WorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Projects_Users_ProjectManagerId",
            table: "Projects",
            column: "ProjectManagerId",
            principalTable: "Users",
            principalColumn: "UserId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_TimeReports_Employees_EmployeeId",
            table: "TimeReports",
            column: "EmployeeId",
            principalTable: "Employees",
            principalColumn: "EmployeeId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_TimeReports_WorkTasks_WorkTaskId",
            table: "TimeReports",
            column: "WorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_WorkTasks_Projects_ProjectId",
            table: "WorkTasks",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "ProjectId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EmployeeAssignments_Employees_EmployeeId",
            table: "EmployeeAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_EmployeeAssignments_WorkTasks_WorkTaskId",
            table: "EmployeeAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MachineAssignments_Machines_MachineId",
            table: "MachineAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MachineAssignments_WorkTasks_WorkTaskId",
            table: "MachineAssignments");

        migrationBuilder.DropForeignKey(
            name: "FK_MaterialUsages_Materials_MaterialId",
            table: "MaterialUsages");

        migrationBuilder.DropForeignKey(
            name: "FK_MaterialUsages_WorkTasks_WorkTaskId",
            table: "MaterialUsages");

        migrationBuilder.DropForeignKey(
            name: "FK_Projects_Users_ProjectManagerId",
            table: "Projects");

        migrationBuilder.DropForeignKey(
            name: "FK_TimeReports_Employees_EmployeeId",
            table: "TimeReports");

        migrationBuilder.DropForeignKey(
            name: "FK_TimeReports_WorkTasks_WorkTaskId",
            table: "TimeReports");

        migrationBuilder.DropForeignKey(
            name: "FK_WorkTasks_Projects_ProjectId",
            table: "WorkTasks");

        migrationBuilder.RenameColumn(
            name: "ProjectId",
            table: "WorkTasks",
            newName: "ProjectDbMProjectId");

        migrationBuilder.RenameIndex(
            name: "IX_WorkTasks_ProjectId",
            table: "WorkTasks",
            newName: "IX_WorkTasks_ProjectDbMProjectId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskId",
            table: "TimeReports",
            newName: "WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameColumn(
            name: "EmployeeId",
            table: "TimeReports",
            newName: "EmployeeDbMEmployeeId");

        migrationBuilder.RenameIndex(
            name: "IX_TimeReports_WorkTaskId",
            table: "TimeReports",
            newName: "IX_TimeReports_WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_TimeReports_EmployeeId",
            table: "TimeReports",
            newName: "IX_TimeReports_EmployeeDbMEmployeeId");

        migrationBuilder.RenameColumn(
            name: "ProjectManagerId",
            table: "Projects",
            newName: "ProjectManagerIdDbMUserId");

        migrationBuilder.RenameIndex(
            name: "IX_Projects_ProjectManagerId",
            table: "Projects",
            newName: "IX_Projects_ProjectManagerIdDbMUserId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskId",
            table: "MaterialUsages",
            newName: "WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameColumn(
            name: "MaterialId",
            table: "MaterialUsages",
            newName: "MaterialDbMMaterialId");

        migrationBuilder.RenameIndex(
            name: "IX_MaterialUsages_WorkTaskId",
            table: "MaterialUsages",
            newName: "IX_MaterialUsages_WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_MaterialUsages_MaterialId",
            table: "MaterialUsages",
            newName: "IX_MaterialUsages_MaterialDbMMaterialId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskId",
            table: "MachineAssignments",
            newName: "WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameColumn(
            name: "MachineId",
            table: "MachineAssignments",
            newName: "MachineDbMMachineId");

        migrationBuilder.RenameIndex(
            name: "IX_MachineAssignments_WorkTaskId",
            table: "MachineAssignments",
            newName: "IX_MachineAssignments_WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_MachineAssignments_MachineId",
            table: "MachineAssignments",
            newName: "IX_MachineAssignments_MachineDbMMachineId");

        migrationBuilder.RenameColumn(
            name: "WorkTaskId",
            table: "EmployeeAssignments",
            newName: "WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameColumn(
            name: "EmployeeId",
            table: "EmployeeAssignments",
            newName: "EmployeeDbMEmployeeId");

        migrationBuilder.RenameIndex(
            name: "IX_EmployeeAssignments_WorkTaskId",
            table: "EmployeeAssignments",
            newName: "IX_EmployeeAssignments_WorkTaskDbMWorkTaskId");

        migrationBuilder.RenameIndex(
            name: "IX_EmployeeAssignments_EmployeeId",
            table: "EmployeeAssignments",
            newName: "IX_EmployeeAssignments_EmployeeDbMEmployeeId");

        migrationBuilder.AddForeignKey(
            name: "FK_EmployeeAssignments_Employees_EmployeeDbMEmployeeId",
            table: "EmployeeAssignments",
            column: "EmployeeDbMEmployeeId",
            principalTable: "Employees",
            principalColumn: "EmployeeId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_EmployeeAssignments_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "EmployeeAssignments",
            column: "WorkTaskDbMWorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MachineAssignments_Machines_MachineDbMMachineId",
            table: "MachineAssignments",
            column: "MachineDbMMachineId",
            principalTable: "Machines",
            principalColumn: "MachineId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MachineAssignments_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "MachineAssignments",
            column: "WorkTaskDbMWorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MaterialUsages_Materials_MaterialDbMMaterialId",
            table: "MaterialUsages",
            column: "MaterialDbMMaterialId",
            principalTable: "Materials",
            principalColumn: "MaterialId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_MaterialUsages_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "MaterialUsages",
            column: "WorkTaskDbMWorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Projects_Users_ProjectManagerIdDbMUserId",
            table: "Projects",
            column: "ProjectManagerIdDbMUserId",
            principalTable: "Users",
            principalColumn: "UserId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_TimeReports_Employees_EmployeeDbMEmployeeId",
            table: "TimeReports",
            column: "EmployeeDbMEmployeeId",
            principalTable: "Employees",
            principalColumn: "EmployeeId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_TimeReports_WorkTasks_WorkTaskDbMWorkTaskId",
            table: "TimeReports",
            column: "WorkTaskDbMWorkTaskId",
            principalTable: "WorkTasks",
            principalColumn: "WorkTaskId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_WorkTasks_Projects_ProjectDbMProjectId",
            table: "WorkTasks",
            column: "ProjectDbMProjectId",
            principalTable: "Projects",
            principalColumn: "ProjectId",
            onDelete: ReferentialAction.Cascade);
    }
}
