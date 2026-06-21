
using Microsoft.EntityFrameworkCore;
using MaWeb.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using MaWeb.Persistence.Repositories.Blog;
using MaWeb.Persistence.Repositories.Shop;
using MaWeb.Application.Contracts.Identity;
using MaWeb.Persistence.Repositories.Identity;
using MaWeb.Persistence.Repositories.Grouping;
using MaWeb.Application.Contracts.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MaWeb.Application.Contracts.Persistence.Blog;
using MaWeb.Application.Contracts.Persistence.Shop;
using MaWeb.Application.Contracts.Persistence.Grouping;

namespace MaWeb.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection ConfigurePersistenceServices(this IServiceCollection services,
             IConfiguration configuration)
        {
            #region Add DB context

            services.AddDbContext<DataBaseContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DbConnectionString"));
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            #endregion

            #region Add services

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IContentRepository<>), typeof(ContentRepository<>));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IArticleRepository, ArticleRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();

            #endregion

            return services;
        }
    }
}
