namespace Norbit.Practice
{
    /// <summary>Операции со справочником исполнителей.</summary>
    public interface IPerformerRepository
    {
        /// <summary>Сохраняет исполнителя и возвращает его после успешной записи.</summary>
        Performer Create(Performer performer);

        /// <summary>Возвращает исполнителей в порядке возрастания кода.</summary>
        IReadOnlyList<Performer> GetAll();

        /// <summary>Меняет имя. Возвращает false, если код отсутствует.</summary>
        bool Update(Performer performer);

        /// <summary>Удаляет исполнителя. Возвращает false, если код отсутствует.</summary>
        bool Delete(int performerId);
    }
}
