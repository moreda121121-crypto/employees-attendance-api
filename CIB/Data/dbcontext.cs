using CIB.model;
using Microsoft.EntityFrameworkCore;

namespace CIB.Data
{
   
        public class dbcontext : DbContext
        {
        public dbcontext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>().ToTable("Employee");
            modelBuilder.Entity<Department>().ToTable("Department");
            modelBuilder.Entity<users> ().ToTable("users");
            modelBuilder.Entity<OtpEntry>().ToTable("OtpEntrys");
            modelBuilder.Entity<Attendance>()
      .HasKey(a => a.AttendanceId);

            

    }






}


}
