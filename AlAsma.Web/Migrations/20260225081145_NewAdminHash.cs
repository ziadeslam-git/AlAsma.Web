using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlAsma.Web.Migrations
{
    /// <inheritdoc />
    public partial class NewAdminHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$bSNSibxbibTe26c3u8.zfO5vHFjNuj.esp1stZcTp.X1exfn0xGgW");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$filed9Y3RmKDSBTa6I2VeeGnqFqXlVEFMDTkdBDOXHOjQFckHSfmS");
        }
    }
}
