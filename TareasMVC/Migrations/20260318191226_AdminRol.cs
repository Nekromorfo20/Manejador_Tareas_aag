using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TareasMVC.Migrations
{
    /// <inheritdoc />
    public partial class AdminRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS(SELECT Id From AspNetRoles WHERE Id = '44aca090-134d-4d8e-b199-66492c406125')
                BEGIN
	                INSERT INTO AspNetRoles (Id, [Name], [NormalizedName])
	                VALUES ('44aca090-134d-4d8e-b199-66492c406125', 'admin', 'ADMIN');
                END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE AspNetRoles WHERe Id = '44aca090-134d-4d8e-b199-66492c406125';
            ");
        }
    }
}
