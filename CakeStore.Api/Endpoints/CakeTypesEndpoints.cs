using CakeStore.Api.Data;
using CakeStore.Api.Dtos;
using CakeStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CakeStore.Api.Endpoints;

public static class CakeTypesEndpoints
{
    const string GetCakeTypesEndpointName = "GetType";
    public static void MapCakeTypesEndpoints (this WebApplication app){
        var group = app.MapGroup("/caketypes");

        group.MapGet("/", async (CakeStoreContext dbContext) 
        => await dbContext.CakeTypes
                            .Select(CakeType => new CakeTypesDto(
                                CakeType.Id,
                                CakeType.Name
                            )).AsNoTracking()
                            .ToListAsync()
        );
    }
}
