using ers_config;
using StreetFinder.Code;

namespace StreetFinder
{
    public class Program
    {
        public static void Main(string[] args)
        {
#if DEBUG
  //          DebugConfig.ProcessDotEnvFile(DebugConfig.FindAzureConfigInParents(".env"));
#endif
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddSingleton<IDataAdapter, LocalResourceDataAdpater>();
            //builder.Services.AddHttpClient<IMapService, AzureMapServiceClient>();
            var app = builder.Build();

            //warm up the data service
            app.Lifetime.ApplicationStarted.Register(() => app.Services.GetService(typeof(IDataAdapter)));

           app.Use(async (ctx, next) =>
            {
                var prefix = ctx.Request.Headers["X-Forwarded-Prefix"].FirstOrDefault();
                if (!string.IsNullOrEmpty(prefix))
                {
                    if (!prefix.StartsWith("/"))
                    {
                        prefix = "/" + prefix;
                    }
                    prefix = prefix.TrimEnd('/');

                    ctx.Request.PathBase = prefix;

                    if (ctx.Request.Path.StartsWithSegments(prefix, out var remainingPath))
                    {
                        ctx.Request.Path = remainingPath;
                    }
                }

                await next();
            });

            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllers();
            app.MapRazorPages();
            app.Run();
        }
    }
}
