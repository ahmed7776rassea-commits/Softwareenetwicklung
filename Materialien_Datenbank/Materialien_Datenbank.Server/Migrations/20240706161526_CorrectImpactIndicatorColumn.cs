using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NachhaltigkeitMaterialdatenbank.Migrations
{
    public partial class CorrectImpactIndicatorColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FlowProperties_UnitGroups_defaultUnitGroup_cache",
                table: "FlowProperties");

            migrationBuilder.DropForeignKey(
                name: "FK_LciaMethodsCf_Flows_FLOW_uuid",
                table: "LciaMethodsCf");

            migrationBuilder.DropForeignKey(
                name: "FK_LciaMethodsCf_LciaMethods_LCIAMethod_uuid_EF31",
                table: "LciaMethodsCf");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UnitGroups",
                table: "UnitGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LciaMethods",
                table: "LciaMethods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FlowsOther",
                table: "FlowsOther");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Flows",
                table: "Flows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FlowProperties",
                table: "FlowProperties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LciaMethodsCf",
                table: "LciaMethodsCf");

            migrationBuilder.RenameTable(
                name: "UnitGroups",
                newName: "unitgroups");

            migrationBuilder.RenameTable(
                name: "LciaMethods",
                newName: "lciamethods");

            migrationBuilder.RenameTable(
                name: "FlowsOther",
                newName: "flowsother");

            migrationBuilder.RenameTable(
                name: "Flows",
                newName: "flows");

            migrationBuilder.RenameTable(
                name: "FlowProperties",
                newName: "flowproperties");

            migrationBuilder.RenameTable(
                name: "LciaMethodsCf",
                newName: "lciamethods_cf");

            migrationBuilder.RenameColumn(
                name: "LCIAMehotd_impactIndicator",
                table: "lciamethods",
                newName: "LCIAMethod_impactIndicator");

            migrationBuilder.RenameIndex(
                name: "IX_FlowProperties_defaultUnitGroup_cache",
                table: "flowproperties",
                newName: "IX_flowproperties_defaultUnitGroup_cache");

            migrationBuilder.RenameIndex(
                name: "IX_LciaMethodsCf_LCIAMethod_uuid_EF31",
                table: "lciamethods_cf",
                newName: "IX_lciamethods_cf_LCIAMethod_uuid_EF31");

            migrationBuilder.AlterColumn<float>(
                name: "CF_EF31",
                table: "lciamethods_cf",
                type: "float",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "float",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LCIAMethod_uuid_EF31",
                table: "lciamethods_cf",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 1)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "FLOW_uuid",
                table: "lciamethods_cf",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 0)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_unitgroups",
                table: "unitgroups",
                column: "UUID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_lciamethods",
                table: "lciamethods",
                column: "LCIAMethod_uuid_EF31");

            migrationBuilder.AddPrimaryKey(
                name: "PK_flowsother",
                table: "flowsother",
                column: "FLOW_uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_flows",
                table: "flows",
                column: "FLOW_uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_flowproperties",
                table: "flowproperties",
                column: "UUID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_lciamethods_cf",
                table: "lciamethods_cf",
                columns: new[] { "FLOW_uuid", "LCIAMethod_uuid_EF31" });

            migrationBuilder.AddForeignKey(
                name: "FK_flowproperties_unitgroups_defaultUnitGroup_cache",
                table: "flowproperties",
                column: "defaultUnitGroup_cache",
                principalTable: "unitgroups",
                principalColumn: "UUID");

            migrationBuilder.AddForeignKey(
                name: "FK_lciamethods_cf_flows_FLOW_uuid",
                table: "lciamethods_cf",
                column: "FLOW_uuid",
                principalTable: "flows",
                principalColumn: "FLOW_uuid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_lciamethods_cf_lciamethods_LCIAMethod_uuid_EF31",
                table: "lciamethods_cf",
                column: "LCIAMethod_uuid_EF31",
                principalTable: "lciamethods",
                principalColumn: "LCIAMethod_uuid_EF31",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_flowproperties_unitgroups_defaultUnitGroup_cache",
                table: "flowproperties");

            migrationBuilder.DropForeignKey(
                name: "FK_lciamethods_cf_flows_FLOW_uuid",
                table: "lciamethods_cf");

            migrationBuilder.DropForeignKey(
                name: "FK_lciamethods_cf_lciamethods_LCIAMethod_uuid_EF31",
                table: "lciamethods_cf");

            migrationBuilder.DropPrimaryKey(
                name: "PK_unitgroups",
                table: "unitgroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_lciamethods",
                table: "lciamethods");

            migrationBuilder.DropPrimaryKey(
                name: "PK_flowsother",
                table: "flowsother");

            migrationBuilder.DropPrimaryKey(
                name: "PK_flows",
                table: "flows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_flowproperties",
                table: "flowproperties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_lciamethods_cf",
                table: "lciamethods_cf");

            migrationBuilder.RenameTable(
                name: "unitgroups",
                newName: "UnitGroups");

            migrationBuilder.RenameTable(
                name: "lciamethods",
                newName: "LciaMethods");

            migrationBuilder.RenameTable(
                name: "flowsother",
                newName: "FlowsOther");

            migrationBuilder.RenameTable(
                name: "flows",
                newName: "Flows");

            migrationBuilder.RenameTable(
                name: "flowproperties",
                newName: "FlowProperties");

            migrationBuilder.RenameTable(
                name: "lciamethods_cf",
                newName: "LciaMethodsCf");

            migrationBuilder.RenameColumn(
                name: "LCIAMethod_impactIndicator",
                table: "LciaMethods",
                newName: "LCIAMehotd_impactIndicator");

            migrationBuilder.RenameIndex(
                name: "IX_flowproperties_defaultUnitGroup_cache",
                table: "FlowProperties",
                newName: "IX_FlowProperties_defaultUnitGroup_cache");

            migrationBuilder.RenameIndex(
                name: "IX_lciamethods_cf_LCIAMethod_uuid_EF31",
                table: "LciaMethodsCf",
                newName: "IX_LciaMethodsCf_LCIAMethod_uuid_EF31");

            migrationBuilder.AlterColumn<float>(
                name: "CF_EF31",
                table: "LciaMethodsCf",
                type: "float",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "float");

            migrationBuilder.AlterColumn<string>(
                name: "LCIAMethod_uuid_EF31",
                table: "LciaMethodsCf",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<string>(
                name: "FLOW_uuid",
                table: "LciaMethodsCf",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UnitGroups",
                table: "UnitGroups",
                column: "UUID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LciaMethods",
                table: "LciaMethods",
                column: "LCIAMethod_uuid_EF31");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FlowsOther",
                table: "FlowsOther",
                column: "FLOW_uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Flows",
                table: "Flows",
                column: "FLOW_uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FlowProperties",
                table: "FlowProperties",
                column: "UUID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LciaMethodsCf",
                table: "LciaMethodsCf",
                columns: new[] { "FLOW_uuid", "LCIAMethod_uuid_EF31" });

            migrationBuilder.AddForeignKey(
                name: "FK_FlowProperties_UnitGroups_defaultUnitGroup_cache",
                table: "FlowProperties",
                column: "defaultUnitGroup_cache",
                principalTable: "UnitGroups",
                principalColumn: "UUID");

            migrationBuilder.AddForeignKey(
                name: "FK_LciaMethodsCf_Flows_FLOW_uuid",
                table: "LciaMethodsCf",
                column: "FLOW_uuid",
                principalTable: "Flows",
                principalColumn: "FLOW_uuid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LciaMethodsCf_LciaMethods_LCIAMethod_uuid_EF31",
                table: "LciaMethodsCf",
                column: "LCIAMethod_uuid_EF31",
                principalTable: "LciaMethods",
                principalColumn: "LCIAMethod_uuid_EF31",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
