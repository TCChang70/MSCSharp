using System;

namespace Day1_2_Basics
{
    /// <summary>
    /// 04_Loops 練習題答案
    /// </summary>
    class Practice_04_Loops_答案
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 迴圈 - 練習題答案 ===\n");

            // 練習 1：FizzBuzz
            Console.WriteLine("【練習 1：FizzBuzz】");
            Exercise1_FizzBuzz();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 2：質數判斷
            Console.WriteLine("【練習 2：質數判斷】");
            Exercise2_PrimeNumber();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 3：反轉字串
            Console.WriteLine("【練習 3：反轉字串】");
            Exercise3_ReverseString();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 4：計算平均分
            Console.WriteLine("【練習 4：計算平均分】");
            Exercise4_CalculateAverage();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 5：印出菱形
            Console.WriteLine("【練習 5：印出菱形】");
            Exercise5_PrintDiamond();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 6：找出第二大的數
            Console.WriteLine("【練習 6：找出第二大的數】");
            Exercise6_SecondLargest();

            Console.WriteLine("\n" + new string('=', 50) + "\n");

            // 練習 7：字串中的單字計數
            Console.WriteLine("【練習 7：字串中的單字計數】");
            Exercise7_CountWords();

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadLine();
        }

        #region 練習 1：FizzBuzz
        static void Exercise1_FizzBuzz()
        {
            Console.WriteLine("印出 1 到 100，但:");
            Console.WriteLine("- 3 的倍數印 \"Fizz\"");
            Console.WriteLine("- 5 的倍數印 \"Buzz\"");
            Console.WriteLine("- 15 的倍數印 \"FizzBuzz\"\n");

            for (int i = 1; i <= 100; i++)
            {
                if (i % 15 == 0)
                {
                    Console.Write("FizzBuzz ");
                }
                else if (i % 3 == 0)
                {
                    Console.Write("Fizz ");
                }
                else if (i % 5 == 0)
                {
                    Console.Write("Buzz ");
                }
                else
                {
                    Console.Write($"{i} ");
                }

                // 每 10 個換行
                if (i % 10 == 0)
                    Console.WriteLine();
            }
        }
        #endregion

        #region 練習 2：質數判斷
        static void Exercise2_PrimeNumber()
        {
            int[] testNumbers = { 2, 17, 20, 29, 100, 97 };

            foreach (int num in testNumbers)
            {
                bool isPrime = IsPrime(num);
                string result = isPrime ? "✓ 質數" : "✗ 非質數";
                Console.WriteLine($"{num,3}: {result}");
            }
        }

        static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }
        #endregion

        #region 練習 3：反轉字串
        static void Exercise3_ReverseString()
        {
            string[] testStrings = { "Hello", "12345", "C# Programming", "測試中文" };

            foreach (string str in testStrings)
            {
                string reversed = ReverseString(str);
                Console.WriteLine($"原字串: \"{str}\" → 反轉後: \"{reversed}\"");
            }
        }

        static string ReverseString(string str)
        {
            char[] chars = str.ToCharArray();

            for (int i = 0; i < chars.Length / 2; i++)
            {
                char temp = chars[i];
                chars[i] = chars[chars.Length - 1 - i];
                chars[chars.Length - 1 - i] = temp;
            }

            return new string(chars);
        }
        #endregion

        #region 練習 4：計算平均分
        static void Exercise4_CalculateAverage()
        {
            Console.WriteLine("計算陣列中所有數字的平均值，忽略負數\n");

            int[] scores = { 85, 90, -1, 78, 92, -1, 88 };

            Console.WriteLine($"分數陣列: {string.Join(", ", scores)}");
            Console.WriteLine("(-1 表示缺考或無效分數，將被忽略)\n");

            double avg = CalculateAverage(scores);
            Console.WriteLine($"有效分數平均: {avg:F2}");
        }

        static double CalculateAverage(int[] numbers)
        {
            int sum = 0;
            int count = 0;

            foreach (int num in numbers)
            {
                if (num >= 0)
                {
                    sum += num;
                    count++;
                }
            }

            return count > 0 ? (double)sum / count : 0;
        }
        #endregion

        #region 練習 5：印出菱形
        static void Exercise5_PrintDiamond()
        {
            Console.WriteLine("印出大小為 5 的菱形:\n");
            PrintDiamond(5);

            Console.WriteLine("\n印出大小為 7 的菱形:\n");
            PrintDiamond(7);
        }

        static void PrintDiamond(int size)
        {
            // 上半部（含中間）
            for (int i = 1; i <= size; i++)
            {
                // 印空格
                for (int j = 1; j <= size - i; j++)
                {
                    Console.Write(" ");
                }
                // 印星號
                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            // 下半部
            for (int i = size - 1; i >= 1; i--)
            {
                // 印空格
                for (int j = 1; j <= size - i; j++)
                {
                    Console.Write(" ");
                }
                // 印星號
                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
        #endregion

        #region 練習 6：找出第二大的數
        static void Exercise6_SecondLargest()
        {
            int[] arr1 = { 3, 7, 2, 9, 1, 5, 8 };
            int[] arr2 = { 10, 5, 20, 8, 15 };
            int[] arr3 = { 100, 99, 98, 97, 96 };

            TestSecondLargest(arr1);
            TestSecondLargest(arr2);
            TestSecondLargest(arr3);
        }

        static void TestSecondLargest(int[] numbers)
        {
            Console.WriteLine($"陣列: {string.Join(", ", numbers)}");
            int secondMax = FindSecondLargest(numbers);
            Console.WriteLine($"第二大的數: {secondMax}\n");
        }

        static int FindSecondLargest(int[] numbers)
        {
            if (numbers.Length < 2)
            {
                throw new ArgumentException("陣列至少要有 2 個元素");
            }

            int max = int.MinValue;
            int secondMax = int.MinValue;

            foreach (int num in numbers)
            {
                if (num > max)
                {
                    secondMax = max;
                    max = num;
                }
                else if (num > secondMax && num != max)
                {
                    secondMax = num;
                }
            }

            return secondMax;
        }
        #endregion

        #region 練習 7：字串中的單字計數
        static void Exercise7_CountWords()
        {
            string[] testStrings = {
                "Hello World",
                "  C#  is  awesome  ",
                "",
                "One",
                "This is a longer sentence with more words"
            };

            foreach (string text in testStrings)
            {
                int count = CountWords(text);
                Console.WriteLine($"字串: \"{text}\"");
                Console.WriteLine($"單字數: {count}\n");
            }
        }

        static int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            int count = 0;
            bool inWord = false;

            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c))
                {
                    inWord = false;
                }
                else if (!inWord)
                {
                    count++;
                    inWord = true;
                }
            }

            return count;
        }
        #endregion
    }
}
