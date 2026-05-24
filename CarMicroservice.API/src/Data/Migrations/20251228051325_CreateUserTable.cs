using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarMicroservice.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "address",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    city = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    state = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    zip_code = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    street = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_address", x => x._id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_name = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    last_name = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    dealership_name = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    email = table.Column<string>(type: "VARCHAR(100)", nullable: true),
                    user_id = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    user_code = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    phone_number = table.Column<string>(type: "VARCHAR(30)", nullable: true),
                    user_type = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    address_id = table.Column<Guid>(type: "uuid", nullable: false),
                    active = table.Column<bool>(type: "boolean", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DateDeleted = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x._id);
                    table.ForeignKey(
                        name: "FK_users_address_address_id",
                        column: x => x.address_id,
                        principalTable: "address",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_address_id",
                table: "users",
                column: "address_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "address");
        }
    }
}
