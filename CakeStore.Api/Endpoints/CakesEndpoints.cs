using CakeStore.Api.Data;
using CakeStore.Api.Dtos;
using CakeStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CakeStore.Api.Endpoints;

public static class CakesEndpoints
{
    const string GetCakeEndpointName = "GetCake";
    public static void MapCakesEndpoints(this WebApplication app)
    {
        // GET /health 
        app.MapHealthChecks("/health");
        
        var group = app.MapGroup("/cakes");

        // GET /cakes
        group.MapGet("/", async (CakeStoreContext dbContext) 
            => await dbContext.Cakes
                                .Include(cake =>  cake.CakeType)
                                .Select(cake => new CakeSummaryDto(
                                    cake.Id,
                                    cake.Name,
                                    cake.CakeType!.Name,
                                    cake.Price,
                                    cake.ReleaseDate
                                ))
                                .AsNoTracking()
                                .ToListAsync()
        );

        // GET /cakes/{id}
        group.MapGet("/{id}", async (int id, CakeStoreContext dbContext)  => 
        {
            var cake = await dbContext.Cakes.FindAsync(id);

            return cake is null ? Results.NotFound() : Results.Ok(            
                new CakeDetailsDto (
                    cake.Id,
                    cake.Name,
                    cake.CakeTypeId,
                    cake.Price,
                    cake.ReleaseDate
                )
            );
        })
        .WithName(GetCakeEndpointName);

        // POST /cakes
        group.MapPost("/", async (CreateCakeDto newCake, CakeStoreContext dbContext) =>
        {
            Cake cake = new()
            {
                Name = newCake.Name,
                CakeTypeId = newCake.CakeTypeId,
                Price = newCake.Price,
                ReleaseDate = newCake.ReleaseDate
            };

            dbContext.Cakes.Add(cake);
            // async 
            await dbContext.SaveChangesAsync();
            CakeDetailsDto cakeDto = new (
                cake.Id,
                cake.Name,
                cake.CakeTypeId,
                cake.Price,
                cake.ReleaseDate
            );
            return Results.CreatedAtRoute(GetCakeEndpointName, new {id = cakeDto.Id}, cakeDto);
        });

        // PUT /cakes/{id}
        group.MapPut("/{id}", async (int id, UpdateCakeDto updatedCake, CakeStoreContext dbContext) =>
        {   
            var existingCake = await dbContext.Cakes.FindAsync(id);

            if(existingCake == null) return Results.NotFound();

            existingCake.Name = updatedCake.Name;
            existingCake.CakeTypeId = updatedCake.CakeTypeId;
            existingCake.Price = updatedCake.Price;
            existingCake.ReleaseDate = updatedCake.ReleaseDate;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        // DELETE /cakes/{id}
        group.MapDelete("/{id}", async (int id, CakeStoreContext dbContext) =>
        {
            await dbContext.Cakes
                           .Where(cake => cake.Id == id)
                           .ExecuteDeleteAsync();
                           
            return Results.NoContent();   
        });
    }
}
