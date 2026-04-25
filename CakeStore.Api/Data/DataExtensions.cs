using CakeStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CakeStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider
                             .GetRequiredService<CakeStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddCakeTypeStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("CakeStore");
        builder.Services.AddScoped<CakeStoreContext>();
        builder.Services.AddSqlite<CakeStoreContext>(
        connString,
        optionsAction: options => options.UseSeeding((context, _) =>
        {
            if (!context.Set<CakeType>().Any())
            {
                context.Set<CakeType>().AddRange(
                    new CakeType { Name = "Tort" },
                    new CakeType { Name = "Sernik" },
                    new CakeType { Name = "Ciasto owocowe" },
                    new CakeType { Name = "Ciasto czekoladowe" },
                    new CakeType { Name = "Ciasto kremowe" },
                    new CakeType { Name = "Ciasto na zimno" },
                    new CakeType { Name = "Tarta" },
                    new CakeType { Name = "Babka" },
                    new CakeType { Name = "Ciasto kruche" },
                    new CakeType { Name = "Ciasto drożdżowe" },
                    new CakeType { Name = "Mazurek" }
                );
                context.SaveChanges();
            }
        })
        );
    }
}
