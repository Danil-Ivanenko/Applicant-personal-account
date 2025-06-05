using Microsoft.EntityFrameworkCore;
using MyLib.Data;
using MyLib.enums;

namespace General
{
    public class DataContext : DbContext
    {

        public DbSet<EntrantEducationProgram>  EntrantPrograms { get; set; }
        public DbSet<EducationProgramModel> EducationProgramModels { get; set; }
        public DbSet<EducationDocumentTypeModel> EducationDocumentTypeModels { get; set; }
        public DbSet<EducationLevelModel> EducationLevelModels { get; set; } 
        public DbSet<FacultyModel> Faculties { get; set; }

        public DbSet<ImportData> importData { get; set; }
        public DataContext(DbContextOptions options) : base(options) { }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntrantEducationProgram>().HasKey(e => e.Id);
            modelBuilder.Entity<EntrantEducationProgram>().ToTable("EntrantPrograms");
            
            modelBuilder.Entity<EducationProgramModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationProgramModel>().ToTable("EducationProgramModels");

            modelBuilder.Entity<EducationLevelModel>().HasKey(e => e.Id);
            modelBuilder.Entity<EducationLevelModel>().ToTable("EducationLevelModels");


            modelBuilder.Entity<FacultyModel>().HasKey(x => x.Id);
            modelBuilder.Entity<FacultyModel>().ToTable("Faculties");

            modelBuilder.Entity<EducationDocumentTypeModel>()
            .HasOne(ed => ed.EducationLevel)
            .WithMany();

            modelBuilder.Entity<ImportData>().HasKey(e => e.importType);
            modelBuilder.Entity<ImportData>().ToTable("ImportStatuses");
            modelBuilder.Entity<ImportData>().HasData(
               new ImportData { importType = ImportType.EdLevels, status = ImportStatus.NotHappen },
               new ImportData { importType = ImportType.DocTypes, status = ImportStatus.NotHappen },
               new ImportData { importType = ImportType.Faculties, status = ImportStatus.NotHappen },
               new ImportData { importType = ImportType.Programs, status = ImportStatus.NotHappen }
            );

            base.OnModelCreating(modelBuilder);

        }
    }

}
