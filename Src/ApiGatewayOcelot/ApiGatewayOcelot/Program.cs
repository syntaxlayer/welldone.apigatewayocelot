using Identity.Configuration.Extensions;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace APiGatewayOcelot
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Configuration.SetBasePath(builder.Environment.ContentRootPath)
                .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
            builder.Services.AddOcelot(builder.Configuration);
            builder.Services.AddJWTAuthentification();
            var app = builder.Build();
            await app.UseOcelot();
            await app.RunAsync();
        }
    }
}
