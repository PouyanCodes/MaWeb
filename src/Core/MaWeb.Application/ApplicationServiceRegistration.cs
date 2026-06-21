
using MediatR;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace MaWeb.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection ConfigureApplicationServices(this IServiceCollection services)
        {
            #region Add services

            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(Assembly.GetExecutingAssembly());

            #endregion

            return services;
        }
    }
}
