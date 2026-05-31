using System;
using System.Collections.Generic;
using System.Linq;

namespace Day5_6_Advanced
{
    class LambdaExpressions
    {
        // 委派定義
        delegate int MathOperation(int a, int b);
        delegate bool Predicate(int number);
        delegate void PrintMessage(string message);

        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Lambda 表達式 ===\n");

            // 1. 傳統委派方式
            Console.WriteLine("--- 傳統委派 ---");
            MathOperation add = Add;
            Console.WriteLine($"5 + 3 = {add(5, 3)}");

            // 2. Lambda 表達式基礎
            Console.WriteLine("\n--- Lambda 表達式 ---");
            MathOperation addLambda = (a, b) => a + b;
            MathOperation subtractLambda = (a, b) => a - b;
            MathOperation multiplyLambda = (a, b) => a * b;
            MathOperation divideLambda = (a, b) => a / b;

            Console.WriteLine($"使用 Lambda:");
            Console.WriteLine($"10 + 5 = {addLambda(10, 5)}");
            Console.WriteLine($"10 - 5 = {subtractLambda(10, 5)}");
            Console.WriteLine($"10 * 5 = {multiplyLambda(10, 5)}");
            Console.WriteLine($"10 / 5 = {divideLambda(10, 5)}");

            // 3. Lambda 不同形式
            Console.WriteLine("\n--- Lambda 不同形式 ---");
            
            // 單一參數，不需括號
            Func<int, int> square = x => x * x;
            Console.WriteLine($"5 的平方: {square(5)}");

            // 無參數
            Func<string> getMessage = () => "Hello Lambda!";
            Console.WriteLine(getMessage());

            // 多行 Lambda
            Func<int, int, string> compare = (a, b) =>
            {
                if (a > b) return $"{a} 大於 {b}";
                else if (a < b) return $"{a} 小於 {b}";
                else return $"{a} 等於 {b}";
            };
            Console.WriteLine(compare(10, 5));

            // 4. Func 和 Action
            Console.WriteLine("\n--- Func 和 Action ---");
            
            // Func<T, TResult> - 有回傳值
            Func<int, bool> isEven = n => n % 2 == 0;
            Console.WriteLine($"10 是偶數嗎? {isEven(10)}");

            // Action<T> - 無回傳值
            Action<string> printUpper = str => Console.WriteLine(str.ToUpper());
            printUpper("hello world");

            // 5. Lambda 與集合操作
            Console.WriteLine("\n--- Lambda 與 List ---");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // Where
            var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
            Console.WriteLine($"偶數: {string.Join(", ", evenNumbers)}");

            // Select
            var squares = numbers.Select(n => n * n).ToList();
            Console.WriteLine($"平方: {string.Join(", ", squares)}");

            // OrderBy
            var descendingOrder = numbers.OrderByDescending(n => n).ToList();
            Console.WriteLine($"降序: {string.Join(", ", descendingOrder)}");

            // 6. Lambda 與字串操作
            Console.WriteLine("\n--- Lambda 與字串 ---");
            List<string> fruits = new List<string> { "Apple", "Banana", "Cherry", "Date", "Elderberry" };

            var longFruits = fruits.Where(f => f.Length > 5).ToList();
            Console.WriteLine($"長度 > 5: {string.Join(", ", longFruits)}");

            var upperFruits = fruits.Select(f => f.ToUpper()).ToList();
            Console.WriteLine($"大寫: {string.Join(", ", upperFruits)}");

            // 7. Lambda 與自訂物件
            Console.WriteLine("\n--- Lambda 與自訂物件 ---");
            List<Product> products = new List<Product>
            {
                new Product { Name = "筆記型電腦", Price = 30000, Stock = 5 },
                new Product { Name = "滑鼠", Price = 500, Stock = 20 },
                new Product { Name = "鍵盤", Price = 1500, Stock = 15 },
                new Product { Name = "螢幕", Price = 8000, Stock = 8 }
            };

            // 篩選價格 > 1000 的產品
            var expensiveProducts = products.Where(p => p.Price > 1000);
            Console.WriteLine("價格 > 1000 的產品:");
            foreach (var p in expensiveProducts)
            {
                Console.WriteLine($"  {p.Name}: ${p.Price}");
            }

            // 按價格排序
            var sortedByPrice = products.OrderBy(p => p.Price);
            Console.WriteLine("\n按價格排序:");
            foreach (var p in sortedByPrice)
            {
                Console.WriteLine($"  {p.Name}: ${p.Price}");
            }

            // 計算總庫存價值
            var totalValue = products.Sum(p => p.Price * p.Stock);
            Console.WriteLine($"\n總庫存價值: ${totalValue:N0}");

            // 8. FindAll, Find, Exists
            Console.WriteLine("\n--- List 的 Lambda 方法 ---");
            var cheapProducts = products.FindAll(p => p.Price < 2000);
            Console.WriteLine($"便宜產品數量: {cheapProducts.Count}");

            var firstExpensive = products.Find(p => p.Price > 5000);
            Console.WriteLine($"第一個高價產品: {firstExpensive.Name}");

            bool hasOutOfStock = products.Exists(p => p.Stock == 0);
            Console.WriteLine($"有缺貨產品嗎? {hasOutOfStock}");

            // 9. Lambda 閉包 (Closure)
            Console.WriteLine("\n--- Lambda 閉包 ---");
            int multiplier = 5;
            Func<int, int> multiply = x => x * multiplier;
            Console.WriteLine($"3 * {multiplier} = {multiply(3)}");

            multiplier = 10;
            Console.WriteLine($"3 * {multiplier} = {multiply(3)}");

            // 10. 傳遞 Lambda 給方法
            Console.WriteLine("\n--- 傳遞 Lambda 給方法 ---");
            ProcessNumbers(numbers, n => n * 2, "雙倍");
            ProcessNumbers(numbers, n => n * n, "平方");

            Console.ReadLine();
        }

        // 傳統方法
        static int Add(int a, int b)
        {
            return a + b;
        }

        // 接受 Lambda 的方法
        static void ProcessNumbers(List<int> numbers, Func<int, int> operation, string description)
        {
            Console.WriteLine($"{description}:");
            var results = numbers.Select(operation).ToList();
            Console.WriteLine(string.Join(", ", results));
        }
    }

    // 產品類別
    class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
