using Microsoft.EntityFrameworkCore;
using MyLib.Data;

namespace Documents
{
    public class DataContext : DbContext
    {

        public DbSet<PassportDB> Passports { get; set; }
        public DbSet<EducationDocumentDB> EducationDocuments { get; set; }
        public DbSet<EducationDocumentTypeModel> EducationDocumentTypeModels { get; set; } //? в другую бд
        public DbSet<EducationLevelModel> EducationLevelModels { get; set; } //? в другую бд
        public DbSet<FileDB> Files { get; set; }
        public DataContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<PassportDB>().HasKey(x => x.UserId);
            modelBuilder.Entity<PassportDB>().ToTable("passports");

            modelBuilder.Entity<EducationLevelModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationLevelModel>().ToTable("EducationLevelModels");

            modelBuilder.Entity<EducationDocumentTypeModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationDocumentTypeModel>().ToTable("EducationDocumentTypeModels");

            modelBuilder.Entity<EducationDocumentDB>().HasKey(e => e.UserId);
            modelBuilder.Entity<EducationDocumentDB>().ToTable("EducationDocuments");
            
            modelBuilder.Entity<FileDB>().HasKey(e => e.Id);
            modelBuilder.Entity<FileDB>().ToTable("Files");

            base.OnModelCreating(modelBuilder);

        }
    }
}
