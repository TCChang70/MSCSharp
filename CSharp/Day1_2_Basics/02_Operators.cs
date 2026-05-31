using System;

namespace Day1_2_Basics
{
    class Operators
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 運算子 ===\n");

            // 1. 算術運算子
            Console.WriteLine("--- 算術運算子 ---");
            int a = 10, b = 3;
            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine($"加法 a + b = {a + b}");
            Console.WriteLine($"減法 a - b = {a - b}");
            Console.WriteLine($"乘法 a * b = {a * b}");
            Console.WriteLine($"除法 a / b = {a / b}");
            Console.WriteLine($"餘數 a % b = {a % b}");
            Console.WriteLine($"遞增 ++a = {++a}");
            Console.WriteLine($"遞減 --b = {--b}\n");

            // 2. 比較運算子
            Console.WriteLine("--- 比較運算子 ---");
            int x = 5, y = 8;
            Console.WriteLine($"x = {x}, y = {y}");
            Console.WriteLine($"x == y: {x == y}");
            Console.WriteLine($"x != y: {x != y}");
            Console.WriteLine($"x > y: {x > y}");
            Console.WriteLine($"x < y: {x < y}");
            Console.WriteLine($"x >= y: {x >= y}");
            Console.WriteLine($"x <= y: {x <= y}\n");

            // 3. 邏輯運算子
            Console.WriteLine("--- 邏輯運算子 ---");
            bool isAdult = true;
            bool hasTicket = false;
            Console.WriteLine($"isAdult = {isAdult}, hasTicket = {hasTicket}");
            Console.WriteLine($"AND (&&): isAdult && hasTicket = {isAdult && hasTicket}");
            Console.WriteLine($"OR (||): isAdult || hasTicket = {isAdult || hasTicket}");
            Console.WriteLine($"NOT (!): !isAdult = {!isAdult}\n");

            // 4. 賦值運算子
            Console.WriteLine("--- 賦值運算子 ---");
            int num = 10;
            Console.WriteLine($"初始值: num = {num}");
            num += 5;  // num = num + 5
            Console.WriteLine($"num += 5: {num}");
            num -= 3;  // num = num - 3
            Console.WriteLine($"num -= 3: {num}");
            num *= 2;  // num = num * 2
            Console.WriteLine($"num *= 2: {num}");
            num /= 4;  // num = num / 4
            Console.WriteLine($"num /= 4: {num}");
            num %= 3;  // num = num % 3
            Console.WriteLine($"num %= 3: {num}\n");

            // 5. 三元運算子
            Console.WriteLine("--- 三元運算子 ---");
            int score = 75;
            string result = (score >= 60) ? "及格" : "不及格";
            Console.WriteLine($"分數: {score}, 結果: {result}");

            // 6. Null 合併運算子
            Console.WriteLine("\n--- Null 合併運算子 ---");
            string name = null;
            string displayName = name ?? "訪客";
            Console.WriteLine($"顯示名稱: {displayName}");

            Console.ReadLine();
        }
    }
}
