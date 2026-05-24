using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarMicroservice.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateCarAndImageTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_address_address_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_address_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "address_id",
                table: "users");

            migrationBuilder.RenameColumn(
                name: "DateUpdated",
                table: "users",
                newName: "date_updated");

            migrationBuilder.RenameColumn(
                name: "DateDeleted",
                table: "users",
                newName: "date_deleted");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "users",
                newName: "date_created");

            migrationBuilder.AlterColumn<DateTime>(
                name: "date_updated",
                table: "users",
                type: "TIMESTAMPTZ",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "date_deleted",
                table: "users",
                type: "TIMESTAMPTZ",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "date_created",
                table: "users",
                type: "TIMESTAMPTZ",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.CreateTable(
                name: "cars",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    make = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    model = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    body_type = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    version = table.Column<string>(type: "text", nullable: true),
                    price = table.Column<int>(type: "integer", nullable: false),
                    mileage = table.Column<int>(type: "integer", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    car_code = table.Column<string>(type: "text", nullable: false),
                    address_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_identification_number = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    exterior_color = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    interior_color = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    condition = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    number_owners = table.Column<int>(type: "integer", nullable: false),
                    Accident = table.Column<bool>(type: "boolean", nullable: false),
                    drive_terrain = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    engine = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    seller_notes = table.Column<string>(type: "TEXT", nullable: false),
                    active = table.Column<bool>(type: "boolean", nullable: false),
                    clean_history_report = table.Column<bool>(type: "boolean", nullable: false),
                    has_issue = table.Column<bool>(type: "boolean", nullable: false),
                    number_keys = table.Column<int>(type: "integer", nullable: false),
                    has_payments = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cars", x => x._id);
                    table.ForeignKey(
                        name: "FK_cars_address_address_id",
                        column: x => x.address_id,
                        principalTable: "address",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cars_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "car_images",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    filename = table.Column<string>(type: "TEXT", nullable: false),
                    file_extension = table.Column<string>(type: "VARCHAR(10)", nullable: false),
                    file_size = table.Column<int>(type: "integer", nullable: false),
                    car_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    default_image = table.Column<bool>(type: "boolean", nullable: false),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_car_images", x => x._id);
                    table.ForeignKey(
                        name: "FK_car_images_cars_car_id",
                        column: x => x.car_id,
                        principalTable: "cars",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_car_images_car_id",
                table: "car_images",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_cars_address_id",
                table: "cars",
                column: "address_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cars_user_id",
                table: "cars",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "car_images");

            migrationBuilder.DropTable(
                name: "cars");

            migrationBuilder.RenameColumn(
                name: "date_updated",
                table: "users",
                newName: "DateUpdated");

            migrationBuilder.RenameColumn(
                name: "date_deleted",
                table: "users",
                newName: "DateDeleted");

            migrationBuilder.RenameColumn(
                name: "date_created",
                table: "users",
                newName: "DateCreated");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateUpdated",
                table: "users",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMPTZ",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateDeleted",
                table: "users",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMPTZ",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateCreated",
                table: "users",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "TIMESTAMPTZ",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<Guid>(
                name: "address_id",
                table: "users",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_users_address_id",
                table: "users",
                column: "address_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_users_address_address_id",
                table: "users",
                column: "address_id",
                principalTable: "address",
                principalColumn: "_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
