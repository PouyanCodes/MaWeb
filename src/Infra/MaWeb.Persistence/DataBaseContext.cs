
using MaWeb.Domain.Entities.Blog;
using MaWeb.Domain.Entities.Shop;
using MaWeb.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using MaWeb.Domain.Entities.Grouping;
using MaWeb.Domain.Entities.Identity;

namespace MaWeb.Persistence
{
    public class DataBaseContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataBaseContext).Assembly);

            // Filter deleted items

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(r => !r.IsDeleted);
            modelBuilder.Entity<Permission>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Category>().HasQueryFilter(c => !c.IsDeleted);
            modelBuilder.Entity<Article>().HasQueryFilter(a => !a.IsDeleted);
            modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);
            modelBuilder.Entity<Order>().HasQueryFilter(o => !o.IsDeleted);
            modelBuilder.Entity<OrderDetail>().HasQueryFilter(o => !o.IsDeleted);

            base.OnModelCreating(modelBuilder);
        }

        #region Tables

        // Identity
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }


        // Blog
        public DbSet<Article> Articles { get; set; }
        public DbSet<ArticleCategory> ArticleCategories { get; set; }


        // Shop
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }


        // Grouping
        public DbSet<Category> Categories { get; set; }



        #endregion

        #region Constructor

        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options)
        {

        }

        #endregion

        #region Change tracking

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            #region Base entity

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreateDate = DateTime.UtcNow;

                if (entry.State == EntityState.Modified)
                {
                    entry.Property(e => e.CreateDate).IsModified = false;
                    entry.Entity.UpdateDate = DateTime.UtcNow;
                }
            }

            #endregion

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        #endregion

    }
}
