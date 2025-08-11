using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelpdeskModule.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServiceTrackersForEmpMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "emp_master",
                columns: table => new
                {
                    EMP_CODE = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    EMP_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EMP_PASS = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EMP_TYPE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GENDER = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MARITAL_STATUS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PINCODE = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    FATHER_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ADDRESS = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    JOIN_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    POST = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GRADE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CATEGORY = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DEPARTMENT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: true),
                    BRANCH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BRANCH_DISTRICT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AREA_ID = table.Column<int>(type: "int", nullable: true),
                    AREA_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    REGION = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    STATE_ID = table.Column<int>(type: "int", nullable: true),
                    STATE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    STATUS = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    POS_POC = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LOCALBODY_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PHONE = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    QUALIFICATION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EXPERIENCE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MAILID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NATIVE_STATE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RESIGN_ENTER_DT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RELIEVING_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DISCONTINUE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EMP_ROLE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emp_master", x => x.EMP_CODE);
                });

            migrationBuilder.CreateTable(
                name: "Employees_registration",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees_registration", x => x.EmployeeID);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTrackers",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedByEmployeeID = table.Column<int>(type: "int", nullable: false),
                    ProblemType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Hold = table.Column<string>(type: "nvarchar(1)", nullable: false, defaultValue: "N"),
                    Resolved = table.Column<string>(type: "nvarchar(1)", nullable: false, defaultValue: "N"),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    HoldDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EMP_NAME = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PHONE = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    DEPARTMENT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BRANCH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MAILID = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTrackers", x => x.TicketID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emp_master");

            migrationBuilder.DropTable(
                name: "Employees_registration");

            migrationBuilder.DropTable(
                name: "ServiceTrackers");
        }
    }
}
