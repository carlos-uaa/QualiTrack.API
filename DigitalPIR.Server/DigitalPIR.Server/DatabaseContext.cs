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
            //if(Database.IsRelational())
                this.Database.SetCommandTimeout(Int32.MaxValue);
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
        public DbSet<AlertTimeLimit> AlertTimeLimits { get; set; }
        public DbSet<UsersNotFound> UsersNotFound { get; set; }
        public DbSet<OutsideContacts> OutsideContacts { get; set; }
        public DbSet<SortReport> SortReports { get; set; }
        public DbSet<ReportEntry> ReportEntries { get; set; }
        public DbSet<Groups> Groups { get; set; }
        public DbSet<LocalizationInformation> LocalizationInformation { get; set; }
        public DbSet<ColateralDamage> ColateralDamages { get; set; }
        public DbSet<RevisionDates> RevisionDates { get; set; }
        public DbSet<RelationUsersUsersType> RelationUsersUsersTypes { get; set; }
        public DbSet<SupplierUserInfo> SupplierUserInfo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<PIR_EditionHistory>().HasNoKey();

            /* Modifying Entities Cascade Action So that if one is deleted it does not affect 
             * The rest of the data unless it's wanted as a feature
             */
            //tabla de relaciones n a n usuarios tipo de usuarios
            modelBuilder.Entity<RelationUsersUsersType>(e =>
            {              
                e.HasOne(p => p.User).WithMany(u=>u.AlternativeUsersTypes).HasForeignKey(p => p.UserID).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(p => p.UserType).WithMany(ut => ut.AlternativeUsersTypes).HasForeignKey(p => p.UserTypeID).OnDelete(DeleteBehavior.Cascade);
            });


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

                    //se agrega la relacion de 1 a n usuarios a partes
                    e.HasOne(p=>p.SupplierStaff).WithMany(u=>u.UsersParts).HasForeignKey(p => p.SupplierStaffID).OnDelete(DeleteBehavior.SetNull);
                }
            );

            modelBuilder.Entity<CompanyDataFlags>(
                e => {
                    e.HasOne(p => p.DocumentationAlert).WithMany()
                    .HasForeignKey(p => p.AlertID)
                    .OnDelete(DeleteBehavior.SetNull);
                }
            );

            modelBuilder.Entity<Users>(e =>
            {
                e.HasOne(p => p.UserType)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<ContactGroup>(e =>
            {
                e.HasMany(p => p.Contacts)
                .WithMany("ContactGroupId")
                .UsingEntity<Dictionary<string, object>>(
                    "ContactsRelations",
                    x => x.HasOne<Users>().WithMany().OnDelete(DeleteBehavior.Cascade),
                    x => x.HasOne<ContactGroup>().WithMany().OnDelete(DeleteBehavior.Cascade)
                    );
                //.OnDelete(DeleteBehavior.SetNull);
                e.HasMany(p => p.OutsideContacts)
                .WithMany("ContactGroupId")
                .UsingEntity<Dictionary<string, object>>(
                    "OutsideContactsRelations",
                    x => x.HasOne<OutsideContacts>().WithMany().OnDelete(DeleteBehavior.Cascade),
                    x => x.HasOne<ContactGroup>().WithMany().OnDelete(DeleteBehavior.Cascade)
                    );
            });

            modelBuilder.Entity<NGTicket>(e =>
            {
                e.HasMany(p => p.To).WithMany("TicketID")
                .UsingEntity<Dictionary<string, object>>(
                    "TicketDestinatary",
                    x => x.HasOne<Users>().WithMany().OnDelete(DeleteBehavior.Cascade),
                    x => x.HasOne<NGTicket>().WithMany().OnDelete(DeleteBehavior.Cascade)
                    );
            });

            modelBuilder.Entity<PIR>(e =>
            {
                e.HasOne(p => p.Model)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);
                 
                e.HasOne(p => p.Company)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.CompanyStaff).WithMany().HasForeignKey("CompanyStaffUserID");
                e.HasOne(p => p.SupplierStaff).WithMany().HasForeignKey("SupplierStaffUserID");
                e.HasOne(p => p.Staff).WithMany().HasForeignKey("StaffUserID");
                e.HasOne(p => p.MadeBy).WithMany().HasForeignKey("MadeByUserID");

                e.HasOne(p => p.Ticket).WithOne(t=>t.PIR).HasForeignKey<NGTicket>(c=>c.PIRID).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
               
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

            modelBuilder.Entity<SortReport>(e =>
            {
                e.HasOne(p => p.Group)
                .WithMany()
                .OnDelete(DeleteBehavior.SetNull);
            });


            modelBuilder.Entity<Supplier>(e =>
            {
                e.HasMany(p => p.AdditionalWPsToBeNotified)
                 .WithMany()
                 .UsingEntity(j => j.ToTable("Supplier_AdditionalWPs"));
            });

            //Admin UserType

            //modelBuilder.Entity<Permits>().HasData(
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 1
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 2
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 3
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 4
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 5
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 6
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 7
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 8
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 9
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 10
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 11
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 12
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 13
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 14
            //    },
            //    new Permits
            //    {
            //        View = true,
            //        Create = true,
            //        Update = true,
            //        Deactivate = true,
            //        Delete = true,
            //        PermitID = 15
            //    }
            //);

            //modelBuilder.Entity<UserType>().HasData(
            //new
            //{
            //    UserTypeID = 1,
            //    Description = "Admin",
            //    WhenCanPirsBeSeen = 0,
            //    Position = 0,
            //    RelationID = null,
            //    IsActive = true,

            //    PirPermitsPermitID = 1,

            //    PirExtras = new PirExtraPermits
            //    {
            //        CanSendToStaff = true,
            //        CanAnalyzeStaff = true,
            //        CanUpdateTally = true,
            //        CanAnalyzeSupplier = true,
            //        CanUploadPartDocumentation = true,
            //        CanMarkAsSendParts = true,
            //        CanMarkAsPirComplete = true,
            //        CanMarkAsEscalation = true,
            //        CanAnalyze8DFiles = true
            //    },

            //    PartStatusExtras = new PartStatusExtraPermits
            //    {
            //        CanMarkAsPartsMovedToReciving = true,
            //        CanMarkAsPartsPacked = true,
            //        CanUploadFiles = true
            //    },

            //    NgTicketsExtras = new NgTicketsExtraPermits
            //    {
            //        CanAnalyzeNgTickets = true,
            //        CanMarkAsPartsMovedToWarehouse = true
            //    }
            //});

            //AlerTimeLimits

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit{
            //    AlertTimeID = 1,
            //    Concept = "PIR Creation/Correction",
            //    OnTime = 12,
            //    Overdue = 12,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 2,
            //    Concept = "PIR Review",
            //    OnTime = 24,
            //    Overdue = 48,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 3,
            //    Concept = "Local Supplier PIR Response",
            //    OnTime = 24,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 4,
            //    Concept = "Overseas Supplier PIR Response",
            //    OnTime = 24,
            //    Overdue = 48,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 5,
            //    Concept = "PIR 1st Reminder Response",
            //    OnTime = 24,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 6,
            //    Concept = "PIR 2nd Reminder Response",
            //    OnTime = 24,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 7,
            //    Concept = "PS Documentation",
            //    OnTime = 24,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 8,
            //    Concept = "CDCP Documentation",
            //    OnTime = 24,
            //    Overdue = 48,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 9,
            //    Concept = "Pick up part from PQA quarantine area",
            //    OnTime = 24,
            //    Overdue = 48,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 10,
            //    Concept = "Prepare Parts For Shipping",
            //    OnTime = 12,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 11,
            //    Concept = "Prepare Shipping Documentation",
            //    OnTime = 12,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 12,
            //    Concept = "Schedule Transport",
            //    OnTime = 12,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 13,
            //    Concept = "PIR Aceptance of rejection from supplier",
            //    OnTime = 12,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 14,
            //    Concept = "PIR Dispute",
            //    OnTime = 168,
            //    Overdue = 168,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 15,
            //    Concept = "8D Complete",
            //    OnTime = 960,
            //    Overdue = 960,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 16,
            //    Concept = "Return By Truck",
            //    OnTime = 168,
            //    Overdue = 168,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 17,
            //    Concept = "Pick Up By Supplier",
            //    OnTime = 144,
            //    Overdue = 144,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 18,
            //    Concept = "Return By Shipping Account",
            //    OnTime = 240,
            //    Overdue = 240,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 19,
            //    Concept = "Return By Container",
            //    OnTime = 1440,
            //    Overdue = 1440,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 20,
            //    Concept = "Scrap At COMPAS",
            //    OnTime = 144,
            //    Overdue = 144,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 21,
            //    Concept = "Return By Dollies",
            //    OnTime = 168,
            //    Overdue = 168,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 22,
            //    Concept = "By Airfreight",
            //    OnTime = 504,
            //    Overdue = 504,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 23,
            //    Concept = "PIR Acceptance",
            //    OnTime = 960,
            //    Overdue = 960,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 24,
            //    Concept = "Documentation Review",
            //    OnTime = 24,
            //    Overdue = 24,
            //    IsActive = true
            //});

            //modelBuilder.Entity<AlertTimeLimit>().HasData(
            //new AlertTimeLimit
            //{
            //    AlertTimeID = 25,
            //    Concept = "Close PIR",
            //    OnTime = 120,
            //    Overdue = 120,
            //    IsActive = true
            //});s
        }

    }
}
