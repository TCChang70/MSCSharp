using System;

namespace Day1_2_Basics
{
    class Loops
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 迴圈 ===\n");

            // 1. for 迴圈
            Console.WriteLine("--- for 迴圈 ---");
            Console.WriteLine("印出 1 到 5:");
            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine("\n");

            // 2. while 迴圈
            Console.WriteLine("--- while 迴圈 ---");
            Console.WriteLine("倒數計時:");
            int count = 5;
            while (count > 0)
            {
                Console.Write($"{count} ");
                count--;
            }
            Console.WriteLine("發射!\n");

            // 3. do-while 迴圈
            Console.WriteLine("--- do-while 迴圈 ---");
            int number = 1;
            do
            {
                Console.WriteLine($"執行次數: {number}");
                number++;
            } while (number <= 3);
            Console.WriteLine();

            // 4. foreach 迴圈
            Console.WriteLine("--- foreach 迴圈 ---");
            string[] fruits = { "蘋果", "香蕉", "橘子", "葡萄" };
            Console.WriteLine("水果清單:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"- {fruit}");
            }
            Console.WriteLine();

            // 5. break 和 continue
            Console.WriteLine("--- break 和 continue ---");
            Console.WriteLine("找到第一個大於 5 的數字:");
            for (int i = 1; i <= 10; i++)
            {
                if (i > 5)
                {
                    Console.WriteLine($"找到: {i}");
                    break;  // 跳出迴圈
                }
            }

            Console.WriteLine("\n只印出奇數:");
            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    continue;  // 跳過本次迭代
                }
                Console.Write($"{i} ");
            }
            Console.WriteLine("\n");

            // 6. 巢狀迴圈 - 九九乘法表
            Console.WriteLine("--- 巢狀迴圈：九九乘法表 ---");
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 9; j++)
                {
                    Console.Write($"{i}x{j}={i * j,2}  ");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
