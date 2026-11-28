using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentBorrowing.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Lab5PublicIdentifiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                table: "Students",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            migrationBuilder.AddColumn<Guid>(
                name: "PublicId",
                table: "Equipment",
                type: "uuid",
                nullable: false,
                defaultValueSql: "gen_random_uuid()");

            // Updates briefly insert a replacement row before moving its borrowing history.
            // Enforce uniqueness at commit, after the old row has been removed.
            migrationBuilder.Sql("""
                ALTER TABLE "Students" ALTER COLUMN "PublicId" DROP DEFAULT;
                ALTER TABLE "Equipment" ALTER COLUMN "PublicId" DROP DEFAULT;
                ALTER TABLE "Students" ADD CONSTRAINT "UQ_Students_PublicId"
                    UNIQUE ("PublicId") DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE "Equipment" ADD CONSTRAINT "UQ_Equipment_PublicId"
                    UNIQUE ("PublicId") DEFERRABLE INITIALLY DEFERRED;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PublicId",
                table: "Equipment");
        }
    }
}
