using System;
using System.Collections.Generic;
using System.Linq;

namespace Day1_2_Basics
{
    /// <summary>
    /// 05_ArraysAndCollections 練習題答案
    /// </summary>
    class Practice_05_ArraysAndCollections_答案
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 陣列與集合 - 練習題答案 ===\n");

            // 練習 1：陣列操作
            Console.WriteLine("【練習 1：陣列操作 - 找出第二小的數字】");
            Exercise1_ArrayOperation();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 2：List 管理
            Console.WriteLine("【練習 2：List 管理 - 購物車系統】");
            Exercise2_ListManagement();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 3：Dictionary 應用
            Console.WriteLine("【練習 3：Dictionary 應用 - 成績管理系統】");
            Exercise3_DictionaryApplication();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 4：LINQ 查詢
            Console.WriteLine("【練習 4：LINQ 查詢 - 產品資料分析】");
            Exercise4_LINQQuery();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 5：二維陣列應用
            Console.WriteLine("【練習 5：二維陣列應用 - 井字遊戲】");
            Exercise5_TicTacToe();

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadLine();
        }

        #region 練習 1：陣列操作
        static void Exercise1_ArrayOperation()
        {
            int[] arr1 = { 5, 3, 8, 1, 9, 2 };
            int[] arr2 = { 10, 5, 20, 8, 15 };
            int[] arr3 = { 100, 99, 98, 97, 96 };

            TestSecondSmallest(arr1);
            TestSecondSmallest(arr2);
            TestSecondSmallest(arr3);
        }

        static void TestSecondSmallest(int[] numbers)
        {
            Console.WriteLine($"陣列: {string.Join(", ", numbers)}");
            int secondMin = FindSecondSmallest(numbers);
            Console.WriteLine($"第二小的數: {secondMin}\n");
        }

        static int FindSecondSmallest(int[] numbers)
        {
            if (numbers.Length < 2)
            {
                throw new ArgumentException("陣列至少要有 2 個元素");
            }

            int min = int.MaxValue;
            int secondMin = int.MaxValue;

            foreach (int num in numbers)
            {
                if (num < min)
                {
                    secondMin = min;
                    min = num;
                }
                else if (num < secondMin && num != min)
                {
                    secondMin = num;
                }
            }

            return secondMin;
        }
        #endregion

        #region 練習 2：List 管理
        static void Exercise2_ListManagement()
        {
            ShoppingCart cart = new ShoppingCart();
            cart.AddItem("蘋果");
            cart.AddItem("香蕉");
            cart.AddItem("橘子");
            cart.ShowCart();
            cart.RemoveItem("香蕉");
            cart.ShowCart();
            cart.AddItem("芒果");
            cart.ShowCart();
            cart.Clear();
            cart.ShowCart();
        }
        #endregion

        #region 練習 3：Dictionary 應用
        static void Exercise3_DictionaryApplication()
        {
            GradeManager gm = new GradeManager();
            
            // 張三的成績
            gm.AddGrade("張三", 85);
            gm.AddGrade("張三", 90);
            gm.AddGrade("張三", 78);
            
            // 李四的成績
            gm.AddGrade("李四", 92);
            gm.AddGrade("李四", 88);
            gm.AddGrade("李四", 95);
            
            // 顯示報表
            gm.ShowReport("張三");
            gm.ShowReport("李四");
            gm.ShowReport("王五");  // 不存在的學生
        }
        #endregion

        #region 練習 4：LINQ 查詢
        static void Exercise4_LINQQuery()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "筆電", Category = "電子", Price = 30000, Stock = 5 },
                new Product { Name = "手機", Category = "電子", Price = 15000, Stock = 10 },
                new Product { Name = "書桌", Category = "傢俱", Price = 5000, Stock = 3 },
                new Product { Name = "椅子", Category = "傢俱", Price = 2000, Stock = 8 },
                new Product { Name = "平板", Category = "電子", Price = 12000, Stock = 0 }
            };

            // 找出有庫存的電子產品
            Console.WriteLine("有庫存的電子產品（依價格由高到低）:");
            var inStockElectronics = products
                .Where(p => p.Category == "電子" && p.Stock > 0)
                .OrderByDescending(p => p.Price)
                .ToList();

            foreach (var product in inStockElectronics)
            {
                Console.WriteLine($"  {product.Name}: ${product.Price} (庫存: {product.Stock})");
            }

            // 計算電子產品平均價格
            var avgElectronicsPrice = products
                .Where(p => p.Category == "電子")
                .Average(p => p.Price);
            Console.WriteLine($"\n電子產品平均價格: ${avgElectronicsPrice:N0}");

            // 按類別分組
            Console.WriteLine("\n按類別分組:");
            var byCategory = products.GroupBy(p => p.Category);

            foreach (var group in byCategory)
            {
                Console.WriteLine($"\n{group.Key} 類:");
                foreach (var product in group)
                {
                    Console.WriteLine($"  {product.Name}: ${product.Price} (庫存: {product.Stock})");
                }
            }

            // 找出缺貨產品
            var outOfStock = products
                .Where(p => p.Stock == 0)
                .Select(p => p.Name)
                .ToList();

            Console.WriteLine($"\n⚠️ 缺貨產品: {string.Join(", ", outOfStock)}");
        }
        #endregion

        #region 練習 5：二維陣列應用
        static void Exercise5_TicTacToe()
        {
            TicTacToe game = new TicTacToe();
            
            Console.WriteLine("初始棋盤:");
            game.DisplayBoard();
            
            // 模擬遊戲過程
            Console.WriteLine("\n開始遊戲...\n");
            
            game.MakeMove(0, 0, 'X');
            game.DisplayBoard();
            
            game.MakeMove(1, 1, 'O');
            game.DisplayBoard();
            
            game.MakeMove(0, 1, 'X');
            game.DisplayBoard();
            
            game.MakeMove(2, 2, 'O');
            game.DisplayBoard();
            
            game.MakeMove(0, 2, 'X');
            game.DisplayBoard();
            
            if (game.CheckWin('X'))
            {
                Console.WriteLine("\n🎉 玩家 X 獲勝！");
            }
            else if (game.CheckWin('O'))
            {
                Console.WriteLine("\n🎉 玩家 O 獲勝！");
            }
            
            // 測試無效移動
            Console.WriteLine("\n測試無效移動:");
            game.MakeMove(0, 0, 'O');  // 已被佔用
            game.MakeMove(5, 5, 'O');  // 超出範圍
        }
        #endregion
    }

    #region 輔助類別

    /// <summary>
    /// 購物車系統
    /// </summary>
    class ShoppingCart
    {
        private List<string> items = new List<string>();

        public void AddItem(string item)
        {
            items.Add(item);
            Console.WriteLine($"✓ 已加入: {item}");
        }

        public void RemoveItem(string item)
        {
            if (items.Remove(item))
            {
                Console.WriteLine($"✓ 已移除: {item}");
            }
            else
            {
                Console.WriteLine($"✗ 找不到: {item}");
            }
        }

        public void ShowCart()
        {
            Console.WriteLine($"\n📦 購物車 ({items.Count} 件商品):");
            if (items.Count == 0)
            {
                Console.WriteLine("  (空的)");
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. {items[i]}");
                }
            }
        }

        public void Clear()
        {
            items.Clear();
            Console.WriteLine("✓ 購物車已清空");
        }
    }

    /// <summary>
    /// 成績管理系統
    /// </summary>
    class GradeManager
    {
        private Dictionary<string, List<int>> studentGrades =
            new Dictionary<string, List<int>>();

        public void AddGrade(string student, int grade)
        {
            if (!studentGrades.ContainsKey(student))
            {
                studentGrades[student] = new List<int>();
            }
            studentGrades[student].Add(grade);
            Console.WriteLine($"✓ {student} 新增成績: {grade}");
        }

        public double GetAverage(string student)
        {
            if (studentGrades.TryGetValue(student, out List<int> grades))
            {
                return grades.Average();
            }
            return 0;
        }

        public void ShowReport(string student)
        {
            if (studentGrades.TryGetValue(student, out List<int> grades))
            {
                Console.WriteLine($"\n📊 {student} 的成績報告:");
                Console.WriteLine($"所有成績: {string.Join(", ", grades)}");
                Console.WriteLine($"平均分數: {grades.Average():F2}");
                Console.WriteLine($"最高分數: {grades.Max()}");
                Console.WriteLine($"最低分數: {grades.Min()}");
                Console.WriteLine($"成績筆數: {grades.Count}");
            }
            else
            {
                Console.WriteLine($"\n✗ 找不到學生: {student}");
            }
        }
    }

    /// <summary>
    /// 產品類別
    /// </summary>
    class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    /// <summary>
    /// 井字遊戲
    /// </summary>
    class TicTacToe
    {
        private char[,] board = new char[3, 3];

        public TicTacToe()
        {
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[i, j] = '-';
                }
            }
        }

        public void DisplayBoard()
        {
            Console.WriteLine("\n  0 1 2");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{i} ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"{board[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        public bool MakeMove(int row, int col, char player)
        {
            if (row < 0 || row > 2 || col < 0 || col > 2)
            {
                Console.WriteLine("✗ 無效位置！");
                return false;
            }

            if (board[row, col] != '-')
            {
                Console.WriteLine("✗ 位置已被佔用！");
                return false;
            }

            board[row, col] = player;
            Console.WriteLine($"✓ 玩家 {player} 下在 ({row}, {col})");
            return true;
        }

        public bool CheckWin(char player)
        {
            // 檢查行
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == player &&
                    board[i, 1] == player &&
                    board[i, 2] == player)
                    return true;
            }

            // 檢查列
            for (int j = 0; j < 3; j++)
            {
                if (board[0, j] == player &&
                    board[1, j] == player &&
                    board[2, j] == player)
                    return true;
            }

            // 檢查對角線
            if (board[0, 0] == player &&
                board[1, 1] == player &&
                board[2, 2] == player)
                return true;

            if (board[0, 2] == player &&
                board[1, 1] == player &&
                board[2, 0] == player)
                return true;

            return false;
        }
    }

    #endregion
}
