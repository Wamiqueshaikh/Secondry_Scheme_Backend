using Microsoft.EntityFrameworkCore;
namespace Aspnetcorewebapi.Models
{
    public class DealerDbContext : DbContext
    {
        public DealerDbContext(DbContextOptions<DealerDbContext> options) : base(options)
        {
        }

        public DbSet<Dealer> Dealers { get; set; }

        public DbSet<SchemeMaster> SchemeMasters { get; set; }
        //public DbSet<SalesPayoutCalculation> SalesPayoutCalculations { get; set; }
        //public DbSet<CreatedCN> CreatedCNs { get; set; }
        //public DbSet<RequestedCN> RequestedCNs { get; set; }
        public DbSet<ParentChilds> ParentChilds { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dealer>().ToTable("dealer_list"); // Map to the actual table name
            modelBuilder.Entity<Dealer>().HasKey(d => d.BA_GSTIN); // Assuming BA_GSTIN is the primary key

            modelBuilder.Entity<ParentChilds>().ToTable("t_ParentChildMapping"); // Map to the actual table name
            modelBuilder.Entity<ParentChilds>().HasKey(d => d.ParentId);

            modelBuilder.Entity<SchemeMaster>()
            .ToTable("SchemeMaster", schema: "dbo", t => t.IsTemporal(false)) // Non-temporal table in EF Core 7+
            .HasKey(sm => sm.SchemeId);

            // Map SalesPayoutCalculation to the correct table
            //modelBuilder.Entity<SalesPayoutCalculation>()
            //    .ToTable("t_SalesPayoutCalculation", schema: "dbo")
            //    .HasKey(spc => spc.SchemeId);

            // Map CreatedCN to the correct table
            // modelBuilder.Entity<CreatedCN>()
            //    .ToTable("t_CreatedCN", schema: "dbo")
            //    .HasKey(cn => cn.CreatedCNId);

            //  Map RequestedCN to the correct table
            //  modelBuilder.Entity<RequestedCN>()
            //    .ToTable("t_RequestedCN", schema: "dbo")
            //    .HasKey(rcn => new { rcn.Customer, rcn.SchemeId });

        }


    }
}
