using System;

namespace Day3_4_OOP
{
    // 封裝示範
    class BankAccount
    {
        // 私有欄位 - 外部無法直接存取
        private string accountNumber;
        private string accountHolder;
        private decimal balance;

        // 公開屬性 - 提供受控制的存取
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public string AccountHolder
        {
            get { return accountHolder; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    accountHolder = value;
            }
        }

        public decimal Balance
        {
            get { return balance; }
            private set { balance = value; }  // 只有內部可以設定餘額
        }

        // 建構子
        public BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
        {
            this.accountNumber = accountNumber;
            this.accountHolder = accountHolder;
            this.balance = initialBalance >= 0 ? initialBalance : 0;
        }

        // 公開方法 - 提供安全的操作
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"存款成功！存入 ${amount:N2}，目前餘額: ${balance:N2}");
            }
            else
            {
                Console.WriteLine("存款金額必須大於零");
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("提款金額必須大於零");
                return false;
            }

            if (amount > balance)
            {
                Console.WriteLine($"餘額不足！目前餘額: ${balance:N2}");
                return false;
            }

            balance -= amount;
            Console.WriteLine($"提款成功！提出 ${amount:N2}，目前餘額: ${balance:N2}");
            return true;
        }

        public void Transfer(BankAccount targetAccount, decimal amount)
        {
            if (this.Withdraw(amount))
            {
                targetAccount.Deposit(amount);
                Console.WriteLine($"轉帳成功！從 {this.AccountHolder} 轉給 {targetAccount.AccountHolder} ${amount:N2}");
            }
        }

        public void DisplayAccountInfo()
        {
            Console.WriteLine($"\n帳戶資訊:");
            Console.WriteLine($"帳號: {accountNumber}");
            Console.WriteLine($"戶名: {accountHolder}");
            Console.WriteLine($"餘額: ${balance:N2}\n");
        }
    }

    class Encapsulation
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 封裝 (Encapsulation) ===\n");

            // 建立銀行帳戶
            BankAccount account1 = new BankAccount("1001", "張三", 10000);
            BankAccount account2 = new BankAccount("1002", "李四", 5000);

            // 顯示帳戶資訊
            account1.DisplayAccountInfo();
            account2.DisplayAccountInfo();

            // 存款操作
            Console.WriteLine("--- 存款操作 ---");
            account1.Deposit(2000);
            account1.Deposit(-500);  // 無效操作

            // 提款操作
            Console.WriteLine("\n--- 提款操作 ---");
            account1.Withdraw(3000);
            account1.Withdraw(15000);  // 餘額不足

            // 轉帳操作
            Console.WriteLine("\n--- 轉帳操作 ---");
            account1.Transfer(account2, 2000);

            // 最終餘額
            Console.WriteLine("\n--- 最終帳戶狀態 ---");
            account1.DisplayAccountInfo();
            account2.DisplayAccountInfo();

            // 無法直接修改 balance (因為是 private)
            // account1.balance = 1000000;  // 編譯錯誤

            // 只能透過公開方法操作
            Console.WriteLine($"帳戶 {account1.AccountNumber} 的戶名是 {account1.AccountHolder}");
            Console.WriteLine($"目前餘額: ${account1.Balance:N2}");

            Console.ReadLine();
        }
    }
}
