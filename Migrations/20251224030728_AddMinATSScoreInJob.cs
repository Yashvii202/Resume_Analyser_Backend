using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResumeJobProject.Migrations
{
    /// <inheritdoc />
    public partial class AddMinATSScoreInJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MinimumATSScore",
                table: "Job",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinimumATSScore",
                table: "Job");
        }
    }
}
