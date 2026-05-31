using System;
using System.Collections.Generic;

namespace Day5_6_Advanced
{
    class Generics
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 泛型 (Generics) ===\n");

            // 1. 泛型方法
            Console.WriteLine("--- 泛型方法 ---");
            Swap(ref 10, ref 20);
            
            int a = 5, b = 10;
            Console.WriteLine($"交換前: a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"交換後: a = {a}, b = {b}");

            string x = "Hello", y = "World";
            Console.WriteLine($"\n交換前: x = {x}, y = {y}");
            Swap(ref x, ref y);
            Console.WriteLine($"交換後: x = {x}, y = {y}");

            // 2. 泛型類別 - Stack
            Console.WriteLine("\n--- 泛型堆疊 ---");
            Stack<int> intStack = new Stack<int>(5);
            intStack.Push(1);
            intStack.Push(2);
            intStack.Push(3);
            Console.WriteLine($"Pop: {intStack.Pop()}");
            Console.WriteLine($"Peek: {intStack.Peek()}");
            Console.WriteLine($"Pop: {intStack.Pop()}");

            Stack<string> stringStack = new Stack<string>(3);
            stringStack.Push("First");
            stringStack.Push("Second");
            stringStack.Push("Third");
            Console.WriteLine($"\nPop: {stringStack.Pop()}");
            Console.WriteLine($"Peek: {stringStack.Peek()}");

            // 3. 泛型類別 - Pair
            Console.WriteLine("\n--- 泛型配對 ---");
            Pair<int, string> pair1 = new Pair<int, string>(1, "One");
            pair1.Display();

            Pair<string, double> pair2 = new Pair<string, double>("Pi", 3.14159);
            pair2.Display();

            // 4. 泛型約束
            Console.WriteLine("\n--- 泛型約束 ---");
            Repository<Product> productRepo = new Repository<Product>();
            productRepo.Add(new Product { Id = 1, Name = "Laptop" });
            productRepo.Add(new Product { Id = 2, Name = "Mouse" });
            
            Product found = productRepo.FindById(1);
            Console.WriteLine($"找到: ID={found.Id}, Name={found.Name}");

            // 5. 泛型集合
            Console.WriteLine("\n--- 泛型集合 ---");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"List<int>: {string.Join(", ", numbers)}");

            Dictionary<string, int> ages = new Dictionary<string, int>
            {
                { "Alice", 25 },
                { "Bob", 30 },
                { "Charlie", 35 }
            };
            Console.WriteLine("Dictionary<string, int>:");
            foreach (var kvp in ages)
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }

            // 6. 協變與逆變示範
            Console.WriteLine("\n--- 協變 (Covariance) ---");
            IEnumerable<string> strings = new List<string> { "A", "B", "C" };
            IEnumerable<object> objects = strings; // 協變
            foreach (var obj in objects)
            {
                Console.WriteLine(obj);
            }

            Console.ReadLine();
        }

        // 泛型方法
        static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        // 顯示陣列內容
        static void PrintArray<T>(T[] array)
        {
            Console.WriteLine($"[{string.Join(", ", array)}]");
        }
    }

    // 泛型堆疊類別
    class Stack<T>
    {
        private T[] items;
        private int top;

        public Stack(int size)
        {
            items = new T[size];
            top = -1;
        }

        public void Push(T item)
        {
            if (top >= items.Length - 1)
            {
                Console.WriteLine("堆疊已滿!");
                return;
            }
            items[++top] = item;
            Console.WriteLine($"Push: {item}");
        }

        public T Pop()
        {
            if (top < 0)
            {
                throw new InvalidOperationException("堆疊是空的!");
            }
            return items[top--];
        }

        public T Peek()
        {
            if (top < 0)
            {
                throw new InvalidOperationException("堆疊是空的!");
            }
            return items[top];
        }

        public bool IsEmpty()
        {
            return top < 0;
        }
    }

    // 泛型配對類別
    class Pair<TFirst, TSecond>
    {
        public TFirst First { get; set; }
        public TSecond Second { get; set; }

        public Pair(TFirst first, TSecond second)
        {
            First = first;
            Second = second;
        }

        public void Display()
        {
            Console.WriteLine($"Pair: ({First}, {Second})");
        }
    }

    // 實體介面 (用於泛型約束)
    interface IEntity
    {
        int Id { get; set; }
    }

    // Product 實作 IEntity
    class Product : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // 泛型倉儲類別 (使用約束)
    class Repository<T> where T : IEntity
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
            Console.WriteLine($"已新增: ID={item.Id}");
        }

        public T FindById(int id)
        {
            foreach (T item in items)
            {
                if (item.Id == id)
                    return item;
            }
            return default(T);
        }

        public List<T> GetAll()
        {
            return new List<T>(items);
        }
    }
}
