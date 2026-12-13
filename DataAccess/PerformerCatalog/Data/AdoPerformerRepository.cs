using System.Data;
using System.Data.Common;

namespace Norbit.Practice
{
    /// <summary>Выполняет параметризованные команды ADO.NET.</summary>
    public sealed class AdoPerformerRepository(Func<DbConnection> createConnection) : IPerformerRepository
    {
        /// <summary>Добавляет исполнителя в справочник.</summary>
        public Performer Create(Performer performer)
        {
            ArgumentNullException.ThrowIfNull(performer);
            ExecuteChange(
                "INSERT INTO Performers (PerformerId, StageName) VALUES (@id, @name)",
                performer.PerformerId, performer.StageName);
            return performer;
        }

        /// <summary>Возвращает исполнителей в порядке возрастания кода.</summary>
        public IReadOnlyList<Performer> GetAll()
        {
            using var connection = createConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT PerformerId, StageName FROM Performers ORDER BY PerformerId";

            using var reader = command.ExecuteReader();
            var performers = new List<Performer>();
            while (reader.Read())
            {
                performers.Add(new Performer(reader.GetInt32(0), reader.GetString(1)));
            }

            return performers;
        }

        /// <summary>Меняет имя исполнителя по коду.</summary>
        public bool Update(Performer performer)
        {
            ArgumentNullException.ThrowIfNull(performer);
            return ExecuteChange(
                "UPDATE Performers SET StageName = @name WHERE PerformerId = @id",
                performer.PerformerId, performer.StageName) == 1;
        }

        /// <summary>Удаляет исполнителя по коду.</summary>
        public bool Delete(int performerId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(performerId);
            return ExecuteChange("DELETE FROM Performers WHERE PerformerId = @id", performerId) == 1;
        }

        /// <summary>Выполняет изменение и возвращает число затронутых строк.</summary>
        private int ExecuteChange(string sql, int performerId, string? name = null)
        {
            using var connection = createConnection();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;

            var idParameter = command.CreateParameter();
            idParameter.ParameterName = "@id";
            idParameter.DbType = DbType.Int32;
            idParameter.Value = performerId;
            command.Parameters.Add(idParameter);

            if (name is not null)
            {
                var nameParameter = command.CreateParameter();
                nameParameter.ParameterName = "@name";
                nameParameter.DbType = DbType.String;
                nameParameter.Size = Performer.MaxNameLength;
                nameParameter.Value = name;
                command.Parameters.Add(nameParameter);
            }

            return command.ExecuteNonQuery();
        }
    }
}
