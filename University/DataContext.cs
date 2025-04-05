using Microsoft.EntityFrameworkCore;
using University.Data;

namespace University
{
    public class DataContext : DbContext
    {

        public DbSet<RefreshTokenDB> RefreshTokens { get; set; }
        public DbSet<EntrantDB> Entrants { get; set; }
        public DbSet<FacultyModel> Faculties { get; set; }
        public DbSet<ManagerProfileDB> Managers { get; set; }
        public DbSet<AdminDB> Admins { get; set; }
        public DbSet<BlacklistTokenDB> BlacklistTokens { get; set; }
        public DataContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
      
            modelBuilder.Entity<RefreshTokenDB>().HasKey(x => x.Id);
            modelBuilder.Entity<RefreshTokenDB>().ToTable("refreshTokens");

            modelBuilder.Entity<BlacklistTokenDB>().HasKey(x => x.Token);
            modelBuilder.Entity<BlacklistTokenDB>().ToTable("blacklistTokens");

            modelBuilder.Entity<EntrantDB>().HasKey(x => x.Id);
            modelBuilder.Entity<EntrantDB>().ToTable("Entrants");

            modelBuilder.Entity<FacultyModel>().HasKey(x => x.Id);
            modelBuilder.Entity<FacultyModel>().ToTable("Faculties");

            modelBuilder.Entity<ManagerProfileDB>().HasKey(x => x.Id);
            modelBuilder.Entity<ManagerProfileDB>().ToTable("Managers");

            modelBuilder.Entity<AdminDB>().HasKey(x => x.Id);
            modelBuilder.Entity<AdminDB>().ToTable("Admins");

            base.OnModelCreating(modelBuilder);

            

            
        }
    }
}
