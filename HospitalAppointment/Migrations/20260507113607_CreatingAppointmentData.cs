using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalAppointment.Migrations
{
    /// <inheritdoc />
    public partial class CreatingAppointmentData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Appointments (patientName, date, time, doctorId) values ('Isador Gritsunov', '2/9/2026', '12:34 AM', 4);insert into Appointments (patientName, date, time, doctorId) values ('Rodrique Waight', '1/2/2026', '11:22 AM', 6);insert into Appointments (patientName, date, time, doctorId) values ('Lilas Kleinfeld', '11/30/2025', '2:14 PM', 5);insert into Appointments (patientName, date, time, doctorId) values ('Amalita Bezants', '2/8/2026', '5:25 PM', 6);insert into Appointments (patientName, date, time, doctorId) values ('Jared Hartzogs', '9/2/2026', '6:14 AM', 4);insert into Appointments (patientName, date, time, doctorId) values ('Kordula Vaan', '6/19/2027', '5:18 AM', 2);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from Appointments");
        }
    }
}
