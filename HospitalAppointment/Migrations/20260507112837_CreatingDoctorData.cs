using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalAppointment.Migrations
{
    /// <inheritdoc />
    public partial class CreatingDoctorData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Doctors (name, doctorImg, specialization) values ('Oralla Bondy', 'doctor1.png', 'Dermatology');insert into Doctors (name, doctorImg, specialization) values ('Austina Belf', 'doctor1.png', 'Pediatrics');insert into Doctors (name, doctorImg, specialization) values ('Delcina Taylot', 'doctor6.png', 'Neurology');insert into Doctors (name, doctorImg, specialization) values ('Dehlia Willows', 'doctor4.png', 'Pediatrics');insert into Doctors (name, doctorImg, specialization) values ('Teador MacAllaster', 'doctor5.png', 'Neurology');insert into Doctors (name, doctorImg, specialization) values ('Joshia Gaythwaite', 'doctor5.png', 'Oncology');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Delete from Doctors");
        }
    }
}
