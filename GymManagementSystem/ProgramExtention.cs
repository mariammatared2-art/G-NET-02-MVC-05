using GymManagementSystem.DAL.Data.DataSeed;
using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Repositories.Classes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL
{
    public static class ProgramExtention
    {
        public static async void MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending = await dbcontext.Database.GetPendingMigrationsAsync();
            if(pending.Any())
            {
                logger.LogInformation($"Aplying {pending.Count()} Pending Migrations ");
               await dbcontext.Database.MigrateAsync();
            }
            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbcontext, seedPath, logger);
        }
         
    }
}
