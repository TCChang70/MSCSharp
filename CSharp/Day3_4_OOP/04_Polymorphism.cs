using System;

namespace Day3_4_OOP
{
    // 多型示範

    // 基底類別
    abstract class Shape
    {
        public string Name { get; set; }

        public Shape(string name)
        {
            Name = name;
        }

        // 抽象方法 - 必須被子類別實作
        public abstract double CalculateArea();
        public abstract double CalculatePerimeter();

        // 一般方法
        public void DisplayInfo()
        {
            Console.WriteLine($"\n形狀: {Name}");
            Console.WriteLine($"面積: {CalculateArea():F2}");
            Console.WriteLine($"周長: {CalculatePerimeter():F2}");
        }
    }

    // 圓形
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius) : base("圓形")
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    // 矩形
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height) : base("矩形")
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
    }

    // 三角形
    class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double sideA, double sideB, double sideC) : base("三角形")
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double CalculateArea()
        {
            // 使用海龍公式
            double s = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
    }

    // 介面定義
    interface IDrawable
    {
        void Draw();
    }

    interface IResizable
    {
        void Resize(double scale);
    }

    // 實作多個介面的類別
    class Square : Shape, IDrawable, IResizable
    {
        public double Side { get; set; }

        public Square(double side) : base("正方形")
        {
            Side = side;
        }

        public override double CalculateArea()
        {
            return Side * Side;
        }

        public override double CalculatePerimeter()
        {
            return 4 * Side;
        }

        public void Draw()
        {
            Console.WriteLine($"繪製一個邊長為 {Side} 的正方形");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("* * * * *");
            }
        }

        public void Resize(double scale)
        {
            Side *= scale;
            Console.WriteLine($"調整大小，新邊長: {Side:F2}");
        }
    }

    class Polymorphism
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 多型 (Polymorphism) ===\n");

            // 建立不同形狀的物件
            Circle circle = new Circle(5);
            Rectangle rectangle = new Rectangle(4, 6);
            Triangle triangle = new Triangle(3, 4, 5);
            Square square = new Square(4);

            // 使用多型 - 基底類別參考指向衍生類別物件
            Console.WriteLine("--- 多型示範：形狀計算 ---");
            Shape[] shapes = { circle, rectangle, triangle, square };

            double totalArea = 0;
            foreach (Shape shape in shapes)
            {
                shape.DisplayInfo();
                totalArea += shape.CalculateArea();
            }

            Console.WriteLine($"\n所有形狀的總面積: {totalArea:F2}");

            // 介面多型
            Console.WriteLine("\n--- 介面多型示範 ---");
            
            // IDrawable 介面
            if (square is IDrawable drawable)
            {
                drawable.Draw();
            }

            // IResizable 介面
            Console.WriteLine();
            if (square is IResizable resizable)
            {
                Console.WriteLine($"原始邊長: {square.Side}");
                resizable.Resize(1.5);
                square.DisplayInfo();
            }

            // 方法多型示範
            Console.WriteLine("\n--- 方法多型 ---");
            Calculator calc = new Calculator();
            Console.WriteLine($"加法 (int): {calc.Add(5, 3)}");
            Console.WriteLine($"加法 (double): {calc.Add(5.5, 3.2)}");
            Console.WriteLine($"加法 (三個數): {calc.Add(1, 2, 3)}");

            Console.ReadLine();
        }
    }

    // 方法多載示範
    class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public double Add(double a, double b)
        {
            return a + b;
        }

        public int Add(int a, int b, int c)
        {
            return a + b + c;
        }
    }
}
