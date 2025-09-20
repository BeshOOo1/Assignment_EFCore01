using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignment_EFCore01.Migrations
{
    /// <inheritdoc />
    public partial class AddingRelationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Instructors",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManagerId",
                table: "departments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TopicId",
                table: "courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_DepartmentId",
                table: "students",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourse_CourseId",
                table: "StudentCourse",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Instructors_DepartmentId",
                table: "Instructors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_departments_ManagerId",
                table: "departments",
                column: "ManagerId",
                unique: true,
                filter: "[ManagerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_courses_TopicId",
                table: "courses",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseIns_CourseId",
                table: "CourseIns",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseIns_Instructors_InstructorId",
                table: "CourseIns",
                column: "InstructorId",
                principalTable: "Instructors",
                principalColumn: "InstructorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseIns_courses_CourseId",
                table: "CourseIns",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_courses_topics_TopicId",
                table: "courses",
                column: "TopicId",
                principalTable: "topics",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_departments_Instructors_ManagerId",
                table: "departments",
                column: "ManagerId",
                principalTable: "Instructors",
                principalColumn: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Instructors_departments_DepartmentId",
                table: "Instructors",
                column: "DepartmentId",
                principalTable: "departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_courses_CourseId",
                table: "StudentCourse",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_students_StudentId",
                table: "StudentCourse",
                column: "StudentId",
                principalTable: "students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_students_departments_DepartmentId",
                table: "students",
                column: "DepartmentId",
                principalTable: "departments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseIns_Instructors_InstructorId",
                table: "CourseIns");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseIns_courses_CourseId",
                table: "CourseIns");

            migrationBuilder.DropForeignKey(
                name: "FK_courses_topics_TopicId",
                table: "courses");

            migrationBuilder.DropForeignKey(
                name: "FK_departments_Instructors_ManagerId",
                table: "departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructors_departments_DepartmentId",
                table: "Instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_courses_CourseId",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_students_StudentId",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_students_departments_DepartmentId",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_students_DepartmentId",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_StudentCourse_CourseId",
                table: "StudentCourse");

            migrationBuilder.DropIndex(
                name: "IX_Instructors_DepartmentId",
                table: "Instructors");

            migrationBuilder.DropIndex(
                name: "IX_departments_ManagerId",
                table: "departments");

            migrationBuilder.DropIndex(
                name: "IX_courses_TopicId",
                table: "courses");

            migrationBuilder.DropIndex(
                name: "IX_CourseIns_CourseId",
                table: "CourseIns");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "students");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Instructors");

            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "departments");

            migrationBuilder.DropColumn(
                name: "TopicId",
                table: "courses");
        }
    }
}
