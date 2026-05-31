using System;
using System.Collections.Generic;
using System.Linq;

namespace Day5_6_Advanced
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public int Score { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Name}, {Age}歲, {Department}, 分數: {Score}";
        }
    }

    class LINQBasics
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# LINQ 基礎 ===\n");

            // 準備測試資料
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "張小明", Age = 20, Department = "資訊工程", Score = 85 },
                new Student { Id = 2, Name = "李小華", Age = 22, Department = "電機工程", Score = 92 },
                new Student { Id = 3, Name = "王大偉", Age = 21, Department = "資訊工程", Score = 78 },
                new Student { Id = 4, Name = "陳小美", Age = 20, Department = "企業管理", Score = 88 },
                new Student { Id = 5, Name = "林志明", Age = 23, Department = "電機工程", Score = 95 },
                new Student { Id = 6, Name = "黃小芳", Age = 21, Department = "資訊工程", Score = 68 },
                new Student { Id = 7, Name = "趙大明", Age = 22, Department = "企業管理", Score = 75 }
            };

            Console.WriteLine("原始資料:");
            students.ForEach(s => Console.WriteLine(s));

            // 1. Where - 篩選
            Console.WriteLine("\n--- Where: 篩選分數 >= 80 的學生 ---");
            var highScorers = students.Where(s => s.Score >= 80);
            foreach (var student in highScorers)
            {
                Console.WriteLine(student);
            }

            // 2. Select - 投影
            Console.WriteLine("\n--- Select: 只選取姓名和分數 ---");
            var nameScores = students.Select(s => new { s.Name, s.Score });
            foreach (var item in nameScores)
            {
                Console.WriteLine($"{item.Name}: {item.Score}");
            }

            // 3. OrderBy / OrderByDescending - 排序
            Console.WriteLine("\n--- OrderBy: 按分數排序 ---");
            var sortedByScore = students.OrderByDescending(s => s.Score);
            foreach (var student in sortedByScore)
            {
                Console.WriteLine(student);
            }

            // 4. First / FirstOrDefault
            Console.WriteLine("\n--- First: 第一個資訊工程的學生 ---");
            var firstCS = students.FirstOrDefault(s => s.Department == "資訊工程");
            Console.WriteLine(firstCS);

            // 5. GroupBy - 分組
            Console.WriteLine("\n--- GroupBy: 按系所分組 ---");
            var groupedByDept = students.GroupBy(s => s.Department);
            foreach (var group in groupedByDept)
            {
                Console.WriteLine($"\n{group.Key} ({group.Count()} 人):");
                foreach (var student in group)
                {
                    Console.WriteLine($"  {student}");
                }
            }

            // 6. Average / Sum / Max / Min
            Console.WriteLine("\n--- 統計函數 ---");
            Console.WriteLine($"平均分數: {students.Average(s => s.Score):F2}");
            Console.WriteLine($"總分: {students.Sum(s => s.Score)}");
            Console.WriteLine($"最高分: {students.Max(s => s.Score)}");
            Console.WriteLine($"最低分: {students.Min(s => s.Score)}");

            // 7. Count
            Console.WriteLine($"\n總學生數: {students.Count()}");
            Console.WriteLine($"及格人數 (>= 60): {students.Count(s => s.Score >= 60)}");
            Console.WriteLine($"資訊工程人數: {students.Count(s => s.Department == "資訊工程")}");

            // 8. Any / All
            Console.WriteLine("\n--- Any / All ---");
            Console.WriteLine($"有人滿分嗎? {students.Any(s => s.Score == 100)}");
            Console.WriteLine($"有人不及格嗎? {students.Any(s => s.Score < 60)}");
            Console.WriteLine($"所有人都及格嗎? {students.All(s => s.Score >= 60)}");

            // 9. Skip / Take - 分頁
            Console.WriteLine("\n--- Skip / Take: 分頁 (每頁 3 筆) ---");
            var page1 = students.Skip(0).Take(3);
            Console.WriteLine("第 1 頁:");
            foreach (var student in page1)
            {
                Console.WriteLine($"  {student}");
            }

            var page2 = students.Skip(3).Take(3);
            Console.WriteLine("\n第 2 頁:");
            foreach (var student in page2)
            {
                Console.WriteLine($"  {student}");
            }

            // 10. 複雜查詢 - 方法鏈接
            Console.WriteLine("\n--- 複雜查詢: 資訊工程系，分數 >= 70，按分數排序 ---");
            var complexQuery = students
                .Where(s => s.Department == "資訊工程")
                .Where(s => s.Score >= 70)
                .OrderByDescending(s => s.Score)
                .Select(s => new { s.Name, s.Score });

            foreach (var item in complexQuery)
            {
                Console.WriteLine($"{item.Name}: {item.Score}");
            }

            // 11. LINQ 查詢語法
            Console.WriteLine("\n--- LINQ 查詢語法 ---");
            var queryResult = from s in students
                              where s.Age >= 21
                              orderby s.Name
                              select s;

            Console.WriteLine("年齡 >= 21 的學生 (按姓名排序):");
            foreach (var student in queryResult)
            {
                Console.WriteLine($"  {student}");
            }

            // 12. Distinct - 去除重複
            Console.WriteLine("\n--- Distinct: 所有系所 ---");
            var departments = students.Select(s => s.Department).Distinct();
            foreach (var dept in departments)
            {
                Console.WriteLine($"  {dept}");
            }

            Console.ReadLine();
        }
    }
}
