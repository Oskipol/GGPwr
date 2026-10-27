using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GGPwr.Api.Migrations
{
    /// <inheritdoc />
    public partial class CourseRestrict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "messages");

            migrationBuilder.AddForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups",
                column: "course_id",
                principalTable: "courses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "messages",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "fk_class_groups_courses_course_id",
                table: "class_groups",
                column: "course_id",
                principalTable: "courses",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
