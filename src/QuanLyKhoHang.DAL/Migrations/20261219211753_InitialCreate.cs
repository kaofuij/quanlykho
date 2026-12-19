using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace QuanLyKhoHang.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Provider chưa xuất charset/collation thành SQL từ annotation.
            // Thiết lập trước khi tạo bảng để không phụ thuộc mặc định của server.
            migrationBuilder.Sql("ALTER DATABASE CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;");

            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NhapKho",
                columns: table => new
                {
                    MaNhap = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NgayNhap = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    GhiChu = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhapKho", x => x.MaNhap);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "SanPham",
                columns: table => new
                {
                    MaSanPham = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    TenSanPham = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    DanhMuc = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    DonViTinh = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: true),
                    SoLuongTon = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    GiaNhap = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    GiaBan = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false),
                    TrangThai = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPham", x => x.MaSanPham);
                    table.CheckConstraint("CK_SanPham_GiaBan", "`GiaBan` >= 0");
                    table.CheckConstraint("CK_SanPham_GiaNhap", "`GiaNhap` >= 0");
                    table.CheckConstraint("CK_SanPham_SoLuongTon", "`SoLuongTon` >= 0");
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "XuatKho",
                columns: table => new
                {
                    MaXuat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NgayXuat = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    GhiChu = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XuatKho", x => x.MaXuat);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "ChiTietNhap",
                columns: table => new
                {
                    MaChiTietNhap = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    MaNhap = table.Column<int>(type: "int", nullable: false),
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietNhap", x => x.MaChiTietNhap);
                    table.CheckConstraint("CK_ChiTietNhap_DonGia", "`DonGia` >= 0");
                    table.CheckConstraint("CK_ChiTietNhap_SoLuong", "`SoLuong` > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietNhap_NhapKho_MaNhap",
                        column: x => x.MaNhap,
                        principalTable: "NhapKho",
                        principalColumn: "MaNhap",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietNhap_SanPham_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPham",
                        principalColumn: "MaSanPham",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateTable(
                name: "ChiTietXuat",
                columns: table => new
                {
                    MaChiTietXuat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    MaXuat = table.Column<int>(type: "int", nullable: false),
                    MaSanPham = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(15,2)", precision: 15, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietXuat", x => x.MaChiTietXuat);
                    table.CheckConstraint("CK_ChiTietXuat_DonGia", "`DonGia` >= 0");
                    table.CheckConstraint("CK_ChiTietXuat_SoLuong", "`SoLuong` > 0");
                    table.ForeignKey(
                        name: "FK_ChiTietXuat_SanPham_MaSanPham",
                        column: x => x.MaSanPham,
                        principalTable: "SanPham",
                        principalColumn: "MaSanPham",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChiTietXuat_XuatKho_MaXuat",
                        column: x => x.MaXuat,
                        principalTable: "XuatKho",
                        principalColumn: "MaXuat",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_0900_ai_ci");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhap_MaNhap",
                table: "ChiTietNhap",
                column: "MaNhap");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietNhap_MaSanPham",
                table: "ChiTietNhap",
                column: "MaSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietXuat_MaSanPham",
                table: "ChiTietXuat",
                column: "MaSanPham");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietXuat_MaXuat",
                table: "ChiTietXuat",
                column: "MaXuat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietNhap");

            migrationBuilder.DropTable(
                name: "ChiTietXuat");

            migrationBuilder.DropTable(
                name: "NhapKho");

            migrationBuilder.DropTable(
                name: "SanPham");

            migrationBuilder.DropTable(
                name: "XuatKho");
        }
    }
}
