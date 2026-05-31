using System;

namespace Day1_2_Basics
{
    /// <summary>
    /// 02_Operators 練習題答案
    /// </summary>
    class Practice_02_Operators_答案
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 運算子 - 練習題答案 ===\n");

            // 練習 1：基本運算
            Console.WriteLine("【練習 1：基本運算】");
            Exercise1_BasicOperations();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 2：邏輯判斷
            Console.WriteLine("【練習 2：邏輯判斷】");
            Exercise2_LogicJudgment();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 3：成績等級
            Console.WriteLine("【練習 3：成績等級】");
            Exercise3_GradeLevel();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 4：BMI 計算機
            Console.WriteLine("【練習 4：BMI 計算機】");
            Exercise4_BMICalculator();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 5：折扣計算
            Console.WriteLine("【練習 5：折扣計算】");
            Exercise5_DiscountCalculation();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 6：判斷閏年
            Console.WriteLine("【練習 6：判斷閏年】");
            Exercise6_LeapYear();

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadLine();
        }

        /// <summary>
        /// 練習 1：基本運算
        /// 計算以下運算式的結果
        /// </summary>
        static void Exercise1_BasicOperations()
        {
            int a = 10, b = 3;

            int result1 = a + b * 2;        // 16 (3*2=6, 10+6=16)
            Console.WriteLine($"a + b * 2 = {a} + {b} * 2 = {result1}");

            int result2 = (a + b) * 2;      // 26 ((10+3)*2=26)
            Console.WriteLine($"(a + b) * 2 = ({a} + {b}) * 2 = {result2}");

            int result3 = a % b + 1;        // 2 (10%3=1, 1+1=2)
            Console.WriteLine($"a % b + 1 = {a} % {b} + 1 = {result3}");

            // 重置變數用於第 4 題
            a = 10; b = 3;
            int result4 = ++a + b--;        // 14 (a變11, b先用3後變2, 11+3=14)
            Console.WriteLine($"++a + b-- = {result4}");
            Console.WriteLine($"運算後 a={a}, b={b}");
        }

        /// <summary>
        /// 練習 2：邏輯判斷
        /// 判斷一個人是否可以看 R 級電影（18 歲以上或有家長陪同）
        /// </summary>
        static void Exercise2_LogicJudgment()
        {
            // 測試案例
            TestCanWatchRatedMovie(20, false);
            TestCanWatchRatedMovie(15, true);
            TestCanWatchRatedMovie(15, false);
            TestCanWatchRatedMovie(18, false);
        }

        static bool CanWatchRatedMovie(int age, bool hasParentConsent)
        {
            return age >= 18 || hasParentConsent;
        }

        static void TestCanWatchRatedMovie(int age, bool hasParent)
        {
            bool canWatch = CanWatchRatedMovie(age, hasParent);
            string parentText = hasParent ? "有家長陪同" : "無家長陪同";
            string result = canWatch ? "✓ 可以觀看" : "✗ 不可觀看";
            Console.WriteLine($"年齡 {age} 歲, {parentText} → {result}");
        }

        /// <summary>
        /// 練習 3：成績等級
        /// 使用三元運算子或 if-else 將分數轉換為等級
        /// </summary>
        static void Exercise3_GradeLevel()
        {
            // 使用三元運算子
            Console.WriteLine("方法一：使用三元運算子");
            Console.WriteLine($"分數 85 → {GetGrade(85)}");
            Console.WriteLine($"分數 72 → {GetGrade(72)}");
            Console.WriteLine($"分數 55 → {GetGrade(55)}");
            Console.WriteLine($"分數 95 → {GetGrade(95)}");

            Console.WriteLine("\n方法二：使用 if-else");
            Console.WriteLine($"分數 85 → {GetGrade2(85)}");
            Console.WriteLine($"分數 72 → {GetGrade2(72)}");
            Console.WriteLine($"分數 55 → {GetGrade2(55)}");
        }

        static string GetGrade(int score)
        {
            return score >= 90 ? "A" :
                   score >= 80 ? "B" :
                   score >= 70 ? "C" :
                   score >= 60 ? "D" : "F";
        }

        static string GetGrade2(int score)
        {
            if (score >= 90) return "A";
            if (score >= 80) return "B";
            if (score >= 70) return "C";
            if (score >= 60) return "D";
            return "F";
        }

        /// <summary>
        /// 練習 4：BMI 計算機
        /// 建立一個 BMI 計算程式，並判斷體重狀態
        /// </summary>
        static void Exercise4_BMICalculator()
        {
            // 測試不同的體重和身高
            CalculateBMI(70, 1.75);
            Console.WriteLine();
            CalculateBMI(50, 1.60);
            Console.WriteLine();
            CalculateBMI(90, 1.75);
        }

        static void CalculateBMI(double weight, double height)
        {
            // BMI = 體重(kg) / 身高(m)^2
            double bmi = weight / (height * height);

            string status;
            if (bmi < 18.5)
                status = "體重過輕";
            else if (bmi < 24)
                status = "正常範圍";
            else if (bmi < 27)
                status = "過重";
            else
                status = "肥胖";

            Console.WriteLine($"體重: {weight} kg, 身高: {height} m");
            Console.WriteLine($"BMI: {bmi:F2}");
            Console.WriteLine($"狀態: {status}");
        }

        /// <summary>
        /// 練習 5：折扣計算
        /// 商品原價 1000 元，根據會員等級給予折扣
        /// </summary>
        static void Exercise5_DiscountCalculation()
        {
            double originalPrice = 1000;

            Console.WriteLine($"原價: ${originalPrice}");
            Console.WriteLine($"VIP 會員: ${CalculatePrice(originalPrice, "VIP")}");
            Console.WriteLine($"一般會員: ${CalculatePrice(originalPrice, "Member")}");
            Console.WriteLine($"非會員: ${CalculatePrice(originalPrice, "Guest")}");

            Console.WriteLine("\n使用 switch 表達式版本:");
            Console.WriteLine($"VIP 會員: ${CalculatePrice2(originalPrice, "VIP")}");
            Console.WriteLine($"一般會員: ${CalculatePrice2(originalPrice, "Member")}");
            Console.WriteLine($"非會員: ${CalculatePrice2(originalPrice, "Guest")}");
        }

        static double CalculatePrice(double originalPrice, string memberType)
        {
            return originalPrice * (memberType == "VIP" ? 0.8 :
                                   memberType == "Member" ? 0.9 : 1.0);
        }

        static double CalculatePrice2(double originalPrice, string memberType)
        {
            double discount = memberType switch
            {
                "VIP" => 0.8,
                "Member" => 0.9,
                _ => 1.0
            };

            return originalPrice * discount;
        }

        /// <summary>
        /// 練習 6：判斷閏年
        /// 判斷某一年是否為閏年
        /// </summary>
        static void Exercise6_LeapYear()
        {
            // 測試案例
            int[] testYears = { 2024, 2100, 2000, 2023, 1900, 2400 };

            foreach (int year in testYears)
            {
                bool isLeap = IsLeapYear(year);
                string result = isLeap ? "✓ 閏年" : "✗ 平年";
                Console.WriteLine($"{year}: {result}");
            }
        }

        static bool IsLeapYear(int year)
        {
            // 能被 4 整除但不能被 100 整除，或能被 400 整除
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
    }
}
