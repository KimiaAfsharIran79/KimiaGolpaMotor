using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DomainModel.Migrations
{
    /// <inheritdoc />
    public partial class AddFileManagementAndFileType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PointTransactions_RewardDeliveryStatuses_RewardDeliveryStatusID",
                table: "PointTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PointTransactions_RewardRequests_RewardRequestID",
                table: "PointTransactions");

            migrationBuilder.AlterColumn<int>(
                name: "RewardRequestID",
                table: "PointTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "RewardDeliveryStatusID",
                table: "PointTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ProvinceID",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CityID",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "FileType",
                columns: table => new
                {
                    FileTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileTypeName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FileTypeExtensions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__FileType__0896767EC643F8A8", x => x.FileTypeID);
                });

            migrationBuilder.CreateTable(
                name: "FileManagement",
                columns: table => new
                {
                    FileID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileTypeID = table.Column<int>(type: "int", nullable: false),
                    ProductID = table.Column<long>(type: "bigint", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Alt = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: true),
                    UploadingUserID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    ThumbnailFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__FileMana__6F0F989F5B531644", x => x.FileID);
                    table.ForeignKey(
                        name: "FK_FileManagement_FileType",
                        column: x => x.FileTypeID,
                        principalTable: "FileType",
                        principalColumn: "FileTypeID");
                    table.ForeignKey(
                        name: "FK_FileManagement_Product",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileManagement_FileTypeID",
                table: "FileManagement",
                column: "FileTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_FileManagement_ProductID",
                table: "FileManagement",
                column: "ProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_PointTransactions_RewardDeliveryStatuses_RewardDeliveryStatusID",
                table: "PointTransactions",
                column: "RewardDeliveryStatusID",
                principalTable: "RewardDeliveryStatuses",
                principalColumn: "RewardDeliveryStatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_PointTransactions_RewardRequests_RewardRequestID",
                table: "PointTransactions",
                column: "RewardRequestID",
                principalTable: "RewardRequests",
                principalColumn: "RewardRequestID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PointTransactions_RewardDeliveryStatuses_RewardDeliveryStatusID",
                table: "PointTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PointTransactions_RewardRequests_RewardRequestID",
                table: "PointTransactions");

            migrationBuilder.DropTable(
                name: "FileManagement");

            migrationBuilder.DropTable(
                name: "FileType");

            migrationBuilder.AlterColumn<int>(
                name: "RewardRequestID",
                table: "PointTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RewardDeliveryStatusID",
                table: "PointTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProvinceID",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CityID",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PointTransactions_RewardDeliveryStatuses_RewardDeliveryStatusID",
                table: "PointTransactions",
                column: "RewardDeliveryStatusID",
                principalTable: "RewardDeliveryStatuses",
                principalColumn: "RewardDeliveryStatusID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PointTransactions_RewardRequests_RewardRequestID",
                table: "PointTransactions",
                column: "RewardRequestID",
                principalTable: "RewardRequests",
                principalColumn: "RewardRequestID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
