using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ONboarding.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newchanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubmittedAt",
                table: "AdmissionApplications",
                newName: "SubmissionDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubmissionDate",
                table: "AdmissionApplications",
                newName: "SubmittedAt");
        }
    }
}
