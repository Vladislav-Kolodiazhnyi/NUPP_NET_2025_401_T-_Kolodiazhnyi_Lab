using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgWorld.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MageModelWeaponModel_Mages_MagesId",
                table: "MageModelWeaponModel");

            migrationBuilder.DropForeignKey(
                name: "FK_MageModelWeaponModel_Weapons_WeaponsId",
                table: "MageModelWeaponModel");

            migrationBuilder.DropForeignKey(
                name: "FK_WarriorModelWeaponModel_Warriors_WarriorsId",
                table: "WarriorModelWeaponModel");

            migrationBuilder.DropForeignKey(
                name: "FK_WarriorModelWeaponModel_Weapons_WeaponsId",
                table: "WarriorModelWeaponModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WarriorModelWeaponModel",
                table: "WarriorModelWeaponModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MageModelWeaponModel",
                table: "MageModelWeaponModel");

            migrationBuilder.RenameTable(
                name: "WarriorModelWeaponModel",
                newName: "WarriorWeapons");

            migrationBuilder.RenameTable(
                name: "MageModelWeaponModel",
                newName: "MageWeapons");

            migrationBuilder.RenameIndex(
                name: "IX_WarriorModelWeaponModel_WeaponsId",
                table: "WarriorWeapons",
                newName: "IX_WarriorWeapons_WeaponsId");

            migrationBuilder.RenameIndex(
                name: "IX_MageModelWeaponModel_WeaponsId",
                table: "MageWeapons",
                newName: "IX_MageWeapons_WeaponsId");

            migrationBuilder.AlterColumn<Guid>(
                name: "CharacterId",
                table: "Items",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<Guid>(
                name: "CharacterId",
                table: "Inventories",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WarriorWeapons",
                table: "WarriorWeapons",
                columns: new[] { "WarriorsId", "WeaponsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MageWeapons",
                table: "MageWeapons",
                columns: new[] { "MagesId", "WeaponsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MageWeapons_Mages_MagesId",
                table: "MageWeapons",
                column: "MagesId",
                principalTable: "Mages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MageWeapons_Weapons_WeaponsId",
                table: "MageWeapons",
                column: "WeaponsId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarriorWeapons_Warriors_WarriorsId",
                table: "WarriorWeapons",
                column: "WarriorsId",
                principalTable: "Warriors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarriorWeapons_Weapons_WeaponsId",
                table: "WarriorWeapons",
                column: "WeaponsId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MageWeapons_Mages_MagesId",
                table: "MageWeapons");

            migrationBuilder.DropForeignKey(
                name: "FK_MageWeapons_Weapons_WeaponsId",
                table: "MageWeapons");

            migrationBuilder.DropForeignKey(
                name: "FK_WarriorWeapons_Warriors_WarriorsId",
                table: "WarriorWeapons");

            migrationBuilder.DropForeignKey(
                name: "FK_WarriorWeapons_Weapons_WeaponsId",
                table: "WarriorWeapons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WarriorWeapons",
                table: "WarriorWeapons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MageWeapons",
                table: "MageWeapons");

            migrationBuilder.RenameTable(
                name: "WarriorWeapons",
                newName: "WarriorModelWeaponModel");

            migrationBuilder.RenameTable(
                name: "MageWeapons",
                newName: "MageModelWeaponModel");

            migrationBuilder.RenameIndex(
                name: "IX_WarriorWeapons_WeaponsId",
                table: "WarriorModelWeaponModel",
                newName: "IX_WarriorModelWeaponModel_WeaponsId");

            migrationBuilder.RenameIndex(
                name: "IX_MageWeapons_WeaponsId",
                table: "MageModelWeaponModel",
                newName: "IX_MageModelWeaponModel_WeaponsId");

            migrationBuilder.AlterColumn<Guid>(
                name: "CharacterId",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CharacterId",
                table: "Inventories",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WarriorModelWeaponModel",
                table: "WarriorModelWeaponModel",
                columns: new[] { "WarriorsId", "WeaponsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MageModelWeaponModel",
                table: "MageModelWeaponModel",
                columns: new[] { "MagesId", "WeaponsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_MageModelWeaponModel_Mages_MagesId",
                table: "MageModelWeaponModel",
                column: "MagesId",
                principalTable: "Mages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MageModelWeaponModel_Weapons_WeaponsId",
                table: "MageModelWeaponModel",
                column: "WeaponsId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarriorModelWeaponModel_Warriors_WarriorsId",
                table: "WarriorModelWeaponModel",
                column: "WarriorsId",
                principalTable: "Warriors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarriorModelWeaponModel_Weapons_WeaponsId",
                table: "WarriorModelWeaponModel",
                column: "WeaponsId",
                principalTable: "Weapons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
