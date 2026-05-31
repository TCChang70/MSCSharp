using System;
using System.IO;

namespace Day5_6_Advanced
{
    class ExceptionHandling
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 例外處理 (Exception Handling) ===\n");

            // 1. 基本 try-catch
            Console.WriteLine("--- 基本 try-catch ---");
            try
            {
                int[] numbers = { 1, 2, 3 };
                Console.WriteLine(numbers[5]); // 索引超出範圍
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}");
            }

            // 2. 多重 catch
            Console.WriteLine("\n--- 多重 catch ---");
            try
            {
                Console.Write("請輸入一個數字: ");
                string input = Console.ReadLine();
                int number = int.Parse(input);
                int result = 100 / number;
                Console.WriteLine($"100 / {number} = {result}");
            }
            catch (FormatException)
            {
                Console.WriteLine("錯誤: 輸入格式不正確");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("錯誤: 不能除以零");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"未預期的錯誤: {ex.Message}");
            }

            // 3. try-catch-finally
            Console.WriteLine("\n--- try-catch-finally ---");
            FileStream file = null;
            try
            {
                file = new FileStream("test.txt", FileMode.Open);
                Console.WriteLine("檔案開啟成功");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("檔案不存在");
            }
            finally
            {
                // 無論是否發生例外都會執行
                if (file != null)
                {
                    file.Close();
                    Console.WriteLine("檔案已關閉");
                }
                Console.WriteLine("finally 區塊執行");
            }

            // 4. 拋出例外
            Console.WriteLine("\n--- 拋出例外 ---");
            try
            {
                CheckAge(15);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"驗證失敗: {ex.Message}");
            }

            // 5. 自訂例外
            Console.WriteLine("\n--- 自訂例外 ---");
            try
            {
                BankAccount account = new BankAccount(1000);
                account.Withdraw(1500);
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine($"交易失敗: {ex.Message}");
                Console.WriteLine($"目前餘額: ${ex.CurrentBalance}");
                Console.WriteLine($"嘗試提款: ${ex.AttemptedAmount}");
            }

            // 6. using 語句 (自動資源管理)
            Console.WriteLine("\n--- using 語句 ---");
            try
            {
                using (StreamWriter writer = new StreamWriter("log.txt"))
                {
                    writer.WriteLine($"日誌時間: {DateTime.Now}");
                    writer.WriteLine("程式執行正常");
                    Console.WriteLine("日誌寫入成功");
                }
                // writer 會自動關閉和釋放
            }
            catch (Exception ex)
            {
                Console.WriteLine($"日誌寫入失敗: {ex.Message}");
            }

            // 7. 例外過濾器 (C# 6.0+)
            Console.WriteLine("\n--- 例外過濾器 ---");
            try
            {
                int value = -5;
                if (value < 0)
                    throw new ArgumentException("值不能為負數", nameof(value));
            }
            catch (ArgumentException ex) when (ex.ParamName == "value")
            {
                Console.WriteLine($"參數錯誤: {ex.Message}");
            }

            Console.ReadLine();
        }

        // 拋出例外的方法
        static void CheckAge(int age)
        {
            if (age < 18)
            {
                throw new ArgumentException("年齡必須大於或等於 18 歲");
            }
            Console.WriteLine("年齡驗證通過");
        }
    }

    // 自訂例外類別
    class InsufficientFundsException : Exception
    {
        public decimal CurrentBalance { get; }
        public decimal AttemptedAmount { get; }

        public InsufficientFundsException(decimal balance, decimal amount)
            : base($"餘額不足。餘額: ${balance}，嘗試提款: ${amount}")
        {
            CurrentBalance = balance;
            AttemptedAmount = amount;
        }
    }

    // 使用自訂例外的類別
    class BankAccount
    {
        private decimal balance;

        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                throw new InsufficientFundsException(balance, amount);
            }
            balance -= amount;
            Console.WriteLine($"提款成功: ${amount}");
        }
    }
}
