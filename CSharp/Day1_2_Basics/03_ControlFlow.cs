using System;

namespace Day1_2_Basics
{
    class ControlFlow
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 流程控制 ===\n");

            // 1. if-else 條件判斷
            Console.WriteLine("--- if-else 條件判斷 ---");
            int temperature = 28;
            
            if (temperature > 30)
            {
                Console.WriteLine($"溫度 {temperature}°C - 天氣炎熱");
            }
            else if (temperature > 20)
            {
                Console.WriteLine($"溫度 {temperature}°C - 天氣舒適");
            }
            else
            {
                Console.WriteLine($"溫度 {temperature}°C - 天氣寒冷");
            }

            // 2. switch 多重選擇
            Console.WriteLine("\n--- switch 多重選擇 ---");
            int dayOfWeek = 3;
            string dayName;
            
            switch (dayOfWeek)
            {
                case 1:
                    dayName = "星期一";
                    break;
                case 2:
                    dayName = "星期二";
                    break;
                case 3:
                    dayName = "星期三";
                    break;
                case 4:
                    dayName = "星期四";
                    break;
                case 5:
                    dayName = "星期五";
                    break;
                case 6:
                    dayName = "星期六";
                    break;
                case 7:
                    dayName = "星期日";
                    break;
                default:
                    dayName = "無效的日期";
                    break;
            }
            Console.WriteLine($"今天是: {dayName}");

            // 3. switch 表達式 (C# 8.0+)
            Console.WriteLine("\n--- switch 表達式 ---");
            char grade = 'B';
            string comment = grade switch
            {
                'A' => "優秀",
                'B' => "良好",
                'C' => "普通",
                'D' => "及格",
                'F' => "不及格",
                _ => "無效等級"
            };
            Console.WriteLine($"成績 {grade}: {comment}");

            // 4. 巢狀條件
            Console.WriteLine("\n--- 巢狀條件 ---");
            int age = 25;
            bool hasTicket = true;
            
            if (age >= 18)
            {
                if (hasTicket)
                {
                    Console.WriteLine("可以入場");
                }
                else
                {
                    Console.WriteLine("請先購票");
                }
            }
            else
            {
                Console.WriteLine("未滿18歲，不得入場");
            }

            Console.ReadLine();
        }
    }
}
