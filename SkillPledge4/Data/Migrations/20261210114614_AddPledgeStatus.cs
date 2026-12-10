using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillPledge4.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPledgeStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Pledges",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Accepted");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Pledges");
        }
    }
}
