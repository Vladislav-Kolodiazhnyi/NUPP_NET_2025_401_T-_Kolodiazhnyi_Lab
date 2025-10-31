using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RpgWorld.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWeaponsRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mages_Weapons_WeaponId",
                table: "Mages");

            migrationBuilder.DropForeignKey(
                name: "FK_Warriors_Weapons_WeaponId",
                table: "Warriors");

            migrationBuilder.DropIndex(
                name: "IX_Warriors_WeaponId",
                table: "Warriors");

            migrationBuilder.DropIndex(
                name: "IX_Mages_WeaponId",
                table: "Mages");

            migrationBuilder.DropColumn(
                name: "WeaponId",
                table: "Warriors");

            migrationBuilder.DropColumn(
                name: "WeaponId",
                table: "Mages");

            migrationBuilder.CreateTable(
                name: "MageModelWeaponModel",
                columns: table => new
                {
                    MagesId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WeaponsId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MageModelWeaponModel", x => new { x.MagesId, x.WeaponsId });
                    table.ForeignKey(
                        name: "FK_MageModelWeaponModel_Mages_MagesId",
                        column: x => x.MagesId,
                        principalTable: "Mages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MageModelWeaponModel_Weapons_WeaponsId",
                        column: x => x.WeaponsId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WarriorModelWeaponModel",
                columns: table => new
                {
                    WarriorsId = table.Column<Guid>(type: "TEXT", nullable: false),
                    WeaponsId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarriorModelWeaponModel", x => new { x.WarriorsId, x.WeaponsId });
                    table.ForeignKey(
                        name: "FK_WarriorModelWeaponModel_Warriors_WarriorsId",
                        column: x => x.WarriorsId,
                        principalTable: "Warriors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WarriorModelWeaponModel_Weapons_WeaponsId",
                        column: x => x.WeaponsId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MageModelWeaponModel_WeaponsId",
                table: "MageModelWeaponModel",
                column: "WeaponsId");

            migrationBuilder.CreateIndex(
                name: "IX_WarriorModelWeaponModel_WeaponsId",
                table: "WarriorModelWeaponModel",
                column: "WeaponsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MageModelWeaponModel");

            migrationBuilder.DropTable(
                name: "WarriorModelWeaponModel");

            migrationBuilder.AddColumn<Guid>(
                name: "WeaponId",
                table: "Warriors",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WeaponId",
                table: "Mages",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warriors_WeaponId",
                table: "Warriors",
                column: "WeaponId");

            migrationBuilder.CreateIndex(
                name: "IX_Mages_WeaponId",
                table: "Mages",
                column: "WeaponId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mages_Weapons_WeaponId",
                table: "Mages",
                column: "WeaponId",
                principalTable: "Weapons",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Warriors_Weapons_WeaponId",
                table: "Warriors",
                column: "WeaponId",
                principalTable: "Weapons",
                principalColumn: "Id");
        }
    }
}
