using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Covid19.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BenhNhan",
                columns: new[] { "MaBN", "BNTXG", "GhiChu", "MaTT", "TenBN" },
                values: new object[] { "BN4883", null, "Cách ly ngay sau khi nhập cảnh tại TP. Hồ Chí Minh", 4, "Nguyễn Văn K" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BenhNhan",
                keyColumn: "MaBN",
                keyValue: "BN4883");
        }
    }
}
