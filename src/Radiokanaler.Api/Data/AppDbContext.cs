using Microsoft.EntityFrameworkCore;
using Radiokanaler.Api.Models;

namespace Radiokanaler.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<RadioModel> RadioModels => Set<RadioModel>();
    public DbSet<Channel> Channels => Set<Channel>();
}
