using System;

namespace Day1_2_Basics
{
    // 練習 2: 成績評等系統
    class GradeSystem
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 成績評等系統 ===\n");

            Console.Write("請輸入學生人數: ");
            int studentCount = int.Parse(Console.ReadLine());

            string[] names = new string[studentCount];
            int[] scores = new int[studentCount];

            // 輸入學生資料
            for (int i = 0; i < studentCount; i++)
            {
                Console.Write($"\n請輸入第 {i + 1} 位學生姓名: ");
                names[i] = Console.ReadLine();

                Console.Write($"請輸入 {names[i]} 的分數 (0-100): ");
                scores[i] = int.Parse(Console.ReadLine());

                // 驗證分數範圍
                while (scores[i] < 0 || scores[i] > 100)
                {
                    Console.Write("分數必須在 0-100 之間，請重新輸入: ");
                    scores[i] = int.Parse(Console.ReadLine());
                }
            }

            // 顯示成績表
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("成績報表");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"{"姓名",-10} {"分數",5} {"等級",5} {"評語",-10}");
            Console.WriteLine(new string('-', 50));

            int totalScore = 0;
            int passCount = 0;

            for (int i = 0; i < studentCount; i++)
            {
                string grade = GetGrade(scores[i]);
                string comment = GetComment(scores[i]);

                Console.WriteLine($"{names[i],-10} {scores[i],5} {grade,5} {comment,-10}");

                totalScore += scores[i];
                if (scores[i] >= 60) passCount++;
            }

            Console.WriteLine(new string('=', 50));

            // 統計資訊
            double average = (double)totalScore / studentCount;
            double passRate = (double)passCount / studentCount * 100;

            Console.WriteLine($"\n統計資訊:");
            Console.WriteLine($"總分: {totalScore}");
            Console.WriteLine($"平均分數: {average:F2}");
            Console.WriteLine($"及格人數: {passCount} / {studentCount}");
            Console.WriteLine($"及格率: {passRate:F2}%");
            Console.WriteLine($"最高分: {GetMaxScore(scores)}");
            Console.WriteLine($"最低分: {GetMinScore(scores)}");

            Console.ReadLine();
        }

        static string GetGrade(int score)
        {
            if (score >= 90) return "A";
            else if (score >= 80) return "B";
            else if (score >= 70) return "C";
            else if (score >= 60) return "D";
            else return "F";
        }

        static string GetComment(int score)
        {
            return score switch
            {
                >= 90 => "優秀",
                >= 80 => "良好",
                >= 70 => "普通",
                >= 60 => "及格",
                _ => "不及格"
            };
        }

        static int GetMaxScore(int[] scores)
        {
            int max = scores[0];
            foreach (int score in scores)
            {
                if (score > max) max = score;
            }
            return max;
        }

        static int GetMinScore(int[] scores)
        {
            int min = scores[0];
            foreach (int score in scores)
            {
                if (score < min) min = score;
            }
            return min;
        }
    }
}
