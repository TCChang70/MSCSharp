using System;

namespace Day1_2_Basics
{
    /// <summary>
    /// 01_VariablesAndDataTypes 練習題答案
    /// </summary>
    class Practice_01_VariablesAndDataTypes_答案
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 變數與資料型別 - 練習題答案 ===\n");

            // 練習 1：基本宣告
            Console.WriteLine("【練習 1：基本宣告】");
            Exercise1_BasicDeclaration();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 2：型別轉換
            Console.WriteLine("【練習 2：型別轉換】");
            Exercise2_TypeConversion();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 3：計算程式
            Console.WriteLine("【練習 3：計算程式】");
            Exercise3_Calculation();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 4：var 關鍵字
            Console.WriteLine("【練習 4：var 關鍵字】");
            Exercise4_VarKeyword();

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadLine();
        }

        /// <summary>
        /// 練習 1：基本宣告
        /// 宣告以下變數並賦予適當的值：
        /// 1. 學生姓名（字串）
        /// 2. 學生年齡（整數）
        /// 3. 學生成績（小數）
        /// 4. 是否及格（布林值）
        /// </summary>
        static void Exercise1_BasicDeclaration()
        {
            string studentName = "王小華";
            int studentAge = 18;
            double score = 85.5;
            bool isPassed = true;

            Console.WriteLine($"學生姓名: {studentName}");
            Console.WriteLine($"學生年齡: {studentAge}");
            Console.WriteLine($"學生成績: {score}");
            Console.WriteLine($"是否及格: {isPassed}");
        }

        /// <summary>
        /// 練習 2：型別轉換
        /// 完成以下轉換：
        /// 1. 將字串 "456" 轉換為整數
        /// 2. 將整數 100 轉換為浮點數
        /// 3. 將浮點數 7.9 轉換為整數
        /// </summary>
        static void Exercise2_TypeConversion()
        {
            // 1. 字串轉整數
            string str = "456";
            int num1 = int.Parse(str);
            Console.WriteLine($"字串 \"{str}\" 轉換為整數: {num1}");

            // 2. 整數轉浮點數
            int num2 = 100;
            double num3 = num2;  // 隱式轉換
            Console.WriteLine($"整數 {num2} 轉換為浮點數: {num3}");

            // 3. 浮點數轉整數
            double num4 = 7.9;
            int num5 = (int)num4;  // 明示轉換，結果為 7
            Console.WriteLine($"浮點數 {num4} 轉換為整數: {num5} (小數部分被截掉)");
        }

        /// <summary>
        /// 練習 3：計算程式
        /// 撰寫一個程式計算商品總價：
        /// - 商品單價：99.5 元
        /// - 數量：3 個
        /// - 稅率：5%
        /// - 計算並輸出總價
        /// </summary>
        static void Exercise3_Calculation()
        {
            decimal unitPrice = 99.5m;
            int quantity = 3;
            const decimal TAX_RATE = 0.05m;

            decimal subtotal = unitPrice * quantity;
            decimal tax = subtotal * TAX_RATE;
            decimal total = subtotal + tax;

            Console.WriteLine($"商品單價: {unitPrice} 元");
            Console.WriteLine($"購買數量: {quantity} 個");
            Console.WriteLine($"稅率: {TAX_RATE * 100}%");
            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"小計: {subtotal} 元");
            Console.WriteLine($"稅金: {tax} 元");
            Console.WriteLine($"總計: {total} 元");
        }

        /// <summary>
        /// 練習 4：var 關鍵字
        /// 使用 var 宣告以下變數，並用 .GetType() 檢查型別：
        /// 1. 數字 42
        /// 2. 文字 "Hello C#"
        /// 3. 小數 3.14159
        /// </summary>
        static void Exercise4_VarKeyword()
        {
            var num = 42;
            var text = "Hello C#";
            var pi = 3.14159;

            Console.WriteLine($"num = {num}");
            Console.WriteLine($"num 的型別: {num.GetType()}");

            Console.WriteLine($"\ntext = \"{text}\"");
            Console.WriteLine($"text 的型別: {text.GetType()}");

            Console.WriteLine($"\npi = {pi}");
            Console.WriteLine($"pi 的型別: {pi.GetType()}");

            // 額外說明
            Console.WriteLine("\n--- 型別說明 ---");
            Console.WriteLine("System.Int32 = int (32位元整數)");
            Console.WriteLine("System.String = string (字串)");
            Console.WriteLine("System.Double = double (64位元浮點數)");
        }
    }
}
