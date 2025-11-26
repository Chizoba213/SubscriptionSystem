using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SubscriptionSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AppMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Subscriptions",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$5uwuy0voDVXoXJmbFKeV1uyu/M8tY8aX5CyX9TrKsm/XP6VBjaoJ6");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$ogUUUDwVS9Acfyfn.xaKmuIa1tW4keUT8QQX.TA8pqyyodIy2sUWK");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$sVt6pLr9rOqNhZrCshuE1.NJ1yTOuwrBDXI1t.DikuUBPcorAvKkO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Subscriptions");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$Ii36QiISG15ObrSMLmY7Y.pp9M9qHnEdUgL6xvLrG4a/VKpSoh.FG");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$q5xdijcNMhQ00SAknwDN7OeYBRscNIcINayisHSPL8VK9MoVn47b.");

            migrationBuilder.UpdateData(
                table: "Subscribers",
                keyColumn: "SubscriberId",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$6boxyB3wYRUwtFjINAM/E.zNS8vY1/U5PnEawVbszyQyTxN20Ac46");
        }
    }
}
