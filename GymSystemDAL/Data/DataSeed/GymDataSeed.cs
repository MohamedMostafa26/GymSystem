using GymSystemDAL.Context;
using GymSystemDAL.Models.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GymSystemDAL.Data.DataSeed
{
    public class GymDataSeed
    {
        public static async Task SeedAsync(GymdbContext dbcontext , string seedFilePath , ILogger logger , CancellationToken ct=default)
        {
            try
            {
                if (! await dbcontext.Set<Plan>().AnyAsync(ct))
                {
                    var plan = LoadDataFromJsonFile<Plan>("plans.json", seedFilePath);

                    if(plan.Count >0)
                    {
                        dbcontext.Set<Plan>().AddRange(plan);
                        logger.LogInformation($"Seeded {plan.Count} plans .");
                    }    

                }
                if(dbcontext.ChangeTracker.HasChanges())
                
                    await dbcontext.SaveChangesAsync(ct);
                
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding Failed");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string FileName, string FolderPath)
        {
            var filepath  = Path.Combine(FolderPath, FileName);
            if (!File.Exists(filepath))
                throw new FileNotFoundException($"Seed Data Not Found : {filepath}");
            var Data = File.ReadAllText(filepath);
            var Option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            Option.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(Data, Option) ?? [];
        }
    }
}
