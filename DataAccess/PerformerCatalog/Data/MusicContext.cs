using Microsoft.EntityFrameworkCore;

namespace Norbit.Practice
{
    /// <summary>Контекст EF Core для справочника исполнителей.</summary>
    public sealed class MusicContext(DbContextOptions<MusicContext> options) : DbContext(options)
    {
        public DbSet<Performer> Performers => Set<Performer>();
    }
}
