using System;

namespace Day1_2_Basics
{
    /// <summary>
    /// 03_ControlFlow 練習題答案
    /// </summary>
    class Practice_03_ControlFlow_答案
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 流程控制 - 練習題答案 ===\n");

            // 練習 1：溫度轉換與評估
            Console.WriteLine("【練習 1：溫度轉換與評估】");
            Exercise1_TemperatureEvaluation();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 2：停車費計算
            Console.WriteLine("【練習 2：停車費計算】");
            Exercise2_ParkingFee();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 3：猜拳遊戲
            Console.WriteLine("【練習 3：猜拳遊戲】");
            Exercise3_RockPaperScissors();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 4：會員等級升級系統
            Console.WriteLine("【練習 4：會員等級升級系統】");
            Exercise4_MemberLevel();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 5：成績單系統
            Console.WriteLine("【練習 5：成績單系統】");
            Exercise5_ReportCard();

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadLine();
        }

        #region 練習 1：溫度轉換與評估
        static void Exercise1_TemperatureEvaluation()
        {
            double[] testTemps = { -5, 8, 18, 25, 35, 42 };

            foreach (double celsius in testTemps)
            {
                EvaluateTemperature(celsius);
                Console.WriteLine();
            }
        }

        static void EvaluateTemperature(double celsius)
        {
            double fahrenheit = celsius * 9 / 5 + 32;

            Console.WriteLine($"攝氏: {celsius}°C");
            Console.WriteLine($"華氏: {fahrenheit}°F");

            string status = celsius switch
            {
                < 0 => "結冰",
                >= 0 and < 10 => "寒冷",
                >= 10 and < 20 => "涼爽",
                >= 20 and < 30 => "舒適",
                >= 30 and < 40 => "炎熱",
                >= 40 => "極熱"
            };

            Console.WriteLine($"天氣狀況: {status}");
        }
        #endregion

        #region 練習 2：停車費計算
        static void Exercise2_ParkingFee()
        {
            Console.WriteLine("停車費規則:");
            Console.WriteLine("- 1小時內：50元");
            Console.WriteLine("- 1-3小時：每小時30元");
            Console.WriteLine("- 3小時以上：前3小時110元，之後每小時20元\n");

            int[] testHours = { 0, 1, 2, 3, 5, 8 };

            foreach (int hours in testHours)
            {
                int fee = CalculateParkingFee(hours);
                Console.WriteLine($"停車 {hours} 小時: {fee} 元");
            }
        }

        static int CalculateParkingFee(int hours)
        {
            if (hours <= 0)
                return 0;

            if (hours <= 1)
                return 50;

            if (hours <= 3)
                return 50 + (hours - 1) * 30;

            return 110 + (hours - 3) * 20;
        }
        #endregion

        #region 練習 3：猜拳遊戲
        static void Exercise3_RockPaperScissors()
        {
            // 測試案例
            RockPaperScissors("剪刀", "布");
            Console.WriteLine();
            RockPaperScissors("石頭", "石頭");
            Console.WriteLine();
            RockPaperScissors("布", "剪刀");
            Console.WriteLine();
            RockPaperScissors("石頭", "剪刀");
        }

        static void RockPaperScissors(string player1, string player2)
        {
            // 正規化輸入
            player1 = player1.ToLower();
            player2 = player2.ToLower();

            // 驗證輸入
            if (!IsValidChoice(player1) || !IsValidChoice(player2))
            {
                Console.WriteLine("無效的選擇！");
                return;
            }

            Console.WriteLine($"玩家1: {player1}");
            Console.WriteLine($"玩家2: {player2}");

            // 判斷結果
            if (player1 == player2)
            {
                Console.WriteLine("結果: 平手！");
                return;
            }

            string result = (player1, player2) switch
            {
                ("剪刀", "布") => "玩家1 獲勝！(剪刀剪破布)",
                ("石頭", "剪刀") => "玩家1 獲勝！(石頭砸碎剪刀)",
                ("布", "石頭") => "玩家1 獲勝！(布包住石頭)",
                _ => "玩家2 獲勝！"
            };

            Console.WriteLine($"結果: {result}");
        }

        static bool IsValidChoice(string choice)
        {
            return choice == "剪刀" || choice == "石頭" || choice == "布";
        }
        #endregion

        #region 練習 4：會員等級升級系統
        static void Exercise4_MemberLevel()
        {
            Console.WriteLine("會員等級規則:");
            Console.WriteLine("- Bronze: 消費 < 1000 或購買次數 < 5");
            Console.WriteLine("- Silver: 消費 1000-5000 且購買次數 >= 5");
            Console.WriteLine("- Gold: 消費 5000-10000 且購買次數 >= 10");
            Console.WriteLine("- Platinum: 消費 > 10000 且購買次數 >= 20\n");

            TestMemberLevel(500, 3);
            TestMemberLevel(3000, 8);
            TestMemberLevel(7000, 15);
            TestMemberLevel(15000, 25);
            TestMemberLevel(12000, 8);  // 消費高但次數不足
        }

        static void TestMemberLevel(double totalSpent, int purchaseCount)
        {
            string level = GetMemberLevel(totalSpent, purchaseCount);
            Console.WriteLine($"消費金額: ${totalSpent}, 購買次數: {purchaseCount} → {level}");
        }

        static string GetMemberLevel(double totalSpent, int purchaseCount)
        {
            if (totalSpent > 10000 && purchaseCount >= 20)
                return "Platinum ⭐⭐⭐⭐";

            if (totalSpent > 5000 && purchaseCount >= 10)
                return "Gold ⭐⭐⭐";

            if (totalSpent >= 1000 && purchaseCount >= 5)
                return "Silver ⭐⭐";

            return "Bronze ⭐";
        }
        #endregion

        #region 練習 5：成績單系統
        static void Exercise5_ReportCard()
        {
            // 測試案例 1：表現優異
            Console.WriteLine("測試案例 1:");
            GenerateReport(85, 90, 78);

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            // 測試案例 2：有科目不及格
            Console.WriteLine("測試案例 2:");
            GenerateReport(55, 62, 48);

            Console.WriteLine("\n" + new string('-', 50) + "\n");

            // 測試案例 3：全部滿分
            Console.WriteLine("測試案例 3:");
            GenerateReport(100, 100, 100);
        }

        static void GenerateReport(int math, int english, int science)
        {
            // 驗證分數
            if (!IsValidScore(math) || !IsValidScore(english) || !IsValidScore(science))
            {
                Console.WriteLine("❌ 分數必須在 0-100 之間");
                return;
            }

            double average = (math + english + science) / 3.0;

            Console.WriteLine("=== 成績單 ===");
            Console.WriteLine($"數學: {math} 分");
            Console.WriteLine($"英文: {english} 分");
            Console.WriteLine($"自然: {science} 分");
            Console.WriteLine($"平均: {average:F2} 分");

            // 判斷等級
            string grade = average switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _ => "F"
            };

            // 評語
            string comment = average switch
            {
                >= 90 => "表現優異！",
                >= 80 => "表現良好！",
                >= 70 => "表現普通",
                >= 60 => "剛好及格，需要加油",
                _ => "不及格，請努力！"
            };

            Console.WriteLine($"等級: {grade}");
            Console.WriteLine($"評語: {comment}");

            // 檢查是否有不及格科目
            if (math < 60 || english < 60 || science < 60)
            {
                Console.WriteLine("\n⚠️ 警告：有科目不及格");
                if (math < 60) Console.WriteLine("  - 數學需要補考");
                if (english < 60) Console.WriteLine("  - 英文需要補考");
                if (science < 60) Console.WriteLine("  - 自然需要補考");
            }
            else
            {
                Console.WriteLine("\n✓ 所有科目均及格！");
            }
        }

        static bool IsValidScore(int score)
        {
            return score >= 0 && score <= 100;
        }
        #endregion
    }
}
