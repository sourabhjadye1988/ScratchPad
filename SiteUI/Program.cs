using SiteUI.Components;
using Utility;
using Models;
using SiteUI.Shared;

namespace SiteUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            EnvironmentType environment = builder.Environment.EnvironmentName switch
            {
                "Development" => EnvironmentType.Development,
                "Testing" => EnvironmentType.Testing,
                "Staging" => EnvironmentType.Staging,
                "Production" => EnvironmentType.Production,
                _ => EnvironmentType.Development // Default to Development if not recognized
            };
            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            // Register application services
            builder.Services.AddScoped(sp=> new HttpClient
            {
                BaseAddress = new Uri("https://localhost:5148")
            });
            builder.Services.AddHttpClient<IPartyService, PartyService>(client => {
                client.BaseAddress = new Uri("https://localhost:5148");
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error", createScopeForErrors: true);
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
// var builder = WebApplication.CreateBuilder(args);

// // Add services to the container.
// builder.Services.AddRazorComponents()
//     .AddInteractiveServerComponents();

// var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Error", createScopeForErrors: true);
//     // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//     app.UseHsts();
// }

// app.UseHttpsRedirection();

// app.UseStaticFiles();
// app.UseAntiforgery();

// app.MapRazorComponents<App>()
//     .AddInteractiveServerRenderMode();

// app.Run();
