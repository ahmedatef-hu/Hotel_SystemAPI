using Hotel_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel_System.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDBContext()
        {
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Staff> Staffs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>()
                .HasMany(s => s.Staffs)
                .WithMany(s => s.Guests);


            modelBuilder.Entity<Room>()
                .HasOne(g => g.Guest)
                .WithOne(g => g.Room)
                .HasForeignKey<Room>(c => c.GuestId);


            modelBuilder.Entity<Department>()
                .HasMany(c => c.Staffs)
                .WithOne(c => c.Department)
                .HasForeignKey(c => c.DepartmentId);
        }

    }
}
