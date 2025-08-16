using E_commerceProductCatalogs.Application.Features.Categories.Commands;
using E_commerceProductCatalogs.Application.Features.Categories.Queries;
using E_commerceProductCatalogs.Domain.IRepository;
using E_commerceProductCatalogs.Infrastructure.Data;
using E_commerceProductCatalogs.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace E_commerceProductCatalogs.ClientApp.Extension;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var env = serviceProvider.GetRequiredService<IHostEnvironment>();
            var config = serviceProvider.GetRequiredService<IConfiguration>();
                
            Console.WriteLine($"Environment in AddPresentationService: {env.EnvironmentName}");
                
            if (env.IsEnvironment("Testing"))
            {
                Console.WriteLine("Using InMemoryDatabase for Testing");
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            }
            else
            {
                Console.WriteLine("Using SQL Server for Production");
                options.UseSqlServer(configuration.GetConnectionString("EcommerceDb"));
            }
        });
        
        // Add services to the container.
        services.AddControllersWithViews();
        
        //Dependency Injection 
        DependencyInjection(services, configuration);
        
        services.AddMediatR(x =>
        {
            
            #region Category Commands
            x.RegisterServicesFromAssembly(typeof(CreateCategoryCommand).Assembly);
            x.RegisterServicesFromAssembly(typeof(GetAllCategoriesQuery).Assembly);
            x.RegisterServicesFromAssembly(typeof(UpdateCategoryCommand).Assembly);
            x.RegisterServicesFromAssembly(typeof(DeleteCategoryCommand).Assembly);
            /*x.RegisterServicesFromAssembly(typeof(GetByIdCategoriesQuery).Assembly);*/
            #endregion
            
                
        });
        
        return services;
    }
    private static void DependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        // CQRS Services (keep only what you actually use)
        /*services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"))
            .AddSingleton(sp => sp.GetRequiredService<IOptions<JwtSettings>>().Value);
        services.AddScoped<IAuthService, IdentityService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUserService, UserService>();*/
            
        /*services.AddScoped<IGetDomainIdCategoryRepository, GetDomainIdCategoryRepository>();
        services.AddScoped<IGetDomainTaskRepository,GetDomainIdTaskRepository>();*/
            
        /*services.AddScoped<ITaskRepository, TaskRepository>();*/
        services.AddScoped<ICategoryRepository, CategoryRepository>();
    }
}
public static class SerilogExtensions
{
    public static WebApplicationBuilder AddCleanSerilog(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
            
        builder.Host.UseSerilog((context, services,loggerConfiguration) =>
        {
            loggerConfiguration.ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services);
        });
    
        return builder;
    }
}