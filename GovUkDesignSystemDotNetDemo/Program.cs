using GovUkDesignSystemDotNet;

namespace GovUkDesignSystemDotNetDemo;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(options =>
        {
            options.ModelMetadataDetailsProviders.Add(new GovUkDataBindingErrorTextProvider());
        });

        var app = builder.Build();

        app.UseStaticFiles();

        app.UseRouting();

        app.MapControllers();

        app.Run();
    }
}
