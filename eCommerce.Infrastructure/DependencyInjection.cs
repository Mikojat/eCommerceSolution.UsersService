using eCommerce.Core.Mappers;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace eCommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfratructure(this IServiceCollection service)
        {
           
            service.AddTransient<IUserRepositoty, UserRepository>();

            service.AddTransient<DapperDbContext>();
            return service;
        }
    }
}