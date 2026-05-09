using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CraftsShopApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CraftProduct> CraftProducts { get; set; }
}