using E_commerceProductCatalogs.ClientApp.Extension;
namespace E_commerceProductCatalogs.ClientApp;

public abstract class Program
{
    public static void Main()
    {
        var builder = WebApplication.CreateBuilder();
        
        builder.AddCleanSerilog()
            .Services
            .AddPresentationServices(builder.Configuration);
            
            
        var app = builder.Build();

        app.ConfigureApplication();
        app.Run();
    }
}