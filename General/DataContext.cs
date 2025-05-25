using Microsoft.EntityFrameworkCore;
using MyLib.Data;

namespace General
{
    public class DataContext : DbContext
    {

        public DbSet<EntrantEducationProgram>  EntrantPrograms { get; set; }
        public DbSet<EducationProgramModel> EducationProgramModels { get; set; }
        public DbSet<EducationDocumentTypeModel> EducationDocumentTypeModels { get; set; }
        public DbSet<EducationLevelModel> EducationLevelModels { get; set; }
        public DbSet<FacultyModel> Faculties { get; set; }
        public DataContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntrantEducationProgram>().HasKey(e => e.Id);
            modelBuilder.Entity<EntrantEducationProgram>().ToTable("EntrantPrograms");
            
            modelBuilder.Entity<EducationProgramModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationProgramModel>().ToTable("EducationProgramModels");

            modelBuilder.Entity<EducationLevelModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationLevelModel>().ToTable("EducationLevelModels");

            //modelBuilder.Entity<EducationDocumentTypeModel>().HasKey(e => e.Id);
            //modelBuilder.Entity<EducationDocumentTypeModel>().ToTable("EducationDocumentTypeModels");
            modelBuilder.Entity<FacultyModel>().HasKey(x => x.Id);
            modelBuilder.Entity<FacultyModel>().ToTable("Faculties");

            modelBuilder.Entity<EducationDocumentTypeModel>()
            .HasOne(ed => ed.EducationLevel)
            .WithMany(); 



            base.OnModelCreating(modelBuilder);

        }
    }

}
