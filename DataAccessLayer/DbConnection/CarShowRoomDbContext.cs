using System.Reflection;
using Car.Model;
using Microsoft.EntityFrameworkCore;
using Car.Model.Models;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccessLayer
{
    public class CarShowRoomDbContext : DbContext
    {
        public CarShowRoomDbContext(DbContextOptions<CarShowRoomDbContext> options)  : base(options){}

        public DbSet<CarModel>? Cars { get; set; } = default;
        public DbSet<EngineModel>? Engines { get; set; } = default;
        public DbSet<CustumerModel>? Custumers { get; set; } = default;
        public DbSet<CustumerProfileModel>? CustumerProfiles { get; set; } = default;
        public DbSet<OrderModel>? Orders { get; set; } = default;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            
            //Unique Vin
            modelBuilder.Entity<CarModel>().HasIndex(p => p.Vin).IsUnique();

            //One -> one
            modelBuilder.Entity<CustumerModel>()
                .HasOne(c => c.Profile)
                .WithOne(p => p.Custumer)
                .HasForeignKey<CustumerProfileModel>(p => p.CustumerId);
            
            //One -> many
            modelBuilder.Entity<OrderModel>()
                .HasOne(c => c.Custumer)
                .WithMany(o => o.Orders)
                .HasForeignKey(c => c.CustumerId);
            //One -> many
            modelBuilder.Entity<OrderModel>().HasOne(o => o.Car).WithMany(o => o.Orders).HasForeignKey(o => o.CarId);
            
            //Many -> many
            modelBuilder.Entity<CarModel>().HasMany(c => c.Engines).WithMany(e => e.Cars)
                .UsingEntity(j => j.ToTable("CarEngine"));
        }
        
        public class CarShowRoomDbContextFactory : IDesignTimeDbContextFactory<CarShowRoomDbContext>
        {
            public CarShowRoomDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<CarShowRoomDbContext>();
                optionsBuilder.UseNpgsql("Host=localhost;Database=CarShowRoomDb;Username=postgres;Password=1111");

                return new CarShowRoomDbContext(optionsBuilder.Options);
            }
        }
    }
}