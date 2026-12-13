using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Norbit.Practice
{
    /// <summary>Консольный справочник исполнителей.</summary>
    public class Program
    {
        /// <summary>Читает настройки подключения и открывает меню.</summary>
        public static void Main(string[] args)
        {
            try
            {
                bool local = args.Contains("--sqlite");
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json")
                    .Build();

                string key = local ? "SQLite" : "MusicRepertoire";
                string? connectionString = config.GetConnectionString(key);
                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    Console.WriteLine($"Заполните ConnectionStrings → {key} в appsettings.json.");
                    return;
                }

                var options = new DbContextOptionsBuilder<MusicContext>();
                Func<DbConnection> createConnection;
                if (local)
                {
                    createConnection = () => new SqliteConnection(connectionString);
                    options.UseSqlite(connectionString);
                    using var connection = createConnection();
                    connection.Open();
                    using var command = connection.CreateCommand();
                    command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table'";
                    if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    {
                        command.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Sql", "SQLite.sql"));
                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    createConnection = () => new SqlConnection(connectionString);
                    options.UseSqlServer(connectionString);
                }

                Console.WriteLine($"ИСПОЛНИТЕЛИ  /  {(local ? "SQLite" : "SQL Server")}");
                while (true)
                {
                    Console.Write("\n1  ADO.NET\n2  Entity Framework Core\n0  Выход\nВыберите способ работы: ");
                    string? mode = Console.ReadLine();
                    if (mode is null or "0")
                    {
                        return;
                    }

                    IPerformerRepository? repository = mode switch
                    {
                        "1" => new AdoPerformerRepository(createConnection),
                        "2" => new EfPerformerRepository(options.Options),
                        _ => null
                    };
                    if (repository is null)
                    {
                        Console.WriteLine("Введите 1, 2 или 0.");
                        continue;
                    }

                    Console.WriteLine(mode == "1" ? "\nADO.NET" : "\nEntity Framework Core");
                    Console.WriteLine(RunAction(repository, "1"));
                    while (true)
                    {
                        Console.Write("\n1  Показать список\n2  Добавить исполнителя\n3  Изменить имя\n4  Удалить исполнителя\n0  Назад\nВыберите действие: ");
                        string? action = Console.ReadLine();
                        if (action is null or "0")
                        {
                            break;
                        }

                        Console.WriteLine(RunAction(repository, action));
                    }
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("Ввод завершён.");
            }
            catch (DbException error)
            {
                Console.WriteLine(DescribeError(error));
            }
            catch (Exception error) when (error is IOException or InvalidDataException or FormatException or ArgumentException or UnauthorizedAccessException)
            {
                Console.WriteLine("Проверьте appsettings.json и доступ к файлам приложения.");
            }
        }

        /// <summary>Выполняет выбранную операцию и возвращает сообщение для консоли.</summary>
        private static string RunAction(IPerformerRepository repository, string action)
        {
            try
            {
                switch (action)
                {
                    case "1":
                        var performers = repository.GetAll();
                        return performers.Count == 0 ? "Справочник пуст." :
                            string.Join(Environment.NewLine, performers.Select(p => $"{p.PerformerId}. {p.StageName}"));
                    case "2":
                        var created = repository.Create(ReadPerformer(ReadId()));
                        return $"Добавлен исполнитель №{created.PerformerId} — {created.StageName}.";
                    case "3":
                    case "4":
                        int id = ReadId();
                        var current = repository.GetAll().FirstOrDefault(p => p.PerformerId == id);
                        if (current is null)
                        {
                            return "Исполнитель не найден.";
                        }

                        if (action == "3")
                        {
                            Console.WriteLine($"Текущее имя — {current.StageName}");
                            return repository.Update(ReadPerformer(id)) ? "Имя изменено." : "Исполнитель не найден.";
                        }

                        Console.Write($"Удалить «{current.StageName}»? Введите да для подтверждения: ");
                        return Console.ReadLine()?.Trim().ToLowerInvariant() == "да"
                            ? (repository.Delete(id) ? "Исполнитель удалён." : "Исполнитель не найден.")
                            : "Удаление отменено.";
                    default:
                        return "Введите номер от 0 до 4.";
                }
            }
            catch (ArgumentException error)
            {
                return error.Message;
            }
            catch (DbUpdateException error) when (error.GetBaseException() is DbException cause)
            {
                return DescribeError(cause);
            }
            catch (DbException error)
            {
                return DescribeError(error);
            }
        }

        /// <summary>Читает положительный номер исполнителя.</summary>
        private static int ReadId()
        {
            Console.Write("Номер исполнителя: ");
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (!int.TryParse(input, out int id) || id <= 0)
            {
                throw new ArgumentException("Введите положительное целое число.");
            }

            return id;
        }

        /// <summary>Создаёт исполнителя с введённым именем.</summary>
        private static Performer ReadPerformer(int id)
        {
            Console.Write("Имя или псевдоним: ");
            return new Performer(id, Console.ReadLine() ?? throw new EndOfStreamException());
        }

        /// <summary>Поясняет причину ошибки базы данных.</summary>
        private static string DescribeError(DbException error) => error switch
        {
            SqlException { Number: 2601 or 2627 } or SqliteException { SqliteExtendedErrorCode: 1555 or 2067 }
                => "Этот номер уже занят.",
            SqlException { Number: 547 } or SqliteException { SqliteExtendedErrorCode: 787 }
                => "Исполнитель связан с произведениями. Удаление невозможно.",
            SqlException { Number: 208 } => "Создайте таблицы MusicRepertoire с помощью Sql/02_SchemaAndData.sql.",
            SqlException => "Проверьте адрес SQL Server, имя базы и права доступа.",
            _ => $"Ошибка базы данных. Код {error.ErrorCode}."
        };
    }
}
