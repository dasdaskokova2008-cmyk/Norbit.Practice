using Microsoft.EntityFrameworkCore;

namespace Norbit.Practice
{
    /// <summary>Работает со справочником исполнителей через EF Core.</summary>
    public sealed class EfPerformerRepository(DbContextOptions<MusicContext> options) : IPerformerRepository
    {
        /// <summary>Добавляет исполнителя в справочник.</summary>
        public Performer Create(Performer performer)
        {
            ArgumentNullException.ThrowIfNull(performer);
            using var context = new MusicContext(options);
            context.Performers.Add(performer);
            context.SaveChanges();
            return performer;
        }

        /// <summary>Возвращает исполнителей в порядке возрастания кода.</summary>
        public IReadOnlyList<Performer> GetAll()
        {
            using var context = new MusicContext(options);
            return context.Performers.AsNoTracking().OrderBy(performer => performer.PerformerId).ToList();
        }

        /// <summary>Меняет имя исполнителя по коду.</summary>
        public bool Update(Performer performer)
        {
            ArgumentNullException.ThrowIfNull(performer);
            using var context = new MusicContext(options);
            return context.Performers
                .Where(item => item.PerformerId == performer.PerformerId)
                .ExecuteUpdate(update => update.SetProperty(item => item.StageName, performer.StageName)) == 1;
        }

        /// <summary>Удаляет исполнителя по коду.</summary>
        public bool Delete(int performerId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(performerId);
            using var context = new MusicContext(options);
            return context.Performers.Where(item => item.PerformerId == performerId).ExecuteDelete() == 1;
        }
    }
}
