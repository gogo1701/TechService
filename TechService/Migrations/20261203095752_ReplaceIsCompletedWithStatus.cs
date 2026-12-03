using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechService.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceIsCompletedWithStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "RepairOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [RepairOrders] SET [Status] = CASE WHEN [IsCompleted] = 1 THEN N'Completed' ELSE N'Received' END;");

            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [RepairOrders] WHERE [Status] IS NULL) THROW 51000, 'Repair order status backfill left null values.', 1;");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "RepairOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "RepairOrders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "RepairOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(
                "UPDATE [RepairOrders] SET [IsCompleted] = CASE WHEN [Status] IN (N'Completed', N'Delivered') THEN 1 ELSE 0 END;");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RepairOrders");
        }
    }
}
