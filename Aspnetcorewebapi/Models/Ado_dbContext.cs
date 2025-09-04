using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Aspnetcorewebapi.Models
{
    public partial class Ado_dbContext : DbContext
    {
        public Ado_dbContext()
        {
        }

        public Ado_dbContext(DbContextOptions<Ado_dbContext> options)
            : base(options)
        {
        }

        //public virtual DbSet<Branchmaster> Branchmasters { get; set; } = null!;
        public virtual DbSet<Branchmaster> Branchmasters { get; set; } = null!;
        public virtual DbSet<CategoryMaster> CategoryMasters { get; set; } = null!;
        public virtual DbSet<CodeMaster> CodeMasters { get; set; } = null!;
        public virtual DbSet<DailyTimecard> DailyTimecards { get; set; } = null!;
        public virtual DbSet<DealerMaster> DealerMasters { get; set; } = null!;
        public virtual DbSet<Distributor> Distributors { get; set; } = null!;
        public virtual DbSet<Employee> Employees { get; set; } = null!;
        public virtual DbSet<Expense> Expenses { get; set; } = null!;
        //public virtual DbSet<FinishMaster> FinishMasters { get; set; } = null!;
        public virtual DbSet<LoginViewModel> LoginViewModels { get; set; } = null!;
        public virtual DbSet<Master> Masters { get; set; } = null!;
        public virtual DbSet<MaterialMaster> MaterialMasters { get; set; } = null!;
        public virtual DbSet<MatrixMaster> MatrixMasters { get; set; } = null!;
        public virtual DbSet<MatrixUser> MatrixUsers { get; set; } = null!;
        public virtual DbSet<PartnerMaster> PartnerMasters { get; set; } = null!;
        public virtual DbSet<PointMaster> PointMasters { get; set; } = null!;
        public virtual DbSet<ProResMapping> ProResMappings { get; set; } = null!;
        public virtual DbSet<RegionMaster> RegionMasters { get; set; } = null!;
        public virtual DbSet<ResourceMaster> ResourceMasters { get; set; } = null!;
        public virtual DbSet<SchemeMaster> SchemeMasters { get; set; } = null!;
        public virtual DbSet<SubCategoryMaster> SubCategoryMasters { get; set; } = null!;
        public virtual DbSet<TPointMaster> TPointMasters { get; set; } = null!;
        public virtual DbSet<Table1> Table1s { get; set; } = null!;
        public virtual DbSet<Transaction> Transactions { get; set; } = null!;
        public virtual DbSet<Transaction1> Transactions1 { get; set; } = null!;
        public virtual DbSet<TransactionMaster> TransactionMasters { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<ZoneMaster> ZoneMasters { get; set; } = null!;
        public virtual DbSet<TParentChildMapping> TParentChildMappings { get; set; } = null!;
        public virtual DbSet<DistributorList> DistributorLists { get; set; } = null!;
        public virtual DbSet<TDmsSecSaleInvoice> TDmsSecSaleInvoices { get; set; } = null!;
        public virtual DbSet<TSalesSchemeWiseConsilidateDatum> TSalesSchemeWiseConsilidateData { get; set; } = null!;
        //public virtual DbSet<ApprovalMaster> ApprovalMasters { get; set; } = null!;
        public virtual DbSet<DealerList> DealerLists { get; set; } = null!;
        public virtual DbSet<ApprovalMaster> ApprovalMasters { get; set; } = null!;

        public virtual DbSet<DealerUpdateBranchDealerType> DealerUpdateBranchDealerTypes { get; set; } = null!;
        public virtual DbSet<DistributorExcel> DistributorExcels { get; set; } = null!;
        public virtual DbSet<SalesPayoutForApproval> SalesPayoutForApprovals { get; set; } = null!;
        public virtual DbSet<Groupedtable> Groupedtables { get; set; } = null!;
        public virtual DbSet<PayoutHeader> PayoutHeaders { get; set; } = null!;
        public virtual DbSet<PayoutItem> PayoutItems { get; set; } = null!;

        public virtual DbSet<Table2> Table2s { get; set; } = null!;
        public virtual DbSet<PayoutCnDatum> PayoutCnData { get; set; } = null!;

        public virtual DbSet<QuotationSheet> QuotationSheets { get; set; } = null!;
        //public DbSet<CategoryMapping> CategoryMappings { get; set; }
        //public virtual DbSet<DealerList> DealerLists { get; set; } = null!;
        public virtual DbSet<RequestedCn> RequestedCns { get; set; } = null!;
        public virtual DbSet<CnItemReport> CnItemReports { get; set; } = null!;
        public virtual DbSet<CnHeaderReport> CnHeaderReports { get; set; } = null!;
        public virtual DbSet<Otp> Otps { get; set; } = null!;
        public virtual DbSet<MassTransaction> MassTransactions { get; set; } = null!;
        public virtual DbSet<SchemeMass> SchemeMasses { get; set; } = null!;
        public virtual DbSet<Activitymaster> Activitymasters { get; set; } = null!;

        public virtual DbSet<CategoryMapping> CategoryMappings { get; set; } = null!;
        public virtual DbSet<Finishmaster> Finishmasters { get; set; } = null!;
        public virtual DbSet<TUserRoleMapping> TUserRoleMappings { get; set; } = null!;
        public virtual DbSet<TRole> TRoles { get; set; } = null!;

        public virtual DbSet<UserTokens> UserTokens { get; set; } = null!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
            }
        }
        // code by rohit

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branchmaster>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Branchmaster");

                entity.Property(e => e.BranchCode).HasMaxLength(4);

                entity.Property(e => e.BranchName).HasMaxLength(50);

                entity.Property(e => e.RegionCode).HasMaxLength(50);

                entity.Property(e => e.RegionName).HasMaxLength(50);
            });

            modelBuilder.Entity<SalesPayoutForApproval>(entity =>
            {
                entity.ToTable("t_SalesPayoutCalculation");
                entity.HasNoKey();
               
            });

            modelBuilder.Entity<CategoryMapping>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__category__CA1EE06C2739D988");

                entity.ToTable("categoryMapping");

                entity.Property(e => e.Sno).HasColumnName("SNO");

                entity.Property(e => e.Category).HasMaxLength(50);

                entity.Property(e => e.CategoryStatus).HasMaxLength(50);

                entity.Property(e => e.SubCategory).HasMaxLength(50);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Active).HasMaxLength(100);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.EmployeeType)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Employee_Type");

                entity.Property(e => e.Password).HasMaxLength(254);

                entity.Property(e => e.Role)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Username).HasMaxLength(50);
            });

            modelBuilder.Entity<DistributorExcel>(entity =>
            {
                entity.ToTable("Distributor_Lists");
                entity.HasNoKey();

                
            });

            modelBuilder.Entity<QuotationSheet>(entity =>
            {
                entity.ToTable("Quotation_Sheet");

                entity.Property(e => e.AmountAfterDiscount)
                    .HasMaxLength(50)
                    .HasColumnName("Amount_After_Discount");

                entity.Property(e => e.BaCode)
                    .HasMaxLength(50)
                    .HasColumnName("BA_Code");

                entity.Property(e => e.BaGstin)
                    .HasMaxLength(50)
                    .HasColumnName("BA_GSTIN");

                entity.Property(e => e.BaName)
                    .HasMaxLength(50)
                    .HasColumnName("BA_Name");

                entity.Property(e => e.BranchOfficeName)
                    .HasMaxLength(50)
                    .HasColumnName("Branch_Office_Name");

                entity.Property(e => e.BrandGroup)
                    .HasMaxLength(50)
                    .HasColumnName("Brand_Group");

                entity.Property(e => e.BrandMisGroup)
                    .HasMaxLength(50)
                    .HasColumnName("Brand_MIS_Group");

                entity.Property(e => e.BrandSubGroup)
                    .HasMaxLength(50)
                    .HasColumnName("Brand_Sub_Group");

                entity.Property(e => e.DistributorCodeSap).HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.DistributorGst)
                    .HasMaxLength(50)
                    .HasColumnName("Distributor_GST");

                entity.Property(e => e.DistributorName)
                    .HasMaxLength(50)
                    .HasColumnName("Distributor_Name");

                entity.Property(e => e.ItemCodeSap)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Code_SAP");

                entity.Property(e => e.ItemDescription)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Description");

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Group");

                entity.Property(e => e.Region).HasMaxLength(50);

                entity.Property(e => e.SaleQtyDiscounted).HasColumnName("Sale_Qty_Discounted");

                entity.Property(e => e.SecSaleInvId).HasColumnName("SecSaleInvID");

                entity.Property(e => e.VoucherDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Voucher_Date");

                entity.Property(e => e.VoucherNo)
                    .HasMaxLength(50)
                    .HasColumnName("Voucher_No");
            });

            modelBuilder.Entity<CategoryMaster>(entity =>
            {
                entity.ToTable("CategoryMaster");

                entity.Property(e => e.CategoryName).HasMaxLength(255);
            });

            modelBuilder.Entity<DealerUpdateBranchDealerType>(entity =>
            {
                //entity.ToTable("dealer_list");
                 
            });

            modelBuilder.Entity<CodeMaster>(entity =>
            {
                entity.HasKey(e => e.Code)
                    .HasName("PK__CodeMast__A25C5AA6D47EBD33");

                entity.ToTable("CodeMaster");

                entity.Property(e => e.Code)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Account)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Bank)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.BankId)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("Bank_id");

                entity.Property(e => e.Bshead1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BSHEAD1")
                    .IsFixedLength();

                entity.Property(e => e.Bshead2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BSHEAD2")
                    .IsFixedLength();

                entity.Property(e => e.Bshead3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BSHEAD3")
                    .IsFixedLength();

                entity.Property(e => e.Bshead4)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BSHEAD4")
                    .IsFixedLength();

                entity.Property(e => e.BudgetId)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("Budget_id")
                    .IsFixedLength();

                entity.Property(e => e.BusinessPartner).HasColumnName("Business_Partner");

                entity.Property(e => e.Category1)
                    .HasMaxLength(60)
                    .IsUnicode(false);

                entity.Property(e => e.City)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.ClientBy)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Client_By");

                entity.Property(e => e.ContactPerson)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("Contact_Person")
                    .IsFixedLength();

                entity.Property(e => e.Country)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Country_Code");

                entity.Property(e => e.Currency)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.CvSourcer).HasColumnName("CV_Sourcer");

                entity.Property(e => e.DefaultTdsPercent)
                    .HasColumnType("decimal(5, 2)")
                    .HasColumnName("Default_TDS_Percent");

                entity.Property(e => e.DocumentStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("Document_Status")
                    .IsFixedLength();

                entity.Property(e => e.Employee)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.EnteredBy).HasMaxLength(50);

                entity.Property(e => e.ErpCode)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("ERP_Code");

                entity.Property(e => e.Freelancer)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Head1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Head2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Head3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Head4)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Name)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.Opsid)
                    .HasMaxLength(20)
                    .HasColumnName("opsid");

                entity.Property(e => e.ParentAccount)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Parent_Account");

                entity.Property(e => e.PaymentTransaction)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("Payment_Transaction");

                entity.Property(e => e.PayrollId)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("Payroll_id");

                entity.Property(e => e.Plhead1)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PLHEAD1")
                    .IsFixedLength();

                entity.Property(e => e.Plhead2)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PLHEAD2")
                    .IsFixedLength();

                entity.Property(e => e.Plhead3)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PLHEAD3")
                    .IsFixedLength();

                entity.Property(e => e.Plhead4)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PLHEAD4")
                    .IsFixedLength();

                entity.Property(e => e.ProjectBy)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Project_By");

                entity.Property(e => e.RemitToAccountNumber)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Remit_to_account_number");

                entity.Property(e => e.RemitToIfscCode)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Remit_to_IFSC_code");

                entity.Property(e => e.RemitToName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Remit_to_name");

                entity.Property(e => e.Report)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("REPORT")
                    .IsFixedLength();

                entity.Property(e => e.ReportGroup)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("Report_Group");

                entity.Property(e => e.Resource)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.ResourceBy)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Resource_By");

                entity.Property(e => e.StplExecutiveExternal).HasColumnName("STPL_executive_external");

                entity.Property(e => e.StplExecutiveInternal).HasColumnName("STPL_executive_internal");

                entity.Property(e => e.TaxId)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Tax_id");

                entity.Property(e => e.Transaction)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.WbsCode)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("WBS_Code");
            });

            modelBuilder.Entity<DailyTimecard>(entity =>
            {
                entity.HasKey(e => e.Dtid)
                    .HasName("PK_DailyTimecard_DTid");

                entity.ToTable("DailyTimecard");

                entity.Property(e => e.Dtid).HasColumnName("DTid");

                entity.Property(e => e.BillableAmount).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Cost).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Date).HasColumnType("date");

                entity.Property(e => e.Hours).HasColumnType("decimal(2, 0)");

                entity.Property(e => e.ProjectCode)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DealerMaster>(entity =>
            {
                entity.ToTable("DealerMaster");

                entity.Property(e => e.DealerName).HasMaxLength(255);
            });

            modelBuilder.Entity<Distributor>(entity =>
            {
                entity.ToTable("Distributor");

                entity.Property(e => e.DistributorName).HasMaxLength(255);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");
            });

            modelBuilder.Entity<Expense>(entity =>
            {
                entity.Property(e => e.Approved).HasMaxLength(1);

                entity.Property(e => e.ApprovedBy)
                    .HasMaxLength(60)
                    .HasColumnName("Approved by");

                entity.Property(e => e.ApprovedDate)
                    .HasColumnType("date")
                    .HasColumnName("Approved date");

                entity.Property(e => e.ApprovedTime).HasColumnName("Approved time");

                entity.Property(e => e.AssetCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Asset_Code");

                entity.Property(e => e.Bank)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.BaseAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Billable).HasMaxLength(5);

                entity.Property(e => e.Billed).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CaYesNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CA_Yes_No");

                entity.Property(e => e.Client).HasMaxLength(10);

                entity.Property(e => e.ClientAddedOn).HasColumnType("date");

                entity.Property(e => e.DocumentDate).HasColumnType("date");

                entity.Property(e => e.EnteredBy)
                    .HasMaxLength(60)
                    .HasColumnName("Entered by");

                entity.Property(e => e.EnteredBy1)
                    .HasMaxLength(50)
                    .HasColumnName("EnteredBy");

                entity.Property(e => e.EnteredDate)
                    .HasColumnType("date")
                    .HasColumnName("Entered date");

                entity.Property(e => e.EnteredTime).HasColumnName("Entered time");

                entity.Property(e => e.Items).HasMaxLength(255);

                entity.Property(e => e.NonBillable).HasMaxLength(5);

                entity.Property(e => e.PaymentDone)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Payment Done");

                entity.Property(e => e.PaymentReceived)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Payment received");

                entity.Property(e => e.ProjectCode)
                    .HasMaxLength(10)
                    .HasColumnName("Project Code");

                entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Resource).HasMaxLength(40);

                entity.Property(e => e.ServRenderedDateFrom)
                    .HasColumnType("date")
                    .HasColumnName("Serv rendered Date from");

                entity.Property(e => e.ServRenderedDateTo)
                    .HasColumnType("date")
                    .HasColumnName("Serv rendered Date to");

                entity.Property(e => e.ServRenderedMonth)
                    .HasMaxLength(10)
                    .HasColumnName("Serv rendered month");

                entity.Property(e => e.ServRenderedYear)
                    .HasMaxLength(4)
                    .HasColumnName("Serv rendered Year");

                entity.Property(e => e.StplYesNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STPL_Yes_No");

                entity.Property(e => e.StringId)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasComputedColumnSql("('Tc'+CONVERT([varchar](10),[Id]))", true);

                entity.Property(e => e.TaxAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalBillableAmount)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Total billable Amount");

                entity.Property(e => e.TotalCost)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Total cost");

                entity.Property(e => e.TransactionCode)
                    .HasMaxLength(2)
                    .HasColumnName("Transaction code");

                entity.Property(e => e.Type).HasMaxLength(60);

                entity.Property(e => e.Vendor)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.WbsCode)
                    .HasMaxLength(2)
                    .HasColumnName("WBS Code");
            });

            //modelBuilder.Entity<FinishMaster>(entity =>
            //{
            //    entity.ToTable("FinishMaster");

            //    entity.Property(e => e.FinishName).HasMaxLength(255);
            //});

            modelBuilder.Entity<Master>(entity =>
            {
                entity.HasKey(e => e.SrNo);

                entity.ToTable("Master");

                entity.Property(e => e.SrNo)
                    .HasMaxLength(50)
                    .HasColumnName("Sr_No");

                entity.Property(e => e.DueDate)
                    .HasColumnType("date")
                    .HasColumnName("Due_Date");

                entity.Property(e => e.ExchangeRate)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("Exchange_Rate");

                entity.Property(e => e.ForeignAmount)
                    .HasColumnType("decimal(18, 3)")
                    .HasColumnName("Foreign_Amount");

                entity.Property(e => e.ForeignCurrency)
                    .HasMaxLength(50)
                    .HasColumnName("Foreign_Currency");

                entity.Property(e => e.InvoiceDate)
                    .HasColumnType("date")
                    .HasColumnName("Invoice_Date");

                entity.Property(e => e.InvoiceNo)
                    .HasMaxLength(50)
                    .HasColumnName("Invoice_No");

                entity.Property(e => e.Location).HasMaxLength(50);

                entity.Property(e => e.Payment).HasMaxLength(50);

                entity.Property(e => e.PoNo)
                    .HasMaxLength(50)
                    .HasColumnName("Po_No");

                entity.Property(e => e.Supplier).HasMaxLength(50);

                entity.Property(e => e.SupplierGroup)
                    .HasMaxLength(50)
                    .HasColumnName("Supplier_Group");
            });

            modelBuilder.Entity<MaterialMaster>(entity =>
            {
                entity.ToTable("MaterialMaster");

                entity.Property(e => e.MaterialName).HasMaxLength(255);
            });

            modelBuilder.Entity<MatrixMaster>(entity =>
            {
                entity.ToTable("MatrixMaster");

                entity.Property(e => e.Level10Approver).HasMaxLength(255);

                entity.Property(e => e.Level1Approver).HasMaxLength(255);

                entity.Property(e => e.Level2Approver).HasMaxLength(255);

                entity.Property(e => e.Level3Approver).HasMaxLength(255);

                entity.Property(e => e.Level4Approver).HasMaxLength(255);

                entity.Property(e => e.Level5Approver).HasMaxLength(255);

                entity.Property(e => e.Level6Approver).HasMaxLength(255);

                entity.Property(e => e.Level7Approver).HasMaxLength(255);

                entity.Property(e => e.Level8Approver).HasMaxLength(255);

                entity.Property(e => e.Level9Approver).HasMaxLength(255);

                entity.Property(e => e.MatrixId)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasComputedColumnSql("('ZM'+right('0000000000'+CONVERT([varchar](10),[Id]),(10)))", true);

                entity.Property(e => e.MatrixName)
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MatrixUser>(entity =>
            {
                entity.Property(e => e.EmailId).HasMaxLength(255);

                entity.Property(e => e.Name).HasMaxLength(255);

                entity.Property(e => e.PhoneNumber).HasMaxLength(15);

                entity.Property(e => e.UserId).HasMaxLength(255);
            });

            modelBuilder.Entity<PartnerMaster>(entity =>
            {
                entity.HasKey(e => e.Code)
                    .HasName("PK__Partner___A25C5AA65A6EA832");

                entity.ToTable("Partner_Master");

                entity.Property(e => e.Code)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ClientBy)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ClientType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PartnerName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Tds)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("TDS");
            });

            modelBuilder.Entity<PointMaster>(entity =>
            {
                entity.ToTable("PointMaster");

                entity.Property(e => e.Batype).HasColumnName("BAType");
            });

            modelBuilder.Entity<ProResMapping>(entity =>
            {
                entity.HasKey(e => new { e.ProjectCode, e.Resource });

                entity.ToTable("ProResMapping");

                entity.Property(e => e.ProjectCode)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Resource)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.CaYesNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CA_Yes_No");

                entity.Property(e => e.EnteredBy).HasMaxLength(50);

                entity.Property(e => e.PerDayBillableAmount).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.PerDayCost).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.ProjectName)
                    .HasMaxLength(40)
                    .IsUnicode(false);

                entity.Property(e => e.StplYesNo)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STPL_Yes_No");

                entity.Property(e => e.Vendor)
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<RegionMaster>(entity =>
            {
                entity.ToTable("RegionMaster");

                entity.Property(e => e.RegionName).HasMaxLength(100);
            });

            modelBuilder.Entity<ResourceMaster>(entity =>
            {
                entity.HasKey(e => e.ResourceTransferKey)
                    .HasName("PK_ResourceTransferKey");

                entity.ToTable("ResourceMaster");

                entity.Property(e => e.ResourceTransferKey)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Code)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceBy)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TransferVia)
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<SchemeMaster>(entity =>
            {
                entity.ToTable("SchemeMaster");

                entity.Property(e => e.AdhocStatus)
                    .HasMaxLength(50)
                    .HasColumnName("Adhoc_Status");

                entity.Property(e => e.ApprovalDate).HasColumnType("date");

                entity.Property(e => e.ApprovalStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ApproverId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("ApproverID");

                entity.Property(e => e.ApproverLevel)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Batype)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BAType");

                entity.Property(e => e.Branch)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.BranchNames).HasMaxLength(50);

                entity.Property(e => e.Category)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ChangedBy).HasMaxLength(255);

                entity.Property(e => e.ChangedOn).HasColumnType("datetime");

                entity.Property(e => e.ClosingDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Closing_Date");

                entity.Property(e => e.CreatedBy).HasMaxLength(255);

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.CustomerName).HasMaxLength(254);

                entity.Property(e => e.DealerType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                //entity.Property(e => e.Distributor).HasMaxLength(255);

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.Finish)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LastComparisonEndDate).HasColumnType("date");

                entity.Property(e => e.LastComparisonStartDate).HasColumnType("date");

                entity.Property(e => e.LockedOn).HasColumnType("datetime");

                entity.Property(e => e.MaterialCode)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MatrixId)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("MatrixID");

                entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Region)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RegionNames).HasMaxLength(254);

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Slab10GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab11GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab12GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab13GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab14GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab15GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab1GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab2GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab3GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab4GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab5GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab6GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab7GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab8GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.Slab9GrowthPercentage).HasDefaultValueSql("((0))");

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.Property(e => e.SubCategory)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(10)
                    .IsFixedLength();

                entity.Property(e => e.Unit).HasMaxLength(50);
            });

            modelBuilder.Entity<SubCategoryMaster>(entity =>
            {
                entity.ToTable("SubCategoryMaster");

                entity.Property(e => e.SubCategoryName).HasMaxLength(255);
            });

            modelBuilder.Entity<TPointMaster>(entity =>
            {
                entity.ToTable("t_PointMaster");

                entity.Property(e => e.BatypeId).HasColumnName("BATypeId");

                entity.Property(e => e.ChangedBy)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ChangedOn).HasColumnType("datetime");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.PointId)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasComputedColumnSql("('ZP'+right('0000000000'+CONVERT([varchar](10),[Id]),(10)))", true);

                entity.Property(e => e.Points).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Rejected)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RejectedBy)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.RejectedOn).HasColumnType("datetime");

                entity.Property(e => e.StartDate).HasColumnType("date");
            });

            modelBuilder.Entity<Table1>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Table_1");

                entity.Property(e => e.Id)
                    .HasMaxLength(10)
                    .IsFixedLength();
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Aid)
                    .HasName("PK__Transact__C6900628DB7D8FE2");

                entity.ToTable("Transaction");

                entity.Property(e => e.Aid).HasColumnName("AId");

                entity.Property(e => e.AmountInInr)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Amount_in_inr");

                entity.Property(e => e.AmountInOriginalCurrency)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Amount_in_Original_currency");

                entity.Property(e => e.OriginalCurrency)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Original_Currency");

                entity.Property(e => e.Transaction1).HasColumnName("Transaction");

                entity.Property(e => e.TransactionPartner).HasColumnName("Transaction_Partner");

                entity.Property(e => e.TransactionResource).HasColumnName("Transaction_Resource");
            });

            modelBuilder.Entity<Transaction1>(entity =>
            {
                entity.HasKey(e => e.SN)
                    .HasName("PK__Transact__AFF8B98350E67C44");

                entity.ToTable("Transactions");

                entity.HasIndex(e => e.TranId, "UQ__Transact__C255E5E58E2055DC")
                    .IsUnique();

                entity.Property(e => e.SN)
                    .ValueGeneratedNever()
                    .HasColumnName("S.N.");

                entity.Property(e => e.BalanceInr)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Balance (INR)");

                entity.Property(e => e.ChequeNoRefNo)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Cheque. No./Ref. No.");

                entity.Property(e => e.DepositAmtInr)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Deposit Amt (INR)");

                entity.Property(e => e.TranId).HasColumnName("Tran. Id");

                entity.Property(e => e.TransactionDate)
                    .HasColumnType("date")
                    .HasColumnName("Transaction Date");

                entity.Property(e => e.TransactionPostedDate)
                    .HasColumnType("date")
                    .HasColumnName("Transaction Posted Date");

                entity.Property(e => e.TransactionRemarks).HasColumnName("Transaction Remarks");

                entity.Property(e => e.ValueDate)
                    .HasColumnType("date")
                    .HasColumnName("Value Date");

                entity.Property(e => e.WithdrawalAmtInr)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("Withdrawal Amt (INR)");
            });

            modelBuilder.Entity<TransactionMaster>(entity =>
            {
                entity.HasKey(e => e.Code)
                    .HasName("PK__Transact__A25C5AA68F72B54B");

                entity.ToTable("Transaction_Master");

                entity.Property(e => e.Code)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.MandatoryField)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ReportGroup)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TransactionCode)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Transaction_Code");
            });

            modelBuilder.Entity<ZoneMaster>(entity =>
            {
                entity.ToTable("ZoneMaster");

                entity.Property(e => e.ZoneName).HasMaxLength(255);
            });

            modelBuilder.Entity<TParentChildMapping>(entity =>
            {
                 entity.HasKey(e => e.ParentChildId);
                //entity.HasNoKey();

                entity.ToTable("t_ParentChildMapping");

                entity.Property(e => e.GSTNo)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("GSTNo");

                entity.Property(e => e.DealerName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ParentChildId).ValueGeneratedOnAdd();

                entity.Property(e => e.ParentId)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Type).HasMaxLength(50);
            });

            modelBuilder.Entity<DistributorList>(entity =>
            {
                entity.HasKey(e => e.Customer);

                entity.ToTable("distributor_list");

                entity.Property(e => e.Customer).HasMaxLength(50);

                entity.Property(e => e.Name1).IsUnicode(false);
            });

            modelBuilder.Entity<TDmsSecSaleInvoice>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("t_dms_SecSaleInvoice");

                entity.HasIndex(e => e.SecSaleInvId, "ClusteredIndex-20241004-182249")
                    .IsClustered();

                entity.Property(e => e.AmountAfterDiscount).HasColumnName("Amount_After_Discount");

                entity.Property(e => e.AsmName)
                    .HasMaxLength(30)
                    .HasColumnName("ASM_Name");

                entity.Property(e => e.BaAddress)
                    .HasMaxLength(250)
                    .HasColumnName("BA_Address");

                entity.Property(e => e.BaCode)
                    .HasMaxLength(20)
                    .HasColumnName("BA_Code");

                entity.Property(e => e.BaGstin)
                    .HasMaxLength(20)
                    .HasColumnName("BA_GSTIN");

                entity.Property(e => e.BaName)
                    .HasMaxLength(100)
                    .HasColumnName("BA_Name");

                entity.Property(e => e.BaRegion)
                    .HasMaxLength(10)
                    .HasColumnName("BA_Region");

                entity.Property(e => e.BaTypeCatg)
                    .HasMaxLength(40)
                    .HasColumnName("BA_Type_Catg");

                entity.Property(e => e.BasicRate).HasColumnName("Basic_Rate");

                entity.Property(e => e.Bm)
                    .HasMaxLength(30)
                    .HasColumnName("BM");

                entity.Property(e => e.BranchCode)
                    .HasMaxLength(10)
                    .HasColumnName("Branch_Code");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(60)
                    .HasColumnName("Branch_Name");

                entity.Property(e => e.BranchOfficeName)
                    .HasMaxLength(24)
                    .HasColumnName("Branch_Office_Name");

                entity.Property(e => e.BrandGroup)
                    .HasMaxLength(20)
                    .HasColumnName("Brand_Group");

                entity.Property(e => e.BrandMisGroup)
                    .HasMaxLength(15)
                    .HasColumnName("Brand_MIS_Group");

                entity.Property(e => e.BrandSubGroup)
                    .HasMaxLength(20)
                    .HasColumnName("Brand_Sub_Group");

                entity.Property(e => e.BrdGrade)
                    .HasMaxLength(30)
                    .HasColumnName("Brd_Grade");

                entity.Property(e => e.Check).HasColumnName("check");

                entity.Property(e => e.Cluster).HasMaxLength(40);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Design).HasMaxLength(40);

                entity.Property(e => e.DesignationOfAsm)
                    .HasMaxLength(40)
                    .HasColumnName("Designation_Of_ASM");

                entity.Property(e => e.DesignationOfFrontliner)
                    .HasMaxLength(40)
                    .HasColumnName("Designation_Of_Frontliner");

                entity.Property(e => e.DiscountAmount).HasColumnName("Discount_Amount");

                entity.Property(e => e.DistributorCode)
                    .HasMaxLength(16)
                    .HasColumnName("Distributor_Code");

                entity.Property(e => e.DistributorCodeSap)
                    .HasMaxLength(20)
                    .HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.DistributorGst)
                    .HasMaxLength(20)
                    .HasColumnName("Distributor_GST");

                entity.Property(e => e.DistributorName)
                    .HasMaxLength(50)
                    .HasColumnName("Distributor_Name");

                entity.Property(e => e.EcodeAsm)
                    .HasMaxLength(20)
                    .HasColumnName("Ecode_ASM");

                entity.Property(e => e.EcodeBm)
                    .HasMaxLength(20)
                    .HasColumnName("Ecode_BM");

                entity.Property(e => e.EcodeRsm)
                    .HasMaxLength(20)
                    .HasColumnName("Ecode_RSM");

                entity.Property(e => e.Emission).HasMaxLength(30);

                entity.Property(e => e.Family).HasMaxLength(16);

                entity.Property(e => e.Finish).HasMaxLength(40);

                entity.Property(e => e.FireGradeType)
                    .HasMaxLength(30)
                    .HasColumnName("Fire_Grade_Type");

                entity.Property(e => e.FocQty).HasColumnName("FOC_Qty");

                entity.Property(e => e.Frontliner).HasMaxLength(30);

                entity.Property(e => e.FrontlinerCode)
                    .HasMaxLength(20)
                    .HasColumnName("Frontliner_Code");

                entity.Property(e => e.FscType)
                    .HasMaxLength(30)
                    .HasColumnName("Fsc_Type");

                entity.Property(e => e.GroupBaCode)
                    .HasMaxLength(20)
                    .HasColumnName("Group_BA_Code");

                entity.Property(e => e.GroupBaName)
                    .HasMaxLength(100)
                    .HasColumnName("Group_BA_Name");

                entity.Property(e => e.HqTown)
                    .HasMaxLength(30)
                    .HasColumnName("HQ_Town");

                entity.Property(e => e.IndexKey)
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.Property(e => e.InvoiceCreatedOn)
                    .HasMaxLength(20)
                    .HasColumnName("Invoice_Created_On");

                entity.Property(e => e.InvoiceModifiedOn)
                    .HasMaxLength(20)
                    .HasColumnName("Invoice_Modified_On");

                entity.Property(e => e.ItemCatg).HasMaxLength(20);

                entity.Property(e => e.ItemCode)
                    .HasMaxLength(40)
                    .HasColumnName("Item_Code");

                entity.Property(e => e.ItemCodeSap)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Code_SAP");

                entity.Property(e => e.ItemDescription)
                    .HasMaxLength(60)
                    .HasColumnName("Item_Description");

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(30)
                    .HasColumnName("Item_Group");

                entity.Property(e => e.ItemUnit)
                    .HasMaxLength(10)
                    .HasColumnName("Item_Unit");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.Month).HasMaxLength(3);

                entity.Property(e => e.PinCode)
                    .HasMaxLength(16)
                    .HasColumnName("Pin_Code");

                entity.Property(e => e.ProductDivision)
                    .HasMaxLength(20)
                    .HasColumnName("Product_Division");

                entity.Property(e => e.Region).HasMaxLength(16);

                entity.Property(e => e.Rsm)
                    .HasMaxLength(30)
                    .HasColumnName("RSM");

                entity.Property(e => e.SaleQty).HasColumnName("Sale_Qty");

                entity.Property(e => e.SaleType)
                    .HasMaxLength(20)
                    .HasColumnName("Sale_Type");

                entity.Property(e => e.SalesBaType)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("Sales_BA_Type");

                entity.Property(e => e.SecSaleInvId).HasColumnName("SecSaleInvID");

                entity.Property(e => e.Size).HasMaxLength(30);

                entity.Property(e => e.State).HasMaxLength(40);

                entity.Property(e => e.Thickness).HasMaxLength(15);

                entity.Property(e => e.Town).HasMaxLength(30);

                entity.Property(e => e.TownClassification)
                    .HasMaxLength(20)
                    .HasColumnName("Town_Classification");

                entity.Property(e => e.TransactionType)
                    .HasMaxLength(20)
                    .HasColumnName("Transaction_Type");

                entity.Property(e => e.VoucherDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Voucher_Date");

                entity.Property(e => e.VoucherNo)
                    .HasMaxLength(20)
                    .HasColumnName("Voucher_No");

                entity.Property(e => e.Year).HasMaxLength(4);
            });

            modelBuilder.Entity<TSalesSchemeWiseConsilidateDatum>(entity =>
            {
                entity.HasKey(e => e.SchConsilidateDataId)
                    .HasName("PK_t_SchemeConsilidateData");

                entity.ToTable("t_SalesSchemeWiseConsilidateData");

                entity.Property(e => e.AmountAfterDiscount)
                    .HasMaxLength(50)
                    .HasColumnName("Amount_After_Discount");

                entity.Property(e => e.ApprovalLevel)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.BranchCode).HasMaxLength(50);

                entity.Property(e => e.Category).HasMaxLength(50);

                entity.Property(e => e.Customer)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.DiscountAmount)
                    .HasMaxLength(50)
                    .HasColumnName("Discount_Amount");

                entity.Property(e => e.Finish).HasMaxLength(100);

                entity.Property(e => e.MaterialCode).HasMaxLength(100);

                entity.Property(e => e.NetAmount).HasMaxLength(50);

                entity.Property(e => e.NetQty).HasMaxLength(50);

                entity.Property(e => e.Point).HasMaxLength(50);

                entity.Property(e => e.Region).HasMaxLength(100);

                entity.Property(e => e.ReturnsQty)
                    .HasMaxLength(50)
                    .HasColumnName("Returns_QTY");

                entity.Property(e => e.SchConsilidateId)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.SchEndDate).HasMaxLength(50);

                entity.Property(e => e.SchStartDate).HasMaxLength(100);

                entity.Property(e => e.SchemeId).HasMaxLength(50);

                entity.Property(e => e.SchemeName).HasMaxLength(200);

                entity.Property(e => e.SubCategory).HasMaxLength(50);

                entity.Property(e => e.TotalReturnAmount).HasMaxLength(50);

                entity.Property(e => e.TotalSaleAmount).HasMaxLength(50);

                entity.Property(e => e.TotalSaleQty)
                    .HasMaxLength(50)
                    .HasColumnName("Total_Sale_Qty");

                entity.Property(e => e.Type).HasMaxLength(50);

                entity.Property(e => e.Unit).HasMaxLength(50);
            });
            modelBuilder.Entity<ApprovalMaster>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__Approval__CA1FE4640FA79064");

                entity.ToTable("ApprovalMaster");

                entity.Property(e => e.Changedby)
                    .HasMaxLength(255)
                    .HasColumnName("changedby");

                entity.Property(e => e.Changedon)
                    .HasColumnType("datetime")
                    .HasColumnName("changedon");

                entity.Property(e => e.Createdby)
                    .HasMaxLength(255)
                    .HasColumnName("createdby");

                entity.Property(e => e.Createdon)
                    .HasColumnType("datetime")
                    .HasColumnName("createdon");

                entity.Property(e => e.Type).IsUnicode(false);
            });
            modelBuilder.Entity<Table2>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Table2");

                entity.Property(e => e.BaGstin)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ba_gstin");

                entity.Property(e => e.Category)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.DealerBranch)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("Dealer_branch");

                entity.Property(e => e.DistributorCode)
                    .HasMaxLength(16)
                    .HasColumnName("Distributor_Code");

                entity.Property(e => e.DistributorCodeSap)
                    .HasMaxLength(20)
                    .HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.DistributorName)
                    .HasMaxLength(50)
                    .HasColumnName("Distributor_Name");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.ItemCodeSap)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Code_SAP");

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Item_group");

                entity.Property(e => e.PayoutAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payout_ab");

                entity.Property(e => e.PayoutSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payout_sb");

                entity.Property(e => e.PayoutamtAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamt_ab");

                entity.Property(e => e.PayoutamtSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamt_sb");

                entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PointsAllbranch)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("points_allbranch");

                entity.Property(e => e.PointsSamebranch)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("points_samebranch");

                entity.Property(e => e.QtnPoints)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("qtn_points");

                entity.Property(e => e.QtnQty)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("qtn_qty");

                entity.Property(e => e.SaleQty).HasColumnName("Sale_Qty");

                entity.Property(e => e.SalesBranch)
                    .HasMaxLength(10)
                    .HasColumnName("Sales_Branch");

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SecSaleInvId).HasColumnName("SecSaleInvID");

                entity.Property(e => e.SlabAb)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("slab_ab");

                entity.Property(e => e.SlabSb)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("slab_sb");

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.Property(e => e.TransactionType)
                    .HasMaxLength(20)
                    .HasColumnName("Transaction_Type");

                entity.Property(e => e.VoucherDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Voucher_Date");

                entity.Property(e => e.VoucherNo)
                    .HasMaxLength(20)
                    .HasColumnName("Voucher_No");
            });
            modelBuilder.Entity<Groupedtable>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("groupedtable");

                entity.Property(e => e.BaName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BA_Name");

                entity.Property(e => e.BaRegion)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BA_Region");

                entity.Property(e => e.BaType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BA_Type");

                entity.Property(e => e.BranchCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Branch_code");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.DealerType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Dealer_Type");

                entity.Property(e => e.NetAmount).HasColumnName("Net_amount");

                entity.Property(e => e.NetQty).HasColumnName("Net_qty");

                entity.Property(e => e.PayoutachievedAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutachieved_ab");

                entity.Property(e => e.PayoutachievedSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutachieved_sb");

                entity.Property(e => e.PayoutamountAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamount_ab");

                entity.Property(e => e.PayoutamountSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamount_sb");

                entity.Property(e => e.PointsAllbranch)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("points_allbranch");

                entity.Property(e => e.PointsSamebranch)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("points_samebranch");

                entity.Property(e => e.QtnPoints)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("qtn_points");

                entity.Property(e => e.QtnQty)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("qtn_qty");

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.SlabachievedAb)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("slabachieved_ab")
                    .IsFixedLength();

                entity.Property(e => e.SlabachievedSb)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("slabachieved_sb")
                    .IsFixedLength();
            });
            modelBuilder.Entity<PayoutHeader>(entity =>
            {
                entity.HasKey(e => e.Sno);

                entity.ToTable("payout_header");

                entity.Property(e => e.Sno).HasColumnName("sno");

                entity.Property(e => e.ApprovalStatus)
                    .IsUnicode(false)
                    .HasColumnName("Approval_Status");

                entity.Property(e => e.ApproverDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Approver_Date");

                entity.Property(e => e.ApproverId)
                    .IsUnicode(false)
                    .HasColumnName("Approver_ID");

                entity.Property(e => e.ApproverLevel)
                    .IsUnicode(false)
                    .HasColumnName("Approver_Level");

                entity.Property(e => e.BaName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("BA_Name");

                entity.Property(e => e.BaRegion)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BA_Region");

                entity.Property(e => e.BaType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("BA_Type");

                entity.Property(e => e.BranchCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Branch_code");

                entity.Property(e => e.Cnstatus)
                    .HasMaxLength(5)
                    .HasColumnName("cnstatus");

                entity.Property(e => e.Createdby)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("createdby");

                entity.Property(e => e.Createdon)
                    .HasColumnType("datetime")
                    .HasColumnName("createdon");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.DealerType)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("Dealer_Type");

                entity.Property(e => e.MatrixId)
                    .IsUnicode(false)
                    .HasColumnName("Matrix_Id");

                entity.Property(e => e.NetAmount).HasColumnName("Net_amount");

                entity.Property(e => e.NetQty).HasColumnName("Net_qty");

                entity.Property(e => e.PayoutType)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("payout_type");

                entity.Property(e => e.PayoutachievedAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutachieved_ab");

                entity.Property(e => e.PayoutachievedSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutachieved_sb");

                entity.Property(e => e.PayoutamountAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamount_ab");

                entity.Property(e => e.PayoutamountSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamount_sb");

                entity.Property(e => e.Payoutid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("payoutid");

                entity.Property(e => e.PointsAllbranch)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("points_allbranch");

                entity.Property(e => e.PointsSamebranch)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("points_samebranch");

                entity.Property(e => e.QtnPoints)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("qtn_points");

                entity.Property(e => e.QtnQty)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("qtn_qty");

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.SlabachievedAb)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("slabachieved_ab")
                    .IsFixedLength();

                entity.Property(e => e.SlabachievedSb)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("slabachieved_sb")
                    .IsFixedLength();
            });
            modelBuilder.Entity<PayoutItem>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__payout_i__DDDF6446896FF213");

                entity.ToTable("payout_item");

                entity.Property(e => e.Sno).HasColumnName("sno");

                entity.Property(e => e.BaGstin)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("ba_gstin");

                entity.Property(e => e.Category)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.DealerBranch)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("Dealer_branch");

                entity.Property(e => e.DistributorCode)
                    .HasMaxLength(16)
                    .HasColumnName("Distributor_Code");

                entity.Property(e => e.DistributorCodeSap)
                    .HasMaxLength(20)
                    .HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.DistributorName)
                    .HasMaxLength(50)
                    .HasColumnName("Distributor_Name");

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.ItemCodeSap)
                    .HasMaxLength(50)
                    .HasColumnName("Item_Code_SAP");

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Item_group");

                entity.Property(e => e.PayoutAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payout_ab");

                entity.Property(e => e.PayoutSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payout_sb");

                entity.Property(e => e.PayoutamtAb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamt_ab");

                entity.Property(e => e.PayoutamtSb)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamt_sb");

                entity.Property(e => e.Payoutid)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("payoutid");

                entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PointsAllbranch)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("points_allbranch");

                entity.Property(e => e.PointsSamebranch)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("points_samebranch");

                entity.Property(e => e.QtnPoints)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("qtn_points");

                entity.Property(e => e.QtnQty)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("qtn_qty");

                entity.Property(e => e.SaleQty).HasColumnName("Sale_Qty");

                entity.Property(e => e.SalesBranch)
                    .HasMaxLength(10)
                    .HasColumnName("Sales_Branch");

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.SecSaleInvId).HasColumnName("SecSaleInvID");

                entity.Property(e => e.SlabAb)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("slab_ab");

                entity.Property(e => e.SlabSb)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("slab_sb");

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.Property(e => e.TransactionType)
                    .HasMaxLength(20)
                    .HasColumnName("Transaction_Type");

                entity.Property(e => e.VoucherDate)
                    .HasColumnType("datetime")
                    .HasColumnName("Voucher_Date");

                entity.Property(e => e.VoucherNo)
                    .HasMaxLength(20)
                    .HasColumnName("Voucher_No");
            });
            modelBuilder.Entity<PayoutCnDatum>(entity =>
            {
                entity.HasKey(e => e.Sno);

                entity.ToTable("payout_cn_data");

                entity.Property(e => e.Sno).HasColumnName("sno");

                entity.Property(e => e.BaGstin)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("ba_gstin");

                entity.Property(e => e.ConditionAmount)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("Condition_Amount");

                entity.Property(e => e.Customer)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.DistChannel)
                    .HasMaxLength(100)
                    .HasColumnName("Dist_Channel");

                entity.Property(e => e.DistributorCodeSap)
                    .HasMaxLength(100)
                    .HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.Division).HasMaxLength(100);

                entity.Property(e => e.HeaderText)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Header_text");

                entity.Property(e => e.ItemCodeSap)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Item_Code_SAP");

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Item_group");

                entity.Property(e => e.LineItem).HasColumnName("Line_Item");

                entity.Property(e => e.PayoutType)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("payout_type");

                entity.Property(e => e.Payoutamt)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("payoutamt");

                entity.Property(e => e.Payoutid)
                    .HasMaxLength(100)
                    .HasColumnName("payoutid");

                entity.Property(e => e.Plant).HasMaxLength(100);

                entity.Property(e => e.SalesOrg)
                    .HasMaxLength(100)
                    .HasColumnName("Sales_Org");

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Schemeid)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TotalSaleQty)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("Total_Sale_Qty");
            });
            modelBuilder.Entity<RequestedCn>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__requeste__DDDF6446B30DEFEB");

                entity.ToTable("requested_cn");

                entity.Property(e => e.Sno).HasColumnName("sno");

                entity.Property(e => e.CnRequestId)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("cn_request_id");

                entity.Property(e => e.Createdby)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("createdby");

                entity.Property(e => e.Createdon)
                    .HasColumnType("datetime")
                    .HasColumnName("createdon");

                entity.Property(e => e.CreditMemo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Credit_Memo");

                entity.Property(e => e.DistributorCodeSap)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Distributor_Code_SAP");

                entity.Property(e => e.ErrorMessage)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Error_Message");

                entity.Property(e => e.ErrorType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Error_Type");

                entity.Property(e => e.HeaderText)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Header_text");

                entity.Property(e => e.Invoice)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Payoutid)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("payoutid");
            });
            modelBuilder.Entity<CnItemReport>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Cn_item_report");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(50)
                    .HasColumnName("Branch Name");

                entity.Property(e => e.CnAmount)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("CN Amount");

                entity.Property(e => e.CnCreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("CN Created by");

                entity.Property(e => e.CnCreatedOn)
                    .HasColumnType("datetime")
                    .HasColumnName("CN Created On");

                entity.Property(e => e.CnRequestId)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("CN request id");

                entity.Property(e => e.CreditMemo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Credit Memo");

                entity.Property(e => e.DealerCode)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("Dealer Code");

                entity.Property(e => e.DealerName).HasColumnName("Dealer Name");

                entity.Property(e => e.DistributorCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Distributor Code");

                entity.Property(e => e.DistributorName)
                    .IsUnicode(false)
                    .HasColumnName("Distributor Name");

                entity.Property(e => e.DistributorSalesOffice).HasColumnName("Distributor Sales office");

                entity.Property(e => e.ErrorMessage)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Error Message");

                entity.Property(e => e.ErrorType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Error_type");

                entity.Property(e => e.Invoice)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.ItemGroup)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Item_group");

                entity.Property(e => e.ItemNo).HasColumnName("Item no");

                entity.Property(e => e.MaterialCode)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("Material Code");

                entity.Property(e => e.PayoutCreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("Payout created by");

                entity.Property(e => e.PayoutCreatedOn)
                    .HasColumnType("datetime")
                    .HasColumnName("Payout created on");

                entity.Property(e => e.PayoutId)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("Payout id");

                entity.Property(e => e.Plant).HasMaxLength(100);

                entity.Property(e => e.Qty).HasColumnType("decimal(10, 2)");

                entity.Property(e => e.Region).HasMaxLength(50);

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Scheme id");

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Scheme Name");
            });
            modelBuilder.Entity<CnHeaderReport>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("Cn_header_report");

                entity.Property(e => e.BranchName)
                    .HasMaxLength(50)
                    .HasColumnName("Branch Name");

                entity.Property(e => e.CnAmount)
                    .HasColumnType("decimal(38, 2)")
                    .HasColumnName("CN Amount");

                entity.Property(e => e.CnCreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("CN Created by");

                entity.Property(e => e.CnCreatedOn)
                    .HasColumnType("datetime")
                    .HasColumnName("CN Created On");

                entity.Property(e => e.CnRequestId)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("CN request id");

                entity.Property(e => e.CreditMemo)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Credit Memo");

                entity.Property(e => e.DealerCode)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("Dealer Code");

                entity.Property(e => e.DealerName).HasColumnName("Dealer Name");

                entity.Property(e => e.DistributorCode)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Distributor Code");

                entity.Property(e => e.DistributorName)
                    .IsUnicode(false)
                    .HasColumnName("Distributor Name");

                entity.Property(e => e.DistributorSalesOffice).HasColumnName("Distributor Sales office");

                entity.Property(e => e.ErrorMessage)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Error Message");

                entity.Property(e => e.ErrorType)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("Error_type");

                entity.Property(e => e.Invoice)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.PayoutCreatedBy)
                    .HasMaxLength(50)
                    .HasColumnName("Payout created by");

                entity.Property(e => e.PayoutCreatedOn)
                    .HasColumnType("datetime")
                    .HasColumnName("Payout created on");

                entity.Property(e => e.PayoutId)
                    .HasMaxLength(254)
                    .IsUnicode(false)
                    .HasColumnName("Payout id");

                entity.Property(e => e.Region).HasMaxLength(50);

                entity.Property(e => e.SchemeId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Scheme id");

                entity.Property(e => e.SchemeName)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("Scheme Name");
            });
            modelBuilder.Entity<Otp>(entity =>
            {
                entity.ToTable("OTPs");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.Email)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Otp1)
                    .HasMaxLength(6)
                    .IsUnicode(false)
                    .HasColumnName("OTP");
            });
            modelBuilder.Entity<MassTransaction>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__YourTabl__DDDF6446F2DE5DD3");

                entity.Property(e => e.Sno).HasColumnName("sno");

                entity.Property(e => e.Activity).HasMaxLength(255);

                entity.Property(e => e.Createdby)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Createdon).HasColumnType("datetime");

                entity.Property(e => e.Gstin)
                    .HasMaxLength(255)
                    .HasColumnName("gstin");

                entity.Property(e => e.Id)
                    .HasMaxLength(255)
                    .HasColumnName("id");

                entity.Property(e => e.Indicator)
                    .HasMaxLength(50)
                    .HasColumnName("indicator");

                entity.Property(e => e.Requestid).HasMaxLength(254);

                entity.Property(e => e.Status1)
                    .HasMaxLength(255)
                    .HasColumnName("status1");

                entity.Property(e => e.Status2)
                    .HasMaxLength(255)
                    .HasColumnName("status2");

                entity.Property(e => e.Status3)
                    .HasMaxLength(50)
                    .HasColumnName("status3");
            });
            modelBuilder.Entity<DealerList>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__dealer_l__CA1EE04C327FC40D");

                entity.ToTable("dealer_list");

                entity.Property(e => e.Sno).HasColumnName("SNo");

                entity.Property(e => e.BaGstin).HasColumnName("BA_GSTIN");

                entity.Property(e => e.BaName).HasColumnName("BA_Name");

                entity.Property(e => e.BaRegion)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("BA_Region");

                entity.Property(e => e.BaType).HasColumnName("BA_Type");

                entity.Property(e => e.BranchCode).HasColumnName("Branch_Code");

                entity.Property(e => e.DealerType).HasColumnName("Dealer_Type");
            });
            modelBuilder.Entity<SchemeMass>(entity =>
            {
                entity.HasKey(e => e.Sno)
                    .HasName("PK__SchemeMa__CA1FE464DB6228BB");

                entity.ToTable("SchemeMass");

                entity.Property(e => e.ApprovalStatus).HasMaxLength(50);

                entity.Property(e => e.ApproverId).HasColumnName("ApproverID");

                entity.Property(e => e.Batype)
                    .HasMaxLength(50)
                    .HasColumnName("BAType");

                entity.Property(e => e.Branch).HasMaxLength(255);

                entity.Property(e => e.Category).HasMaxLength(255);

                entity.Property(e => e.CreatedBy).HasMaxLength(255);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Customer).HasMaxLength(255);

                entity.Property(e => e.DealerType).HasMaxLength(255);

                //entity.Property(e => e.Distributor)
                //    .HasMaxLength(255)
                //    .IsUnicode(false);

                entity.Property(e => e.EndDate).HasColumnType("date");

                entity.Property(e => e.Finish).HasMaxLength(255);

                entity.Property(e => e.Indicator).HasMaxLength(50);

                entity.Property(e => e.LastComparisonEndDate).HasColumnType("date");

                entity.Property(e => e.LastComparisonStartDate).HasColumnType("date");

                entity.Property(e => e.LockedOn).HasColumnType("datetime");

                entity.Property(e => e.MaterialCode).HasMaxLength(255);

                entity.Property(e => e.Point).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Region).HasMaxLength(255);

                entity.Property(e => e.RequestedId)
                    .HasMaxLength(255)
                    .HasColumnName("RequestedID");

                entity.Property(e => e.SchemeName).HasMaxLength(255);

                entity.Property(e => e.Slab10GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab10Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab10Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab11GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab11Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab11Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab12GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab12Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab12Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab13GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab13Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab13Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab14GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab14Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab14Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab15GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab15Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab15Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab1GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab1Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab1Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab2GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab2Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab2Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab3GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab3Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab3Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab4GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab4Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab4Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab5GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab5Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab5Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab6GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab6Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab6Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab7GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab7Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab7Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab8GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab8Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab8Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab9GrowthPercentage).HasColumnType("decimal(5, 2)");

                entity.Property(e => e.Slab9Value1).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Slab9Value2).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.StartDate).HasColumnType("date");

                entity.Property(e => e.Status1)
                    .HasMaxLength(300)
                    .HasColumnName("status1");

                entity.Property(e => e.Status2).HasMaxLength(200);

                entity.Property(e => e.Status3).HasMaxLength(200);

                entity.Property(e => e.Status4)
                    .HasMaxLength(1)
                    .HasColumnName("status4");

                entity.Property(e => e.SubCategory).HasMaxLength(255);

                entity.Property(e => e.Type).HasMaxLength(255);

                entity.Property(e => e.Unit).HasMaxLength(50);

                entity.Property(e => e.UploadedOn).HasColumnType("datetime");

                entity.Property(e => e.Uploadedby).HasMaxLength(50);
            });
            modelBuilder.Entity<Activitymaster>(entity =>
            {
                entity.HasKey(e => e.Activityid);

                entity.ToTable("Activitymaster");

                entity.Property(e => e.Activityid)
                    .HasMaxLength(2)
                    .HasColumnName("activityid")
                    .IsFixedLength();

                entity.Property(e => e.Activitydescription)
                    .HasMaxLength(25)
                    .HasColumnName("activitydescription")
                    .IsFixedLength();
            });
            modelBuilder.Entity<Finishmaster>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Finishmaster");

                entity.Property(e => e.ArchivalDatetime).HasColumnType("datetime");

                entity.Property(e => e.Category).HasMaxLength(255);

                entity.Property(e => e.CreatedBy).HasMaxLength(255);

                entity.Property(e => e.CreatedOn).HasColumnType("datetime");

                entity.Property(e => e.Finish).HasMaxLength(255);

                entity.Property(e => e.Finishdesc).HasMaxLength(255);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.Subcategory).HasMaxLength(255);

                entity.Property(e => e.UpdatedBy).HasMaxLength(255);

                entity.Property(e => e.UpdatedOn).HasColumnType("datetime");
            });
            modelBuilder.Entity<TUserRoleMapping>(entity =>
            {
                entity.HasKey(e => e.UserRoleId)
                    .HasName("PK__t_UserRo__3D978A35821A0867");

                entity.ToTable("t_UserRoleMapping");
            });
            modelBuilder.Entity<TRole>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("t_Role");

                entity.Property(e => e.Role).HasMaxLength(50);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
