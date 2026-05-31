using System;
using System.Collections.Generic;

namespace Day3_4_OOP
{
    // 練習：銀行帳戶管理系統

    // 基底帳戶類別
    abstract class Account
    {
        public string AccountNumber { get; }
        public string AccountHolder { get; set; }
        protected decimal balance;

        public decimal Balance
        {
            get { return balance; }
        }

        public Account(string accountNumber, string accountHolder, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            balance = initialBalance >= 0 ? initialBalance : 0;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"[{AccountNumber}] 存款 ${amount:N2} 成功");
            }
        }

        public abstract bool Withdraw(decimal amount);

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"\n帳戶類型: {GetType().Name}");
            Console.WriteLine($"帳號: {AccountNumber}");
            Console.WriteLine($"戶名: {AccountHolder}");
            Console.WriteLine($"餘額: ${balance:N2}");
        }
    }

    // 活期帳戶
    class SavingsAccount : Account
    {
        public decimal InterestRate { get; set; }

        public SavingsAccount(string accountNumber, string accountHolder, decimal initialBalance)
            : base(accountNumber, accountHolder, initialBalance)
        {
            InterestRate = 0.015m; // 1.5% 利率
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("提款金額必須大於零");
                return false;
            }

            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"[{AccountNumber}] 提款 ${amount:N2} 成功");
                return true;
            }

            Console.WriteLine($"[{AccountNumber}] 餘額不足！");
            return false;
        }

        public void ApplyInterest()
        {
            decimal interest = balance * InterestRate;
            balance += interest;
            Console.WriteLine($"[{AccountNumber}] 利息 ${interest:N2} 已入帳");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"利率: {InterestRate * 100}%");
        }
    }

    // 支票帳戶（可透支）
    class CheckingAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CheckingAccount(string accountNumber, string accountHolder, decimal initialBalance)
            : base(accountNumber, accountHolder, initialBalance)
        {
            OverdraftLimit = 5000; // 透支額度
        }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("提款金額必須大於零");
                return false;
            }

            if (balance + OverdraftLimit >= amount)
            {
                balance -= amount;
                Console.WriteLine($"[{AccountNumber}] 提款 ${amount:N2} 成功");
                
                if (balance < 0)
                    Console.WriteLine($"警告：已透支 ${Math.Abs(balance):N2}");
                
                return true;
            }

            Console.WriteLine($"[{AccountNumber}] 超過透支額度！");
            return false;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"透支額度: ${OverdraftLimit:N2}");
            Console.WriteLine($"可用餘額: ${balance + OverdraftLimit:N2}");
        }
    }

    // 銀行類別
    class Bank
    {
        private List<Account> accounts = new List<Account>();

        public void AddAccount(Account account)
        {
            accounts.Add(account);
            Console.WriteLine($"成功開立帳戶: {account.AccountNumber}");
        }

        public Account FindAccount(string accountNumber)
        {
            foreach (Account account in accounts)
            {
                if (account.AccountNumber == accountNumber)
                    return account;
            }
            return null;
        }

        public void DisplayAllAccounts()
        {
            Console.WriteLine("\n========== 所有帳戶資訊 ==========");
            foreach (Account account in accounts)
            {
                account.DisplayInfo();
            }
            Console.WriteLine("==================================\n");
        }

        public void Transfer(string fromAccount, string toAccount, decimal amount)
        {
            Account from = FindAccount(fromAccount);
            Account to = FindAccount(toAccount);

            if (from == null || to == null)
            {
                Console.WriteLine("帳戶不存在！");
                return;
            }

            if (from.Withdraw(amount))
            {
                to.Deposit(amount);
                Console.WriteLine($"轉帳成功：{fromAccount} -> {toAccount} ${amount:N2}\n");
            }
        }
    }

    class Practice_BankSystem
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 銀行帳戶管理系統 ===\n");

            Bank bank = new Bank();

            // 開立帳戶
            SavingsAccount savings1 = new SavingsAccount("SAV001", "張三", 50000);
            SavingsAccount savings2 = new SavingsAccount("SAV002", "李四", 30000);
            CheckingAccount checking1 = new CheckingAccount("CHK001", "王五", 20000);

            bank.AddAccount(savings1);
            bank.AddAccount(savings2);
            bank.AddAccount(checking1);

            // 顯示所有帳戶
            bank.DisplayAllAccounts();

            // 存款測試
            Console.WriteLine("--- 存款操作 ---");
            savings1.Deposit(10000);
            checking1.Deposit(5000);
            Console.WriteLine();

            // 提款測試
            Console.WriteLine("--- 提款操作 ---");
            savings1.Withdraw(15000);
            checking1.Withdraw(30000); // 測試透支
            Console.WriteLine();

            // 轉帳測試
            Console.WriteLine("--- 轉帳操作 ---");
            bank.Transfer("SAV001", "SAV002", 10000);

            // 利息計算
            Console.WriteLine("--- 利息計算 ---");
            savings1.ApplyInterest();
            savings2.ApplyInterest();
            Console.WriteLine();

            // 最終狀態
            bank.DisplayAllAccounts();

            Console.ReadLine();
        }
    }
}
