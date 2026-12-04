using BelgeKasa.Models;
using Microsoft.EntityFrameworkCore;

namespace BelgeKasa.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Belge> Belgeler => Set<Belge>();
}