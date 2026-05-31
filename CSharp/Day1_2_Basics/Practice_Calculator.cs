using System;

namespace Day1_2_Basics
{
    // 練習 1: 簡易計算機
    class Calculator
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 簡易計算機 ===\n");

            while (true)
            {
                Console.Write("請輸入第一個數字 (或輸入 'q' 離開): ");
                string input1 = Console.ReadLine();
                if (input1.ToLower() == "q") break;

                Console.Write("請輸入運算子 (+, -, *, /): ");
                string op = Console.ReadLine();

                Console.Write("請輸入第二個數字: ");
                string input2 = Console.ReadLine();

                try
                {
                    double num1 = double.Parse(input1);
                    double num2 = double.Parse(input2);
                    double result = 0;

                    switch (op)
                    {
                        case "+":
                            result = num1 + num2;
                            break;
                        case "-":
                            result = num1 - num2;
                            break;
                        case "*":
                            result = num1 * num2;
                            break;
                        case "/":
                            if (num2 != 0)
                                result = num1 / num2;
                            else
                            {
                                Console.WriteLine("錯誤: 除數不能為零!\n");
                                continue;
                            }
                            break;
                        default:
                            Console.WriteLine("錯誤: 無效的運算子!\n");
                            continue;
                    }

                    Console.WriteLine($"結果: {num1} {op} {num2} = {result}\n");
                }
                catch (FormatException)
                {
                    Console.WriteLine("錯誤: 請輸入有效的數字!\n");
                }
            }

            Console.WriteLine("感謝使用!");
        }
    }
}
