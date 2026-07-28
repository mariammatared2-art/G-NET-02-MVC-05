using GymManagementSystem.DAL.Data.DbContexts;
using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.DataSeed
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedFilePase, ILogger logger, CancellationToken ct)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.Json", sedFilePase);
                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"seeded {plans.Count} plans");
                    }
                }
                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, "Gym Data Seeding Failed");
                throw;
            }
        }

        public static async Task SeedAsync(GymDbContext dbcontext, string seedPath, ILogger<Repositories.Classes.Program> logger)
        {
            throw new NotImplementedException();
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName , string folderPath ) 
        {
            var filePath= Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
            throw new FileNotFoundException($"Seed Data File Not Found:{filePath}");
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data)??[];

        }
    }

}