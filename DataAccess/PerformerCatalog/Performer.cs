using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Norbit.Practice
{
    /// <summary>Исполнитель из музыкального репертуара.</summary>
    [Table("Performers")]
    public sealed class Performer
    {
        public const int MaxNameLength = 120;

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PerformerId { get; private set; }

        [MaxLength(MaxNameLength)]
        public string StageName { get; private set; }

        /// <summary>Создаёт исполнителя с указанным кодом и именем.</summary>
        /// <param name="performerId">Положительный код исполнителя.</param>
        /// <param name="stageName">Имя длиной до 120 символов.</param>
        public Performer(int performerId, string stageName)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(performerId);
            if (string.IsNullOrWhiteSpace(stageName))
            {
                throw new ArgumentException("Введите имя исполнителя.");
            }

            string name = stageName.Trim();
            if (name.Length > MaxNameLength)
            {
                throw new ArgumentException($"Имя должно содержать до {MaxNameLength} символов.");
            }

            PerformerId = performerId;
            StageName = name;
        }
    }
}
