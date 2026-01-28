using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResumeJobProject.Migrations
{
    /// <inheritdoc />
    public partial class AnalysisIdNotnullInJobApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_ResumeAnalysis_AnalysisId",
                table: "JobApplication");

            migrationBuilder.AlterColumn<int>(
                name: "AnalysisId",
                table: "JobApplication",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_ResumeAnalysis_AnalysisId",
                table: "JobApplication",
                column: "AnalysisId",
                principalTable: "ResumeAnalysis",
                principalColumn: "AnalysisId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplication_ResumeAnalysis_AnalysisId",
                table: "JobApplication");

            migrationBuilder.AlterColumn<int>(
                name: "AnalysisId",
                table: "JobApplication",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplication_ResumeAnalysis_AnalysisId",
                table: "JobApplication",
                column: "AnalysisId",
                principalTable: "ResumeAnalysis",
                principalColumn: "AnalysisId");
        }
    }
}
