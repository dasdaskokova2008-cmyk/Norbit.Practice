using System;
using System.IO;

namespace Norbit.Practice
{
    /// <summary>
    /// Вход в консольное приложение.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Выполняет выбранные пользователем операции с одним стеком.
        /// </summary>
        public static void Main()
        {
            var stack = new SmartStack<int>();

            while (true)
            {
                Console.WriteLine();
              
                Console.WriteLine("1 — Добавить элемент на вершину стека (Push)");
                Console.WriteLine("2 — Добавить несколько элементов на вершину стека (PushRange)");
                Console.WriteLine("3 — Удалить вершину и показать удалённый элемент (Pop)");
                Console.WriteLine("4 — Показать вершину без удаления (Peek)");
                Console.WriteLine("5 — Проверить наличие элемента в стеке (Contains)");
                Console.WriteLine("6 — Показать количество элементов (Count)");
                Console.WriteLine("7 — Показать ёмкость массива (Capacity)");
                Console.WriteLine("8 — Вывести стек от вершины к основанию (IEnumerable)");
                Console.WriteLine("9 — Получить или изменить элемент по глубине (индексатор)");
                Console.WriteLine("0 — Выйти");

                try
                {
                    int choice = ReadNumber("Выберите действие: ");
                    switch (choice)
                    {
                        case 1:
                            int number = ReadNumber("Введите число: ");
                            int count = stack.Push(number);
                            Console.WriteLine($"Добавлено число {number}. В стеке элементов: {count}.");
                            break;

                        case 2:
                            int[] numbers = ReadNumbers();
                            int addedCount = stack.PushRange(numbers);
                            Console.WriteLine($"Добавлено элементов: {addedCount}.");
                            break;

                        case 3:
                            int removedItem = stack.Pop();
                            Console.WriteLine($"Удалённый элемент: {removedItem}");
                            break;

                        case 4:
                            int topItem = stack.Peek();
                            Console.WriteLine($"Вершина стека: {topItem}");
                            break;

                        case 5:
                            int searchNumber = ReadNumber("Какое число найти? ");
                            bool found = stack.Contains(searchNumber);
                            Console.WriteLine(found ? "Элемент найден." : "Элемент не найден.");
                            break;

                        case 6:
                            Console.WriteLine($"Количество элементов: {stack.Count}");
                            break;

                        case 7:
                            Console.WriteLine($"Ёмкость массива: {stack.Capacity}");
                            break;

                        case 8:
                            if (stack.Count == 0)
                            {
                                Console.WriteLine("Стек пуст.");
                                break;
                            }

                            Console.WriteLine("От вершины к основанию:");
                            foreach (int item in stack)
                            {
                                Console.WriteLine(item);
                            }
                            break;

                        case 9:
                            int depth = ReadDepth(stack.Count);
                            int selectedItem = stack[depth];
                            Console.WriteLine($"Элемент на глубине {depth}: {selectedItem}");
                            Console.Write("Изменить элемент? (да/нет): ");
                            string answer = Console.ReadLine() ?? throw new EndOfStreamException();
                            if (answer.Trim().Equals("да", StringComparison.OrdinalIgnoreCase))
                            {
                                stack[depth] = ReadNumber("Введите новое число: ");
                                Console.WriteLine($"Новое значение: {stack[depth]}");
                            }
                            break;

                        case 0:
                            return;

                        default:
                            Console.WriteLine("Выберите действие от 0 до 9.");
                            break;
                    }
                }
                catch (EndOfStreamException)
                {
                    return;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        /// <summary>
        /// Считывает числа для группового добавления.
        /// </summary>
        /// <returns>Массив чисел в порядке ввода.</returns>
        /// <exception cref="ArgumentException">Строка пуста или содержит ошибку.</exception>
        private static int[] ReadNumbers()
        {
            Console.Write("Введите числа через пробел: ");
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                throw new ArgumentException("Введите хотя бы одно число.");
            }

            int[] numbers = new int[parts.Length];
            for (int index = 0; index < parts.Length; index++)
            {
                if (!int.TryParse(parts[index], out numbers[index]))
                {
                    throw new ArgumentException($"«{parts[index]}» — некорректное целое число.");
                }
            }

            return numbers;
        }

        /// <summary>
        /// Запрашивает глубину существующего элемента.
        /// </summary>
        /// <param name="count">Количество элементов в стеке.</param>
        /// <returns>Глубина от вершины стека.</returns>
        private static int ReadDepth(int count)
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Стек пуст.");
            }

            int depth = ReadNumber($"Введите глубину от 0 до {count - 1}: ");
            if (depth < 0 || depth >= count)
            {
                throw new ArgumentException("Глубина вне границ стека.");
            }

            return depth;
        }

        /// <summary>
        /// Считывает целое число с консоли.
        /// </summary>
        /// <param name="message">Приглашение к вводу.</param>
        /// <returns>Введённое число.</returns>
        /// <exception cref="ArgumentException">Введено некорректное число.</exception>
        private static int ReadNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (!int.TryParse(input, out int number))
            {
                throw new ArgumentException("Введите целое число.");
            }

            return number;
        }
    }
}
