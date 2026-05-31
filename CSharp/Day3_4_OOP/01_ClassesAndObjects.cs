using System;

namespace Day3_4_OOP
{
    // 基本類別定義
    class Person
    {
        // 欄位 (Fields)
        private string name;
        private int age;

        // 屬性 (Properties)
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                    age = value;
                else
                    Console.WriteLine("年齡必須在 0-120 之間");
            }
        }

        // 自動屬性
        public string Email { get; set; }

        // 建構子 (Constructor)
        public Person()
        {
            name = "未命名";
            age = 0;
            Console.WriteLine("預設建構子被呼叫");
        }

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
            Console.WriteLine($"參數建構子被呼叫: {name}, {age}歲");
        }

        public Person(string name, int age, string email) : this(name, age)
        {
            this.Email = email;
            Console.WriteLine($"Email 已設定: {email}");
        }

        // 方法 (Methods)
        public void Introduce()
        {
            Console.WriteLine($"我是 {name}，今年 {age} 歲");
        }

        public void Greet(string otherName)
        {
            Console.WriteLine($"{name}: 你好，{otherName}!");
        }

        public int CalculateYearOfBirth()
        {
            return DateTime.Now.Year - age;
        }
    }

    // 學生類別
    class Student
    {
        // 唯讀屬性
        public string StudentId { get; }

        // 自動屬性
        public string Name { get; set; }
        public int Grade { get; set; }

        // 建構子
        public Student(string studentId, string name)
        {
            StudentId = studentId;
            Name = name;
        }

        // 方法多載 (Method Overloading)
        public void Study()
        {
            Console.WriteLine($"{Name} 正在學習...");
        }

        public void Study(string subject)
        {
            Console.WriteLine($"{Name} 正在學習 {subject}");
        }

        public void Study(string subject, int hours)
        {
            Console.WriteLine($"{Name} 學習 {subject} {hours} 小時");
        }

        // 靜態成員
        public static int TotalStudents { get; set; } = 0;

        public static void DisplayTotalStudents()
        {
            Console.WriteLine($"總學生數: {TotalStudents}");
        }
    }

    class ClassesAndObjects
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 類別與物件 ===\n");

            // 建立物件
            Console.WriteLine("--- 建立 Person 物件 ---");
            Person person1 = new Person();
            person1.Name = "張小明";
            person1.Age = 25;
            person1.Introduce();

            Console.WriteLine();
            Person person2 = new Person("李小華", 30);
            person2.Introduce();

            Console.WriteLine();
            Person person3 = new Person("王大偉", 28, "david@example.com");
            Console.WriteLine($"Email: {person3.Email}");

            // 呼叫方法
            Console.WriteLine("\n--- 方法呼叫 ---");
            person2.Greet("小明");
            int birthYear = person2.CalculateYearOfBirth();
            Console.WriteLine($"{person2.Name} 大約出生於 {birthYear} 年");

            // 方法多載
            Console.WriteLine("\n--- 方法多載 ---");
            Student student1 = new Student("S001", "陳小美");
            Student.TotalStudents++;

            student1.Study();
            student1.Study("數學");
            student1.Study("英文", 2);

            // 靜態成員
            Console.WriteLine();
            Student.DisplayTotalStudents();

            Console.ReadLine();
        }
    }
}
