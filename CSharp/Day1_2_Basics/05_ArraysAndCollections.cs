using System;
using System.Collections.Generic;
using System.Linq;

namespace Day1_2_Basics
{
    class ArraysAndCollections
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 陣列與集合 ===\n");

            // 1. 一維陣列
            Console.WriteLine("--- 一維陣列 ---");
            int[] numbers = { 10, 20, 30, 40, 50 };
            Console.WriteLine("陣列元素:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"numbers[{i}] = {numbers[i]}");
            }
            Console.WriteLine();

            // 2. 二維陣列
            Console.WriteLine("--- 二維陣列 ---");
            int[,] matrix = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            Console.WriteLine("矩陣:");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j],3} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // 3. 鋸齒陣列
            Console.WriteLine("--- 鋸齒陣列 ---");
            int[][] jaggedArray = new int[3][];
            jaggedArray[0] = new int[] { 1, 2 };
            jaggedArray[1] = new int[] { 3, 4, 5 };
            jaggedArray[2] = new int[] { 6, 7, 8, 9 };
            
            Console.WriteLine("鋸齒陣列:");
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                Console.Write($"Row {i}: ");
                foreach (int num in jaggedArray[i])
                {
                    Console.Write($"{num} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // 4. List<T> 泛型集合
            Console.WriteLine("--- List<T> 泛型集合 ---");
            List<string> cities = new List<string>();
            cities.Add("台北");
            cities.Add("台中");
            cities.Add("台南");
            cities.Add("高雄");
            
            Console.WriteLine($"城市數量: {cities.Count}");
            Console.WriteLine("城市列表:");
            foreach (string city in cities)
            {
                Console.WriteLine($"- {city}");
            }
            
            cities.Remove("台中");
            Console.WriteLine($"\n移除台中後: {string.Join(", ", cities)}");
            Console.WriteLine();

            // 5. Dictionary<TKey, TValue>
            Console.WriteLine("--- Dictionary<TKey, TValue> ---");
            Dictionary<string, int> scores = new Dictionary<string, int>();
            scores.Add("張三", 85);
            scores.Add("李四", 92);
            scores.Add("王五", 78);
            scores["趙六"] = 88;  // 另一種新增方式
            
            Console.WriteLine("學生成績:");
            foreach (var item in scores)
            {
                Console.WriteLine($"{item.Key}: {item.Value} 分");
            }
            
            if (scores.ContainsKey("李四"))
            {
                Console.WriteLine($"\n李四的成績: {scores["李四"]} 分");
            }
            Console.WriteLine();

            // 6. 陣列常用方法
            Console.WriteLine("--- 陣列常用方法 ---");
            int[] nums = { 5, 2, 8, 1, 9, 3 };
            Console.WriteLine($"原始陣列: {string.Join(", ", nums)}");
            
            Array.Sort(nums);
            Console.WriteLine($"排序後: {string.Join(", ", nums)}");
            
            Array.Reverse(nums);
            Console.WriteLine($"反轉後: {string.Join(", ", nums)}");
            
            int index = Array.IndexOf(nums, 8);
            Console.WriteLine($"數字 8 的索引: {index}");
            
            // 7. LINQ 基礎查詢
            Console.WriteLine("\n--- LINQ 基礎查詢 ---");
            int[] data = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            var evenNumbers = data.Where(n => n % 2 == 0).ToArray();
            Console.WriteLine($"偶數: {string.Join(", ", evenNumbers)}");
            
            var sum = data.Sum();
            Console.WriteLine($"總和: {sum}");
            
            var average = data.Average();
            Console.WriteLine($"平均值: {average}");
            
            var max = data.Max();
            Console.WriteLine($"最大值: {max}");

            Console.ReadLine();
        }
    }
}
