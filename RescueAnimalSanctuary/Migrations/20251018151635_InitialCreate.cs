using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RescueAnimalSanctuary.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Diets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Animals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Species = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Breed = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DietId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Animals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Animals_Diets_DietId",
                        column: x => x.DietId,
                        principalTable: "Diets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Diets",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Carnivore" },
                    { 2, "Omnivore" },
                    { 3, "Herbivore" }
                });

            migrationBuilder.InsertData(
                table: "Animals",
                columns: new[] { "Id", "Age", "Breed", "Description", "DietId", "ImageUrl", "Name", "Species", "Weight" },
                values: new object[,]
                {
                    { 1, 5, "African Lion", "Majestic king of the savannah.", 1, "", "Leo", "Lion", 420.5 },
                    { 2, 8, "Bengal Tiger", "A powerful and solitary hunter.", 1, "", "Shere Khan", "Tiger", 500.0 },
                    { 3, 10, "Grizzly Bear", "A friendly and gentle giant.", 2, "", "Baloo", "Bear", 600.20000000000005 },
                    { 4, 15, "American Alligator", "A patient predator of the swamp.", 1, "", "Wally", "Alligator", 550.79999999999995 },
                    { 5, 3, "Capuchin", "A clever and mischievous primate.", 3, "", "Abu", "Monkey", 8.6999999999999993 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Animals_DietId",
                table: "Animals",
                column: "DietId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Animals");

            migrationBuilder.DropTable(
                name: "Diets");
        }
    }
}
