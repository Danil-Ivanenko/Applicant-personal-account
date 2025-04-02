using Microsoft.EntityFrameworkCore;
using University.Data;

namespace University
{
    public class DataContext : DbContext
    {

        public DbSet<RefreshTokenDb> RefreshTokens { get; set; }
        public DbSet<EntrantDB> Entrants { get; set; }
        public DataContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
      
            modelBuilder.Entity<RefreshTokenDb>().HasKey(x => x.Id);
            //modelBuilder.Entity<RefreshTokenDb>().ToTable("refreshTokens");
            //modelBuilder.Entity<RefreshTokenDb>().

            modelBuilder.Entity<EntrantDB>().HasKey(x => x.Id);



            base.OnModelCreating(modelBuilder);

            

            
        }
    }
}
