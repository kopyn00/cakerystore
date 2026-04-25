using CakeStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CakeStore.Api.Data;

public class CakeStoreContext(DbContextOptions<CakeStoreContext> options) 
    : DbContext(options)
{
    public DbSet<Cake> Cakes => Set<Cake>();

    public DbSet<CakeType> CakeTypes => Set<CakeType>();
}
