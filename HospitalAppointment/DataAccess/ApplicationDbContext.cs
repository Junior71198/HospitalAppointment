

namespace HospitalAppointment.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
            public DbSet<Doctor> Doctors { get; set; }
            
            public DbSet<Appointment> Appointments { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog = HospitalAppointment ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
