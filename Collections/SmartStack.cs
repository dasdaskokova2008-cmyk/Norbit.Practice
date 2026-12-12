using System;
using System.Collections;
using System.Collections.Generic;

namespace Norbit.Practice
{
    /// <summary>
    /// Хранит элементы в стеке с автоматически растущей ёмкостью.
    /// </summary>
    /// <typeparam name="T">Тип элементов стека.</typeparam>
    public class SmartStack<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;
        private T[] _items;

        public int Count { get; private set; }

        public int Capacity => _items.Length;

        /// <summary>
        /// Создаёт пустой стек с ёмкостью четыре элемента.
        /// </summary>
        public SmartStack() : this(DefaultCapacity)
        {
        }

        /// <summary>
        /// Создаёт пустой стек заданной ёмкости.
        /// </summary>
        /// <param name="capacity">Начальная длина массива.</param>
        /// <exception cref="ArgumentOutOfRangeException">Ёмкость отрицательная.</exception>
        public SmartStack(int capacity)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(capacity);
            _items = new T[capacity];
        }

        /// <summary>
        /// Копирует последовательность в стек. Последний элемент становится вершиной.
        /// </summary>
        /// <param name="collection">Исходная последовательность.</param>
        /// <exception cref="ArgumentNullException">Последовательность равна null.</exception>
        public SmartStack(IEnumerable<T> collection) : this()
        {
            PushRange(collection);
            Array.Resize(ref _items, Count);
        }

        /// <summary>
        /// Получает или изменяет элемент по глубине от вершины.
        /// </summary>
        /// <param name="depth">Глубина от 0 до Count − 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">Недопустимая глубина.</exception>
        public T this[int depth]
        {
            get => _items[GetArrayIndex(depth)];
            set => _items[GetArrayIndex(depth)] = value;
        }

        /// <summary>
        /// Добавляет элемент на вершину стека.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        /// <returns>Количество элементов после добавления.</returns>
        public int Push(T item)
        {
            if (Count == Capacity)
            {
                int newCapacity = Capacity == 0 ? DefaultCapacity : checked(Capacity * 2);
                Array.Resize(ref _items, newCapacity);
            }

            _items[Count] = item;
            Count++;
            return Count;
        }

        /// <summary>
        /// Добавляет последовательность так, что последняя запись становится вершиной.
        /// </summary>
        /// <param name="collection">Добавляемые элементы.</param>
        /// <returns>Количество добавленных элементов.</returns>
        /// <exception cref="ArgumentNullException">Последовательность равна null.</exception>
        public int PushRange(IEnumerable<T> collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            int initialCount = Count;

            foreach (T item in collection)
            {
                Push(item);
            }

            return Count - initialCount;
        }

        /// <summary>
        /// Снимает элемент с вершины стека.
        /// </summary>
        /// <returns>Удалённый элемент.</returns>
        /// <exception cref="InvalidOperationException">Стек пуст.</exception>
        public T Pop()
        {
            T item = Peek();
            Count--;
            _items[Count] = default!;
            return item;
        }

        /// <summary>
        /// Читает вершину, сохраняя элемент в стеке.
        /// </summary>
        /// <returns>Верхний элемент.</returns>
        /// <exception cref="InvalidOperationException">Стек пуст.</exception>
        public T Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Стек пуст.");
            }

            return _items[Count - 1];
        }

        /// <summary>
        /// Проверяет наличие элемента в стеке.
        /// </summary>
        /// <param name="item">Искомое значение.</param>
        /// <returns>true, если значение найдено.</returns>
        public bool Contains(T item)
        {
            for (int index = 0; index < Count; index++)
            {
                if (EqualityComparer<T>.Default.Equals(_items[index], item))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Перебирает элементы от вершины к основанию.
        /// </summary>
        /// <returns>Обобщённый перечислитель стека.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (int index = Count - 1; index >= 0; index--)
            {
                yield return _items[index];
            }
        }

        /// <summary>
        /// Поддерживает обход через необобщённый интерфейс IEnumerable.
        /// </summary>
        /// <returns>Перечислитель стека.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Преобразует глубину в индекс внутреннего массива.
        /// </summary>
        /// <param name="depth">Глубина от вершины.</param>
        /// <returns>Индекс занятой ячейки.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Недопустимая глубина.</exception>
        private int GetArrayIndex(int depth)
        {
            if (depth < 0 || depth >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(depth), "Глубина вне границ стека.");
            }

            return Count - 1 - depth;
        }
    }
}
