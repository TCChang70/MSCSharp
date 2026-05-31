using System;

namespace Day1_2_Basics
{
    class VariablesAndDataTypes
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 變數與資料型別 ===\n");

            // 1. 整數型別
            int age = 25;
            long population = 7800000000L;
            short smallNumber = 100;
            
            Console.WriteLine($"整數 (int): {age}");
            Console.WriteLine($"長整數 (long): {population}");
            Console.WriteLine($"短整數 (short): {smallNumber}\n");

            // 2. 浮點數型別
            float price = 19.99f;
            double pi = 3.14159265359;
            decimal money = 1000.50m;
            
            Console.WriteLine($"浮點數 (float): {price}");
            Console.WriteLine($"雙精度 (double): {pi}");
            Console.WriteLine($"高精度 (decimal): {money}\n");

            // 3. 字元與字串
            char grade = 'A';
            string name = "張小明";
            
            Console.WriteLine($"字元 (char): {grade}");
            Console.WriteLine($"字串 (string): {name}\n");

            // 4. 布林值
            bool isStudent = true;
            bool hasLicense = false;
            
            Console.WriteLine($"布林值 (bool): 是學生? {isStudent}");
            Console.WriteLine($"布林值 (bool): 有駕照? {hasLicense}\n");

            // 5. var 關鍵字 (型別推斷)
            var autoInt = 100;        // 推斷為 int
            var autoString = "Hello"; // 推斷為 string
            var autoDouble = 3.14;    // 推斷為 double
            
            Console.WriteLine($"自動推斷型別 (var): {autoInt.GetType()}");
            Console.WriteLine($"自動推斷型別 (var): {autoString.GetType()}");
            Console.WriteLine($"自動推斷型別 (var): {autoDouble.GetType()}\n");

            // 6. 常數
            const double TAX_RATE = 0.05;
            Console.WriteLine($"常數 (const): 稅率 = {TAX_RATE}");

            // 7. 型別轉換
            int num1 = 10;
            double num2 = num1;  // 隱式轉換
            Console.WriteLine($"\n隱式轉換: int {num1} -> double {num2}");

            double num3 = 9.8;
            int num4 = (int)num3;  // 明示轉換
            Console.WriteLine($"明示轉換: double {num3} -> int {num4}");

            string numStr = "123";
            int parsedNum = int.Parse(numStr);
            Console.WriteLine($"字串轉數字: \"{numStr}\" -> {parsedNum}");

            Console.ReadLine();
        }
    }
}
