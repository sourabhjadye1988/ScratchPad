


using Models;
using Utility;
namespace SiteApi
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
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            // Register the DataProcessor service
            string[] projectsToInject = builder.Configuration.GetSection("Projects").Get<string[]>();
            builder.Services.RegisterServices(environment,projectsToInject);
            builder.Services.AddControllers();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            var summaries = new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };
            // Generic method to map GET endpoints
            void MapGenericGet<T>(WebApplication app, string route, Func<T[]> getData, string name)
            {
                app.MapGet(route, getData)
                .WithName(name)
                .WithOpenApi();
            }
            
            //app.MapGet("/weatherforecast", () =>
            //    Enumerable.Range(1, 5).Select(index =>
            //        new WeatherForecast
            //        (
            //            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            //            Random.Shared.Next(-20, 55),
            //            summaries[Random.Shared.Next(summaries.Length)]
            //        ))
            //        .ToArray())
            //    .WithName("GetWeatherForecast")
            //    .WithOpenApi();
            app.UseSwaggerUI();
            app.MapControllers();
            app.Run();
        }
    }
}


