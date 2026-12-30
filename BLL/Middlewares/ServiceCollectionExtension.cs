using BLL.Services;
using CORE.Abstracts.IServices;
using CORE.Utils;
using DAL.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BLL.Middlewares
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BookstoreContext>(options => options.UseSqlite(configuration.GetConnectionString("bookstore")));
            services.AddScoped<IUnitOfWork, UnitOfWork<BookstoreContext>>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IPublisherService, PublisherService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}