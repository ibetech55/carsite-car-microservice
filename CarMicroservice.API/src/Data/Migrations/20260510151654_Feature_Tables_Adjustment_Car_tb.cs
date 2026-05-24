using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarMicroservice.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class Feature_Tables_Adjustment_Car_tb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Accident",
                table: "cars",
                newName: "accident");

            migrationBuilder.CreateTable(
                name: "feature_categories",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    category_name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    active = table.Column<bool>(type: "boolean", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_feature_categories", x => x._id);
                });

            migrationBuilder.CreateTable(
                name: "features",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    feature_name = table.Column<string>(type: "VARCHAR(100)", nullable: false),
                    active = table.Column<string>(type: "text", nullable: false),
                    feature_code = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    feature_category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_features", x => x._id);
                    table.ForeignKey(
                        name: "FK_features_feature_categories_feature_category_id",
                        column: x => x.feature_category_id,
                        principalTable: "feature_categories",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "car_features",
                columns: table => new
                {
                    _id = table.Column<Guid>(type: "uuid", nullable: false),
                    car_id = table.Column<Guid>(type: "uuid", nullable: false),
                    feature_id = table.Column<Guid>(type: "uuid", nullable: false),
                    active = table.Column<bool>(type: "boolean", nullable: false),
                    date_created = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date_updated = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true),
                    date_deleted = table.Column<DateTime>(type: "TIMESTAMPTZ", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_car_features", x => x._id);
                    table.ForeignKey(
                        name: "FK_car_features_cars_car_id",
                        column: x => x.car_id,
                        principalTable: "cars",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_car_features_features_feature_id",
                        column: x => x.feature_id,
                        principalTable: "features",
                        principalColumn: "_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_car_features_car_id",
                table: "car_features",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_car_features_feature_id",
                table: "car_features",
                column: "feature_id");

            migrationBuilder.CreateIndex(
                name: "IX_features_feature_category_id",
                table: "features",
                column: "feature_category_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "car_features");

            migrationBuilder.DropTable(
                name: "features");

            migrationBuilder.DropTable(
                name: "feature_categories");

            migrationBuilder.DropColumn(
                name: "exterior_color_code",
                table: "cars");

            migrationBuilder.DropColumn(
                name: "interior_color_code",
                table: "cars");

            migrationBuilder.RenameColumn(
                name: "accident",
                table: "cars",
                newName: "Accident");

            migrationBuilder.RenameColumn(
                name: "drivetrain",
                table: "cars",
                newName: "drive_terrain");
        }
    }
}
