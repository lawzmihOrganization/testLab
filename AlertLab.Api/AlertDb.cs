using Microsoft.EntityFrameworkCore;

namespace AlertLab.Api;

public class AlertDb(DbContextOptions<AlertDb> options) : DbContext(options)
{
    public DbSet<Alert> Alerts => Set<Alert>();
}
