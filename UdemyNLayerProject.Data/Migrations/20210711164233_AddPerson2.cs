using Microsoft.EntityFrameworkCore.Migrations;

namespace UdemyNLayerProject.Data.Migrations
{
    public partial class AddPerson2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SirName",
                table: "Persons",
                newName: "SureName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SureName",
                table: "Persons",
                newName: "SirName");
        }
    }
}
