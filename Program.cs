using System;
using System.Collections;
using System.Collections.Generic;

namespace SmartStackTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] initialData = { 10, 20, 30 };
            var stack = new SmartStack<int>(initialData);

            void PrintState()
            {

                Console.WriteLine($"Вместимость: {stack.Capacity}, Элементов: {stack.Count}");
                Console.WriteLine($"Содержимое: [ {string.Join(", ", stack)} ]");
                Console.WriteLine();
            }

            PrintState();

            stack.Push(40);
            stack.Push(50);
            PrintState();

            stack.PushRange(new int[] { 60, 70 });
            PrintState();

            Console.WriteLine($"Вершина: {stack.Peek()}");
            Console.WriteLine($"Удаление: {stack.Pop()}");
            Console.WriteLine();
            PrintState();

            Console.WriteLine($"Проверка есть ли 30 в стеке? {stack.Contains(30)}");
            Console.WriteLine($"Элемент на вершине по индексу [0]: {stack[0]}");
            Console.WriteLine();

            PrintState();

            Console.ReadLine();
        }

        public class SmartStack<T> : IEnumerable<T>
        {
            private T[] _items;
            private int _count;

            public int Count => _count;
            public int Capacity => _items.Length;


            public SmartStack() : this(4)
            {

            }

            public SmartStack(int capacity)
            {
                if (capacity < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(capacity), "");
                }
                _items = new T[capacity];
                _count = 0;
            }

            public SmartStack(IEnumerable<T> collection)
            {
                if (collection == null)
                {
                    throw new ArgumentNullException(nameof(collection));
                }

                int initialCapacity = 4;
                if (collection is ICollection<T> col)
                {
                    initialCapacity = col.Count;
                }

                _items = new T[initialCapacity];
                _count = 0;

                PushRange(collection);
            }

            public void Push(T item)
            {
                if (_count == _items.Length)
                {
                    int newCapacity = _items.Length == 0 ? 4 : _items.Length * 2;
                    T[] newArray = new T[newCapacity];

                    Array.Copy(_items, newArray, _count);

                    _items = newArray;
                }

                _items[_count++] = item;
            }

            public void PushRange(IEnumerable<T> collection)
            {
                if (collection == null)
                {
                    throw new ArgumentNullException(nameof(collection));
                }

                foreach (var item in collection)
                {
                    Push(item);
                }
            }



            public T Peek()
            {
                if (_count == 0)
                {
                    throw new InvalidOperationException("Стек пуст.");
                }

                return _items[_count - 1];
            }

            public T Pop()
            {
                if (_count == 0)
                {
                    throw new InvalidOperationException("Стек пуст.");
                }

                _count--;

                T item = _items[_count];
                _items[_count] = default;

                return item;
            }

            public bool Contains(T item)
            {
                var comparer = EqualityComparer<T>.Default;

                for (int i = 0; i < _count; i++)
                {
                    if (comparer.Equals(_items[i], item))
                    {
                        return true;
                    }
                }

                return false;
            }

            public T this[int index]
            {
                get
                {
                    if (index < 0 || index >= _count)
                    {
                        throw new ArgumentOutOfRangeException(nameof(index), "Индекс находится вне границ стека.");
                    }

                    return _items[_count - 1 - index];
                }
            }

            public IEnumerator<T> GetEnumerator()
            {
                for (int i = _count - 1; i >= 0; i--)
                {
                    yield return _items[i];
                }
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }
    }

}
