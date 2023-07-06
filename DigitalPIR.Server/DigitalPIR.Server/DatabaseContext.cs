using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options)
        {

        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyDataFlags> CompanyDataFlags { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<UserType> UserTypes { get; set; }
        public DbSet<Permits> Permits { get; set; }
        public DbSet<PartMaster> PartsMaster { get; set; }
        public DbSet<Plants> Plants { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<ContactGroup> ContactGroups { get; set; }
        public DbSet<VehicleModel> VehicleModels { get; set; }
        public DbSet<DefectsCategory> DefectsCategories { get; set; }
        public DbSet<FaultyPart> FaultyParts { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<PIR> PIR { get; set; }
        public DbSet<OverseasSupplierInformation> OverseasSupplierInformation { get; set; }
        public DbSet<ReviewedParts> ReviewedParts { get; set; }
        public DbSet<ResourceUri> ResourceUris { get; set; }
        public DbSet<PIR_ActionHistory> PIR_ActionHistories { get; set; }
        public DbSet<Areas> Areas { get; set; }
        public DbSet<FileUpload> FileUpload { get; set; }
        public DbSet<_8D> _8Ds { get; set; }
        public DbSet<Locations> Locations { get; set; }
        public DbSet<PartStatus> PartStatuses { get; set; }
        public DbSet<NGTicket> NGTickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<PIR_EditionHistory>().HasNoKey();

            /* Modifying Entities Cascade Action So that if one is deleted it does not affect 
             * The rest of the data unless it's wanted as a feature
             */

            modelBuilder.Entity<PartMaster>(
                e =>
                {
                    e.HasOne(p => p.MotherCompanyStaff)
                    .WithMany()
                    .OnDelete(DeleteBehavior.SetNull);

                    e.HasOne(p => p.CompasStaff)
                    .WithMany()
                    .OnDelete(DeleteBehavior.ClientSetNull);

                    e.HasOne(p => p.Company)
                    .WithMany()
                    .OnDelete(DeleteBehavior.Cascade);
                }
            );

            modelBuilder.Entity<Users>(e =>
            {
                e.HasOne(p => p.UserType)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<ContactGroup>(e=>
            {
                e.HasMany(p => p.Contacts)
                .WithMany("ContactGroupId")
                .UsingEntity<Dictionary<string, object>>(
                    "ContactsRelations",
                    x => x.HasOne<Users>().WithMany().OnDelete(DeleteBehavior.Cascade),
                    x => x.HasOne<ContactGroup>().WithMany().OnDelete(DeleteBehavior.Cascade)
                    );
                //.OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PIR>(e=>
            {
                e.HasOne(p => p.Model)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);

                e.HasOne(p => p.Company)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PartStatus>(e =>
            {
                e.HasOne(p => p.Pir)
                .WithMany()
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(p => p.Responsible)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);
            });
        }

    }
}
