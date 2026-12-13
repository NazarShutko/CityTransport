using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CityTransport.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    StartStop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EndStop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Buses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoardNumber = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    ModelName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    LastInspection = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Buses_Routes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "Routes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Routes",
                columns: new[] { "Id", "EndStop", "Number", "StartStop" },
                values: new object[,]
                {
                    { 1, "Центр", "1", "Вокзал" },
                    { 2, "Ринок", "5", "Центр" },
                    { 3, "Вокзал", "12", "Ринок" }
                });

            migrationBuilder.InsertData(
                table: "Buses",
                columns: new[] { "Id", "BoardNumber", "LastInspection", "ModelName", "Price", "RouteId", "Seats", "Year" },
                values: new object[,]
                {
                    { 1, "КР-101", new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Богдан А092", 900000, 1, 40, 2008 },
                    { 2, "КР-102", new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Богдан А092", 1200000, 1, 40, 2012 },
                    { 3, "КР-103", new DateTime(2025, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Еталон А08116", 1500000, 1, 35, 2015 },
                    { 4, "КР-104", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "МАЗ 203", 4500000, 1, 100, 2018 },
                    { 5, "КР-205", new DateTime(2024, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ЛАЗ А183", 800000, 2, 90, 2006 },
                    { 6, "КР-206", new DateTime(2025, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ataman A092", 2500000, 2, 40, 2020 },
                    { 7, "КР-207", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Electron A185", 7000000, 2, 110, 2021 },
                    { 8, "КР-312", new DateTime(2025, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Богдан А701", 1000000, 3, 105, 2009 },
                    { 9, "КР-313", new DateTime(2025, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "МАЗ 103", 3800000, 3, 100, 2016 },
                    { 10, "КР-314", new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ataman D093", 3000000, 3, 30, 2023 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buses_BoardNumber",
                table: "Buses",
                column: "BoardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buses_RouteId",
                table: "Buses",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_Number",
                table: "Routes",
                column: "Number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Buses");

            migrationBuilder.DropTable(
                name: "Routes");
        }
    }
}
