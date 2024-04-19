using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using CodersBuilder.EM.Students;
using Volo.Abp.EntityFrameworkCore.Modeling;
using CodersBuilder.EM.Groups;
using CodersBuilder.EM.Classes;
using System.Reflection.Emit;

namespace CodersBuilder.EM.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class EMDbContext :
    AbpDbContext<EMDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }

    // Student Management
    public DbSet<Student> Students { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Class> Classes { get; set; }

    //No need this because, all action is performed by classEntity
    public DbSet<ClassGroup> ClassGroups { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public EMDbContext(DbContextOptions<EMDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(EMConsts.DbTablePrefix + "YourEntities", EMConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        builder.Entity<Student>(s =>
        {
            s.ToTable(EMConsts.DbTablePrefix + "Students",
                EMConsts.DbSchema);
            s.ConfigureByConvention(); //auto configure for the base class props (allways use it for all entities)
            s.Property(x => x.Name).IsRequired().HasMaxLength(StudentConsts.MaxNameLength);
            s.Property(x => x.RollNumber).IsRequired();
            s.Property(x => x.ContactNumber).HasMaxLength(StudentConsts.MaxContactNumberLength).IsRequired(false);
            s.Property(x => x.Address).HasMaxLength(StudentConsts.MaxAddressLength).IsRequired(false); 
            s.Property(x => x.Email).HasMaxLength(StudentConsts.MaxEmailLength).IsRequired(false);
            s.Property(x => x.Gender).IsRequired();
            s.Property(x => x.EnrollmentDate).IsRequired().IsRequired(false);
        });

        //Group
        builder.Entity<Group>(g =>
        {
            g.ToTable(EMConsts.DbTablePrefix + "Groups",
                EMConsts.DbSchema);

            g.ConfigureByConvention();

            // Define unique index for the Name property
            g.HasIndex(x => x.Name).IsUnique();
            g.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(GroupConsts.MaxNameLength);
        });

        //Class
        builder.Entity<Class>(c =>
        {
            c.ToTable(EMConsts.DbTablePrefix + "Classes",
                EMConsts.DbSchema);

            c.ConfigureByConvention();

            // Define unique index for the Name property
            c.HasIndex(x => x.Name).IsUnique();
            c.Property(x => x.Name).IsRequired().HasMaxLength(ClassConsts.MaxNameLength);

            //many-to-many relationship with Category table => BookCategories
            c.HasMany(x => x.Groups).WithOne().HasForeignKey(x => x.ClassId).IsRequired();
        });

        //define composite key
        builder.Entity<ClassGroup>(cg =>
        {
            cg.ToTable(EMConsts.DbTablePrefix + "ClassGroups",
                EMConsts.DbSchema);

            cg.ConfigureByConvention();

            //define composite key
            cg.HasKey(x => new { x.ClassId, x.GroupId });

            //many-to-many configuration
            cg.HasOne<Class>().WithMany(x => x.Groups).HasForeignKey(x => x.ClassId).IsRequired();
            cg.HasOne<Group>().WithMany().HasForeignKey(x => x.GroupId).IsRequired();

            cg.HasIndex(x => new { x.ClassId, x.GroupId });
        });
    }
}
