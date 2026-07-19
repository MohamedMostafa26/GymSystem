using GymSystemBLL.Utilites;
using GymSystemDAL.Context;
using GymSystemDAL.Data.DataSeed;
using Microsoft.EntityFrameworkCore;

namespace GymSystemPL.ProgranExtention
{
    public static class ProgramExtention
    {
        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            using var Scope = app.Services.CreateScope();
            var dbcontext = Scope.ServiceProvider.GetRequiredService<GymdbContext>();
            var Logger = Scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var configration = Scope.ServiceProvider.GetRequiredService<IConfiguration >();

            var pennding = await dbcontext.Database.GetPendingMigrationsAsync();

            if(pennding.Any())
            {
                Logger.LogInformation($"Aplly {pennding.Count()} Pending Migration...");
                await dbcontext.Database.MigrateAsync();
                    
            }

            var seedpath = Path.Combine(app.Environment.ContentRootPath,"wwwroot", "Files");
            await GymDataSeed.SeedAsync( dbcontext, seedpath, Logger);

        }
    }
}
