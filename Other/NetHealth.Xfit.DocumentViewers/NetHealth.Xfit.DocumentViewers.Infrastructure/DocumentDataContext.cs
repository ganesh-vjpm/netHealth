using Microsoft.EntityFrameworkCore;
using NetHealth.Data.General.Standard;
using NetHealth.Data.General.Standard.Repository;
using NetHealth.DocumentEntities;
using NetHealth.Xfit.DocumentViewers.Domain;
using NetHealth.Xfit.DocumentViewers.Infrastructure.EntityConfigurations;
using System.Threading.Tasks;
using Visit = NetHealth.Xfit.DocumentViewers.Domain.Visit;

namespace NetHealth.Xfit.DocumentViewers.Infrastructure
{
    public class DocumentDataContext : DbContext, IDboContext<DocumentDataContext>
    {
        public DbSet<DocumentArchive> Users { get; set; }
        public DbSet<FacilitySettingsInstance> FacilitySettingsInstances { get; set; }
        public DbSet<FacilitySettingsItem> FacilitySettingsItems { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<StorageLocation> StorageLocations { get; set; }
        public DbSet<DocumentationFacilityView> DocumentationFacilityViews { get; set; }
        public DbSet<DocumentationFacilityViewControl> DocumentationFacilityViewControl { get; set; }
        public DbSet<DocumentationViewControl> DocumentationViewControls { get; set; }
        public DbSet<DocumentLibrary> DocumentLibrary { get; set; }
        public DbSet<ElectronicSignature> ElectronicSignatures { get; set; }
        public DbSet<FacilityFooter> FacilityFooters { get; set; }
        public DbSet<FacilityHeader> FacilityHeaders { get; set; }
        public DbSet<FacilityBarCode> FacilityBarCodes { get; set; }
        public DbSet<DocumentPrintLayoutControls> DocumentPrintLayoutControls {get;set;}
        public DbSet<TreatmentCycle> TreatmentCyles { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<DocumentHistoryEntity> DocumentHistory { get; set; }
        public DbSet<ComponentOfCareInfo> ComponentOfCareInfos { get; set; }
        public DbSet<Addendum> Addendums { get; set; }
        public DbSet<PatientProtectedInformationModel> PatientProtectedInformation { get; set; }

        public DocumentDataContext(DbContextOptions<DocumentDataContext> options) : base(options)
        {

        }
        public EntityRepository<K> GetEntityRepository<K>() where K : class, new()
        {
            return new EntityRepository<K>(this);
        }

        public Task<int> SaveChangesAsync()
        {
          return base.SaveChangesAsync();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new DocumentArchiveConfiguration())
                .ApplyConfiguration(new FacilitySettingsInstanceConfiguration())
                .ApplyConfiguration(new FacilitySettingsItemConfiguration())
                .ApplyConfiguration(new MasterDocumentOptionConfiguration())
                .ApplyConfiguration(new DocumentFacilityOptionsConfiguration())
                .ApplyConfiguration(new VisitConfiguration())
                .ApplyConfiguration(new FacilityConfiguration())
                .ApplyConfiguration(new StorageLocationConfiguration())
                .ApplyConfiguration(new ComponentOfCareConfiguration())
                .ApplyConfiguration(new DocumentationFacilityViewConfiguration())
                .ApplyConfiguration(new DocumentationFacilityViewControlConfiguration())
                .ApplyConfiguration(new DocumentationViewControlConfiguration())
                .ApplyConfiguration(new DocumentLibraryConfiguration())
                .ApplyConfiguration(new ElectronicSignatureConfiguration())
                .ApplyConfiguration(new DocumentPrintLayoutControlsConfiguration())
                .ApplyConfiguration(new FacilityHeaderConfiguration())
                .ApplyConfiguration(new FacilityFooterConfiguration())

                .ApplyConfiguration(new FacilityBarCodeConfiguration())
                .ApplyConfiguration(new TreatmentCycleConfiguration())
                .ApplyConfiguration(new PhysicianConfiguration())
                .ApplyConfiguration(new ComponentOfCareInfoConfiguration())
                .ApplyConfiguration(new VisitTypeConfiguration())
                .ApplyConfiguration(new PhysicianTitleConfiguration())
                .ApplyConfiguration(new PrimaryPayerConfiguration())
                .ApplyConfiguration(new DocumentHistoryConfiguration())
                .ApplyConfiguration(new AddendumConfiguration())
                .ApplyConfiguration(new ClinicianConfiguration())
                .ApplyConfiguration(new ReDocLegacyClinicalDocumentConfiguration())
                .ApplyConfiguration(new HomeHealthCompanyConfiguration())
                .ApplyConfiguration(new PatientProtectedInformationConfiguration())
                .ApplyConfiguration(new CustomPharmacyConfiguration())
                .ApplyConfiguration(new FacilityEducationAssessmentBarriersToLearningSettingsConfiguration());
        }

    }
}
