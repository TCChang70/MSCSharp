# C# 多型 (Polymorphism) - 初學者學習文件

## 📚 課程概述
本文件深入介紹物件導向程式設計的核心概念之一：**多型（Polymorphism）**。您將學習如何透過多型實現「一個介面，多種實作」的設計，包括方法覆寫、介面多型、抽象類別等重要概念。

---

## 📖 目錄
1. [什麼是多型](#1-什麼是多型)
2. [多型的類型](#2-多型的類型)
3. [編譯時期多型（方法多載）](#3-編譯時期多型方法多載)
4. [執行時期多型（方法覆寫）](#4-執行時期多型方法覆寫)
5. [抽象類別與多型](#5-抽象類別與多型)
6. [介面與多型](#6-介面與多型)
7. [型別檢查與轉換](#7-型別檢查與轉換)
8. [實務應用範例](#8-實務應用範例)
9. [最佳實踐](#9-最佳實踐)
10. [重點整理](#-重點整理)
11. [練習題](#-練習題)

---

## 1. 什麼是多型

### 📝 定義
**多型（Polymorphism）** 字面意思是「多種形式」，在程式設計中指的是**同一個介面可以有不同的實作方式**。多型允許我們用**統一的方式**處理**不同類型的物件**。

### 🎯 核心概念

```csharp
// 基底類別
class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("動物發出聲音");
    }
}

// 衍生類別
class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("汪汪汪");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("喵喵喵");
    }
}

// 多型的威力
Animal animal1 = new Dog();  // 基底類別參考指向衍生類別物件
Animal animal2 = new Cat();

animal1.MakeSound();  // 汪汪汪（呼叫 Dog 的版本）
animal2.MakeSound();  // 喵喵喵（呼叫 Cat 的版本）

// 統一處理不同類型
Animal[] animals = { new Dog(), new Cat(), new Bird() };
foreach (Animal animal in animals)
{
    animal.MakeSound();  // 每個動物發出自己的聲音
}
```

### 💡 現實世界的比喻

```
多型就像「遙控器」的概念：

遙控器（基底類別）有「開機」、「關機」、「調音量」等按鈕

電視遙控器：
- 開機 → 打開電視
- 調音量 → 調整電視音量

音響遙控器：
- 開機 → 打開音響
- 調音量 → 調整音響音量

冷氣遙控器：
- 開機 → 打開冷氣
- 調音量 → 調整風速（不是音量！）

相同的按鈕（介面），不同的行為（實作）
```

### 🎯 多型的好處

| 優點 | 說明 | 範例 |
|------|------|------|
| **彈性** | 可以替換不同實作 | 用 Animal 參考處理所有動物 |
| **擴展性** | 新增類別不需修改現有程式碼 | 新增 Bird 不影響現有程式碼 |
| **程式碼重用** | 統一的處理邏輯 | 一個迴圈處理所有形狀 |
| **維護性** | 降低耦合度 | 修改子類別不影響其他類別 |

---

## 2. 多型的類型

### 📝 兩種多型

C# 支援兩種類型的多型：

| 類型 | 名稱 | 時機 | 機制 | 關鍵字 |
|------|------|------|------|--------|
| **編譯時期多型** | 靜態多型 | 編譯時決定 | 方法多載、運算子多載 | 無特殊關鍵字 |
| **執行時期多型** | 動態多型 | 執行時決定 | 方法覆寫 | `virtual`、`override`、`abstract` |

### 💻 快速比較

```csharp
// 1. 編譯時期多型（方法多載）
class Calculator
{
    // 根據參數型別和數量，編譯器決定呼叫哪個方法
    public int Add(int a, int b) { return a + b; }
    public double Add(double a, double b) { return a + b; }
    public int Add(int a, int b, int c) { return a + b + c; }
}

Calculator calc = new Calculator();
calc.Add(1, 2);        // 呼叫 int 版本
calc.Add(1.5, 2.5);    // 呼叫 double 版本
calc.Add(1, 2, 3);     // 呼叫三個參數版本

// 2. 執行時期多型（方法覆寫）
class Animal
{
    public virtual void Speak() { Console.WriteLine("聲音"); }
}

class Dog : Animal
{
    public override void Speak() { Console.WriteLine("汪"); }
}

// 執行時才決定呼叫哪個版本
Animal animal = new Dog();
animal.Speak();  // 汪（執行時決定）
```

---

## 3. 編譯時期多型（方法多載）

### 📝 方法多載規則

方法多載（Method Overloading）允許**同名方法有不同參數**。

```csharp
class MathHelper
{
    // 根據參數數量多載
    public int Multiply(int a, int b)
    {
        return a * b;
    }
    
    public int Multiply(int a, int b, int c)
    {
        return a * b * c;
    }
    
    // 根據參數型別多載
    public double Multiply(double a, double b)
    {
        return a * b;
    }
    
    // 根據參數順序多載
    public void Display(string text, int number)
    {
        Console.WriteLine($"{text}: {number}");
    }
    
    public void Display(int number, string text)
    {
        Console.WriteLine($"{number}: {text}");
    }
}

// 使用
MathHelper helper = new MathHelper();
Console.WriteLine(helper.Multiply(2, 3));           // 6
Console.WriteLine(helper.Multiply(2, 3, 4));        // 24
Console.WriteLine(helper.Multiply(2.5, 3.5));       // 8.75
helper.Display("數字", 10);   // 數字: 10
helper.Display(10, "數字");   // 10: 數字
```

### 💻 多載的限制

```csharp
class Example
{
    // ✅ 可以：參數型別不同
    public void Method(int x) { }
    public void Method(double x) { }
    
    // ✅ 可以：參數數量不同
    public void Method(int x, int y) { }
    
    // ❌ 不可以：只有回傳型別不同
    // public int Method(int x) { return x; }  // 編譯錯誤
    
    // ❌ 不可以：只有參數名稱不同
    // public void Method(int a) { }  // 編譯錯誤（已有 Method(int x)）
    
    // ✅ 可以：ref/out 修飾詞算不同
    public void Method(ref int x) { }
    public void Method(out int x) { x = 0; }
}
```

### 🎯 實用範例：Console.WriteLine

```csharp
// .NET 的 Console.WriteLine 就是方法多載的經典範例
Console.WriteLine();                    // 無參數
Console.WriteLine("文字");              // string
Console.WriteLine(123);                 // int
Console.WriteLine(3.14);                // double
Console.WriteLine(true);                // bool
Console.WriteLine("{0} + {1}", 1, 2);   // 格式化字串

// 自己實作類似功能
class Printer
{
    public void Print(string text)
    {
        Console.WriteLine($"[String] {text}");
    }
    
    public void Print(int number)
    {
        Console.WriteLine($"[Int] {number}");
    }
    
    public void Print(double number)
    {
        Console.WriteLine($"[Double] {number:F2}");
    }
    
    public void Print(bool value)
    {
        Console.WriteLine($"[Bool] {value}");
    }
}
```

---

## 4. 執行時期多型（方法覆寫）

### 📝 方法覆寫基礎

方法覆寫（Method Overriding）允許子類別**提供父類別虛擬方法的新實作**。

```csharp
class Vehicle
{
    // 虛擬方法（可被覆寫）
    public virtual void Start()
    {
        Console.WriteLine("交通工具啟動");
    }
    
    public virtual void Stop()
    {
        Console.WriteLine("交通工具停止");
    }
}

class Car : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("汽車發動引擎");
    }
    
    public override void Stop()
    {
        Console.WriteLine("汽車熄火");
    }
}

class Motorcycle : Vehicle
{
    public override void Start()
    {
        Console.WriteLine("機車啟動");
    }
}

// 多型使用
Vehicle vehicle1 = new Car();
Vehicle vehicle2 = new Motorcycle();

vehicle1.Start();  // 汽車發動引擎
vehicle2.Start();  // 機車啟動

// 陣列中的多型
Vehicle[] vehicles = { new Car(), new Motorcycle(), new Bicycle() };
foreach (Vehicle v in vehicles)
{
    v.Start();  // 每個交通工具用自己的方式啟動
}
```

### 💻 覆寫規則

```csharp
class Base
{
    // virtual: 可以被覆寫
    public virtual void Method1() 
    { 
        Console.WriteLine("Base.Method1"); 
    }
    
    // 沒有 virtual: 不能被覆寫
    public void Method2() 
    { 
        Console.WriteLine("Base.Method2"); 
    }
}

class Derived : Base
{
    // ✅ override: 覆寫虛擬方法
    public override void Method1() 
    { 
        Console.WriteLine("Derived.Method1"); 
    }
    
    // ✅ new: 隱藏基底方法（不是覆寫）
    public new void Method2() 
    { 
        Console.WriteLine("Derived.Method2"); 
    }
}

// 測試差異
Derived derived = new Derived();
Base baseRef = derived;

derived.Method1();   // Derived.Method1
baseRef.Method1();   // Derived.Method1（多型）

derived.Method2();   // Derived.Method2
baseRef.Method2();   // Base.Method2（非多型！）
```

### 🎯 呼叫基底方法

```csharp
class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }
    
    public virtual decimal CalculateSalary()
    {
        Console.WriteLine("計算基本薪資");
        return BaseSalary;
    }
}

class Manager : Employee
{
    public decimal Bonus { get; set; }
    
    public override decimal CalculateSalary()
    {
        // 使用 base 呼叫父類別方法
        decimal salary = base.CalculateSalary();
        Console.WriteLine("加上管理獎金");
        return salary + Bonus;
    }
}

// 使用
Manager manager = new Manager
{
    Name = "張三",
    BaseSalary = 50000,
    Bonus = 10000
};

decimal total = manager.CalculateSalary();
// 輸出:
// 計算基本薪資
// 加上管理獎金
Console.WriteLine($"總薪資: {total}");  // 60000
```

---

## 5. 抽象類別與多型

### 📝 抽象類別

抽象類別（Abstract Class）是**不能被實例化**的類別，通常包含**抽象方法**（沒有實作的方法），強制子類別提供實作。

```csharp
// 抽象類別
abstract class Shape
{
    public string Name { get; set; }
    
    // 抽象方法（沒有方法主體）
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();
    
    // 一般方法（有實作）
    public void DisplayInfo()
    {
        Console.WriteLine($"形狀: {Name}");
        Console.WriteLine($"面積: {CalculateArea():F2}");
        Console.WriteLine($"周長: {CalculatePerimeter():F2}");
    }
}

// 具體類別必須實作所有抽象方法
class Circle : Shape
{
    public double Radius { get; set; }
    
    public Circle(double radius)
    {
        Name = "圓形";
        Radius = radius;
    }
    
    // 必須實作
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
    
    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public Rectangle(double width, double height)
    {
        Name = "矩形";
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

// 使用抽象類別的多型
// Shape shape = new Shape();  // ❌ 錯誤：不能實例化抽象類別

Shape[] shapes = 
{
    new Circle(5),
    new Rectangle(4, 6),
    new Triangle(3, 4, 5)
};

foreach (Shape shape in shapes)
{
    shape.DisplayInfo();  // 多型呼叫
}
```

### 💻 抽象類別特性

```csharp
abstract class Animal
{
    // ✅ 可以有欄位
    protected string species;
    
    // ✅ 可以有屬性
    public string Name { get; set; }
    
    // ✅ 可以有建構子
    public Animal(string name)
    {
        Name = name;
    }
    
    // ✅ 可以有抽象方法（無實作）
    public abstract void MakeSound();
    
    // ✅ 可以有虛擬方法（有實作，可覆寫）
    public virtual void Sleep()
    {
        Console.WriteLine($"{Name} 正在睡覺");
    }
    
    // ✅ 可以有一般方法（有實作，不可覆寫）
    public void Breathe()
    {
        Console.WriteLine($"{Name} 正在呼吸");
    }
    
    // ✅ 可以有靜態成員
    public static int TotalAnimals { get; set; }
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }
    
    // 必須實作抽象方法
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 汪汪叫");
    }
}
```

### 🎯 抽象屬性

```csharp
abstract class Product
{
    public string Name { get; set; }
    
    // 抽象屬性
    public abstract decimal Price { get; set; }
    public abstract bool IsAvailable { get; }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"產品: {Name}");
        Console.WriteLine($"價格: ${Price}");
        Console.WriteLine($"庫存: {(IsAvailable ? "有貨" : "缺貨")}");
    }
}

class PhysicalProduct : Product
{
    private decimal price;
    public int Stock { get; set; }
    
    public override decimal Price
    {
        get { return price; }
        set { price = value >= 0 ? value : 0; }
    }
    
    public override bool IsAvailable => Stock > 0;
}

class DigitalProduct : Product
{
    public override decimal Price { get; set; }
    public override bool IsAvailable => true;  // 數位產品永遠有貨
}
```

---

## 6. 介面與多型

### 📝 介面多型

介面（Interface）定義**契約**，類別可以實作多個介面，實現多重繼承的效果。

```csharp
// 介面定義
interface IDrawable
{
    void Draw();
}

interface IResizable
{
    void Resize(double scale);
}

interface IRotatable
{
    void Rotate(double angle);
}

// 實作多個介面
class Square : IDrawable, IResizable, IRotatable
{
    public double Side { get; set; }
    
    public Square(double side)
    {
        Side = side;
    }
    
    public void Draw()
    {
        Console.WriteLine($"繪製邊長 {Side} 的正方形");
    }
    
    public void Resize(double scale)
    {
        Side *= scale;
        Console.WriteLine($"調整大小，新邊長: {Side}");
    }
    
    public void Rotate(double angle)
    {
        Console.WriteLine($"旋轉 {angle} 度");
    }
}

// 介面多型
IDrawable drawable = new Square(10);
drawable.Draw();

IResizable resizable = new Square(10);
resizable.Resize(1.5);

// 集合中的介面多型
List<IDrawable> drawables = new List<IDrawable>
{
    new Square(5),
    new Circle(3),
    new Triangle(4, 5, 6)
};

foreach (IDrawable item in drawables)
{
    item.Draw();  // 每個物件用自己的方式繪製
}
```

### 💻 介面 vs 抽象類別

```csharp
// 抽象類別
abstract class Animal
{
    // ✅ 可以有欄位
    protected string name;
    
    // ✅ 可以有建構子
    public Animal(string name)
    {
        this.name = name;
    }
    
    // ✅ 可以有實作的方法
    public void Breathe()
    {
        Console.WriteLine("呼吸中");
    }
    
    // ✅ 可以有抽象方法
    public abstract void MakeSound();
}

// 介面
interface IFlyable
{
    // ❌ 不能有欄位
    // private int speed;  // 編譯錯誤
    
    // ❌ 不能有建構子
    // IFlyable() { }  // 編譯錯誤
    
    // ✅ 可以有屬性（無實作）
    double Speed { get; set; }
    
    // ✅ 可以有方法（無實作）
    void Fly();
    
    // ✅ C# 8.0+ 可以有預設實作
    void Land()
    {
        Console.WriteLine("著陸");
    }
}

// 類別只能繼承一個抽象類別
class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override void MakeSound() { Console.WriteLine("汪"); }
}

// 但可以實作多個介面
class Bird : Animal, IFlyable, ISwimmable
{
    public Bird(string name) : base(name) { }
    
    public override void MakeSound() { Console.WriteLine("啾"); }
    
    public double Speed { get; set; }
    public void Fly() { Console.WriteLine("飛翔"); }
    public void Swim() { Console.WriteLine("游泳"); }
}
```

### 🎯 何時使用介面 vs 抽象類別

```
使用抽象類別當：
✅ 有共同的實作程式碼
✅ 需要欄位或非公開成員
✅ 需要建構子
✅ 有明確的 "is-a" 關係

使用介面當：
✅ 定義能力/行為（can-do）
✅ 需要多重繼承
✅ 不相關的類別需要相同行為
✅ 定義契約而非實作
```

---

## 7. 型別檢查與轉換

### 📝 is 運算子

檢查物件是否為特定型別。

```csharp
object obj = "Hello";

// 基本用法
if (obj is string)
{
    Console.WriteLine("obj 是字串");
}

// C# 7.0+ 型別模式比對
if (obj is string str)
{
    Console.WriteLine($"字串長度: {str.Length}");
}

// 檢查介面
IDrawable drawable = new Square(10);

if (drawable is Square square)
{
    Console.WriteLine($"正方形邊長: {square.Side}");
}

// 檢查繼承關係
Shape shape = new Circle(5);

if (shape is Circle)
{
    Console.WriteLine("這是圓形");
}
```

### 💻 as 運算子

嘗試轉換型別，失敗時返回 null。

```csharp
object obj = "Hello";

// 使用 as 轉換
string str = obj as string;
if (str != null)
{
    Console.WriteLine($"轉換成功: {str}");
}

// 轉換失敗
int? number = obj as int?;  // null（轉換失敗）

// 實務應用
Shape shape = new Circle(5);

Circle circle = shape as Circle;
if (circle != null)
{
    Console.WriteLine($"半徑: {circle.Radius}");
}

Rectangle rect = shape as Rectangle;
if (rect != null)  // null，不會執行
{
    Console.WriteLine("這不會執行");
}
```

### 🎯 直接轉型

```csharp
// 明確轉型（如果失敗會拋出例外）
object obj = "Hello";
string str = (string)obj;  // 成功

// object num = "Hello";
// int number = (int)num;  // ❌ InvalidCastException

// 安全的方式
Shape shape = new Circle(5);

try
{
    Rectangle rect = (Rectangle)shape;  // 拋出 InvalidCastException
}
catch (InvalidCastException)
{
    Console.WriteLine("轉換失敗");
}
```

### 🎯 模式比對（C# 7.0+）

```csharp
void ProcessShape(Shape shape)
{
    switch (shape)
    {
        case Circle c:
            Console.WriteLine($"圓形，半徑: {c.Radius}");
            break;
        
        case Rectangle r when r.Width == r.Height:
            Console.WriteLine($"正方形，邊長: {r.Width}");
            break;
        
        case Rectangle r:
            Console.WriteLine($"矩形，{r.Width} x {r.Height}");
            break;
        
        case null:
            Console.WriteLine("null 物件");
            break;
        
        default:
            Console.WriteLine("其他形狀");
            break;
    }
}

// 使用
ProcessShape(new Circle(5));
ProcessShape(new Rectangle(4, 4));
ProcessShape(new Rectangle(4, 6));
```

---

## 8. 實務應用範例

### 🎯 圖形計算系統（完整範例）

```csharp
// 抽象基底類別
abstract class Shape
{
    public string Name { get; set; }
    public string Color { get; set; }
    
    public Shape(string name)
    {
        Name = name;
        Color = "黑色";
    }
    
    // 抽象方法
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();
    
    // 虛擬方法
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n形狀: {Name}");
        Console.WriteLine($"顏色: {Color}");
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
    
    public Triangle(double a, double b, double c) : base("三角形")
    {
        SideA = a;
        SideB = b;
        SideC = c;
    }
    
    public override double CalculateArea()
    {
        // 海龍公式
        double s = (SideA + SideB + SideC) / 2;
        return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
    }
    
    public override double CalculatePerimeter()
    {
        return SideA + SideB + SideC;
    }
}

// 使用多型
class ShapeCalculator
{
    public void ProcessShapes(Shape[] shapes)
    {
        double totalArea = 0;
        double totalPerimeter = 0;
        
        foreach (Shape shape in shapes)
        {
            shape.DisplayInfo();
            totalArea += shape.CalculateArea();
            totalPerimeter += shape.CalculatePerimeter();
        }
        
        Console.WriteLine($"\n總面積: {totalArea:F2}");
        Console.WriteLine($"總周長: {totalPerimeter:F2}");
    }
}

// 測試
Shape[] shapes = 
{
    new Circle(5) { Color = "紅色" },
    new Rectangle(4, 6) { Color = "藍色" },
    new Triangle(3, 4, 5) { Color = "綠色" }
};

ShapeCalculator calculator = new ShapeCalculator();
calculator.ProcessShapes(shapes);
```

### 🎯 支付系統

```csharp
// 抽象支付類別
abstract class PaymentMethod
{
    public string AccountHolder { get; set; }
    
    public abstract bool ProcessPayment(decimal amount);
    public abstract void DisplayInfo();
    
    protected void LogTransaction(decimal amount, bool success)
    {
        string status = success ? "成功" : "失敗";
        Console.WriteLine($"交易記錄: ${amount} - {status}");
    }
}

// 信用卡支付
class CreditCardPayment : PaymentMethod
{
    public string CardNumber { get; set; }
    public string CVV { get; set; }
    public decimal CreditLimit { get; set; }
    private decimal usedCredit = 0;
    
    public override bool ProcessPayment(decimal amount)
    {
        if (usedCredit + amount > CreditLimit)
        {
            Console.WriteLine("信用卡額度不足");
            LogTransaction(amount, false);
            return false;
        }
        
        usedCredit += amount;
        Console.WriteLine($"信用卡支付 ${amount} 成功");
        LogTransaction(amount, true);
        return true;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"\n支付方式: 信用卡");
        Console.WriteLine($"持卡人: {AccountHolder}");
        Console.WriteLine($"卡號: ****{CardNumber.Substring(CardNumber.Length - 4)}");
        Console.WriteLine($"額度: ${CreditLimit}");
        Console.WriteLine($"已用: ${usedCredit}");
    }
}

// PayPal 支付
class PayPalPayment : PaymentMethod
{
    public string Email { get; set; }
    public decimal Balance { get; set; }
    
    public override bool ProcessPayment(decimal amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("PayPal 餘額不足");
            LogTransaction(amount, false);
            return false;
        }
        
        Balance -= amount;
        Console.WriteLine($"PayPal 支付 ${amount} 成功");
        LogTransaction(amount, true);
        return true;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"\n支付方式: PayPal");
        Console.WriteLine($"帳號: {Email}");
        Console.WriteLine($"餘額: ${Balance}");
    }
}

// 現金支付
class CashPayment : PaymentMethod
{
    public override bool ProcessPayment(decimal amount)
    {
        Console.WriteLine($"現金支付 ${amount}");
        LogTransaction(amount, true);
        return true;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"\n支付方式: 現金");
        Console.WriteLine($"付款人: {AccountHolder}");
    }
}

// 購物車
class ShoppingCart
{
    private decimal totalAmount;
    
    public void Checkout(PaymentMethod paymentMethod, decimal amount)
    {
        Console.WriteLine($"\n結帳金額: ${amount}");
        paymentMethod.DisplayInfo();
        
        if (paymentMethod.ProcessPayment(amount))
        {
            Console.WriteLine("✅ 購買成功！");
        }
        else
        {
            Console.WriteLine("❌ 購買失敗！");
        }
    }
}

// 使用
PaymentMethod[] payments = 
{
    new CreditCardPayment 
    { 
        AccountHolder = "張三",
        CardNumber = "1234567890123456",
        CVV = "123",
        CreditLimit = 50000
    },
    new PayPalPayment
    {
        AccountHolder = "李四",
        Email = "lee@example.com",
        Balance = 10000
    },
    new CashPayment
    {
        AccountHolder = "王五"
    }
};

ShoppingCart cart = new ShoppingCart();
cart.Checkout(payments[0], 5000);   // 信用卡
cart.Checkout(payments[1], 8000);   // PayPal
cart.Checkout(payments[2], 1000);   // 現金
```

---

## 9. 最佳實踐

### 📝 設計原則

```csharp
// ✅ 1. 針對介面編程，而非實作
// 不好的設計
void ProcessDog(Dog dog)
{
    dog.MakeSound();
}

// 好的設計
void ProcessAnimal(Animal animal)
{
    animal.MakeSound();  // 可以接受任何 Animal
}

// ✅ 2. 使用抽象類別定義模板
abstract class GameCharacter
{
    public abstract void Attack();
    public abstract void Defend();
    
    // 模板方法
    public void PlayTurn()
    {
        Attack();
        Defend();
        RestoreHealth();
    }
    
    protected virtual void RestoreHealth()
    {
        Console.WriteLine("恢復生命值");
    }
}

// ✅ 3. 保持介面簡單（介面隔離原則）
interface IReadable
{
    string Read();
}

interface IWritable
{
    void Write(string content);
}

// 而不是一個大介面
interface IFileOperations
{
    string Read();
    void Write(string content);
    void Delete();
    void Copy();
    void Move();
}
```

### 💻 命名慣例

```csharp
// 抽象類別：可用 Base 或 Abstract 前綴
abstract class BaseRepository { }
abstract class AbstractFactory { }

// 介面：使用 I 前綴
interface IDrawable { }
interface IComparable { }
interface IDisposable { }

// 具體類別：描述性名稱
class Circle { }
class SqlRepository { }
class JsonSerializer { }
```

### 🎯 多型檢查清單

```
✅ 設計檢查：

介面設計：
□ 介面是否足夠簡單？
□ 是否真的需要抽象類別？
□ 能否用介面代替抽象類別？

多型應用：
□ 是否使用基底類型的參考？
□ 新增子類別時需要修改現有程式碼嗎？
□ 是否正確使用 virtual/override？

型別安全：
□ 使用 is/as 而非直接轉型？
□ 是否處理了轉型失敗的情況？
```

---

## 🎯 重點整理

### 多型類型總結

| 類型 | 機制 | 時機 | 範例 |
|------|------|------|------|
| **編譯時期** | 方法多載 | 編譯時 | `Add(int, int)` vs `Add(double, double)` |
| **執行時期** | 方法覆寫 | 執行時 | `animal.MakeSound()` |
| **介面多型** | 介面實作 | 執行時 | `IDrawable drawable = new Circle()` |

### 關鍵字速查

```csharp
// 抽象類別
abstract class Shape
{
    public abstract void Draw();    // 抽象方法
    public virtual void Move() { }  // 虛擬方法
}

// 衍生類別
class Circle : Shape
{
    public override void Draw() { }  // 覆寫抽象方法
    public override void Move() { }  // 覆寫虛擬方法
}

// 介面
interface IDrawable
{
    void Draw();
}

// 實作介面
class Square : IDrawable
{
    public void Draw() { }
}

// 型別檢查
if (obj is Circle circle) { }
Circle c = obj as Circle;
```

### 選擇指南

```
使用抽象類別：
✅ 需要共享實作程式碼
✅ 需要欄位和建構子
✅ 明確的繼承關係

使用介面：
✅ 定義能力/契約
✅ 需要多重繼承
✅ 不相關的類別共享行為

使用方法多載：
✅ 相同操作，不同參數
✅ 編譯時決定

使用方法覆寫：
✅ 相同簽章，不同實作
✅ 執行時決定
```

---

## 📝 練習題

### 練習 1：建立動物園系統
使用多型設計動物園管理系統，包含不同動物。

<details>
<summary>💡 參考答案</summary>

```csharp
abstract class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }
    public abstract string Species { get; }
    
    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    public abstract void MakeSound();
    public abstract void Move();
    
    public virtual void Eat(string food)
    {
        Console.WriteLine($"{Name} 正在吃 {food}");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"\n動物: {Name}");
        Console.WriteLine($"種類: {Species}");
        Console.WriteLine($"年齡: {Age}");
    }
}

interface ISwimmable
{
    void Swim();
}

interface IFlyable
{
    void Fly();
}

class Lion : Animal
{
    public override string Species => "獅子";
    
    public Lion(string name, int age) : base(name, age) { }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 吼叫: 吼吼吼！");
    }
    
    public override void Move()
    {
        Console.WriteLine($"{Name} 在草原上奔跑");
    }
}

class Penguin : Animal, ISwimmable
{
    public override string Species => "企鵝";
    
    public Penguin(string name, int age) : base(name, age) { }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 叫聲: 嘎嘎嘎！");
    }
    
    public override void Move()
    {
        Console.WriteLine($"{Name} 搖搖晃晃走路");
    }
    
    public void Swim()
    {
        Console.WriteLine($"{Name} 在水中快速游泳");
    }
}

class Eagle : Animal, IFlyable
{
    public override string Species => "老鷹";
    
    public Eagle(string name, int age) : base(name, age) { }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 尖叫: 啾~~~");
    }
    
    public override void Move()
    {
        Fly();
    }
    
    public void Fly()
    {
        Console.WriteLine($"{Name} 在天空翱翔");
    }
}

class Zoo
{
    private List<Animal> animals = new List<Animal>();
    
    public void AddAnimal(Animal animal)
    {
        animals.Add(animal);
        Console.WriteLine($"新增動物: {animal.Name}");
    }
    
    public void FeedingTime()
    {
        Console.WriteLine("\n=== 餵食時間 ===");
        foreach (Animal animal in animals)
        {
            animal.Eat("食物");
        }
    }
    
    public void ShowTime()
    {
        Console.WriteLine("\n=== 表演時間 ===");
        foreach (Animal animal in animals)
        {
            animal.DisplayInfo();
            animal.MakeSound();
            animal.Move();
            
            // 介面多型
            if (animal is ISwimmable swimmer)
            {
                swimmer.Swim();
            }
            
            if (animal is IFlyable flyer)
            {
                flyer.Fly();
            }
        }
    }
}

// 測試
Zoo zoo = new Zoo();
zoo.AddAnimal(new Lion("辛巴", 5));
zoo.AddAnimal(new Penguin("波波", 3));
zoo.AddAnimal(new Eagle("大鵬", 4));

zoo.FeedingTime();
zoo.ShowTime();
```
</details>

### 練習 2：建立遊戲角色系統
設計 RPG 遊戲角色，包含戰士、法師、弓箭手。

<details>
<summary>💡 參考答案</summary>

```csharp
abstract class GameCharacter
{
    public string Name { get; set; }
    public int Health { get; protected set; }
    public int MaxHealth { get; protected set; }
    public int Level { get; protected set; }
    
    public bool IsAlive => Health > 0;
    
    public GameCharacter(string name, int maxHealth)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Level = 1;
    }
    
    public abstract void Attack(GameCharacter target);
    public abstract void SpecialAbility();
    
    public virtual void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;
        
        Console.WriteLine($"{Name} 受到 {damage} 傷害，剩餘生命: {Health}/{MaxHealth}");
        
        if (!IsAlive)
        {
            Console.WriteLine($"{Name} 已陣亡！");
        }
    }
    
    public virtual void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth) Health = MaxHealth;
        
        Console.WriteLine($"{Name} 恢復 {amount} 生命，目前生命: {Health}/{MaxHealth}");
    }
    
    public void LevelUp()
    {
        Level++;
        MaxHealth += 20;
        Health = MaxHealth;
        Console.WriteLine($"{Name} 升級到 Lv.{Level}！");
    }
    
    public virtual void DisplayStatus()
    {
        Console.WriteLine($"\n角色: {Name}");
        Console.WriteLine($"等級: {Level}");
        Console.WriteLine($"生命: {Health}/{MaxHealth}");
    }
}

class Warrior : GameCharacter
{
    public int Armor { get; set; }
    
    public Warrior(string name) : base(name, 150)
    {
        Armor = 10;
    }
    
    public override void Attack(GameCharacter target)
    {
        int damage = 25 + Level * 5;
        Console.WriteLine($"{Name} 揮劍攻擊 {target.Name}！");
        target.TakeDamage(damage);
    }
    
    public override void SpecialAbility()
    {
        Console.WriteLine($"{Name} 使用【鋼鐵防禦】，提升護甲！");
        Armor += 5;
        Heal(20);
    }
    
    public override void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - Armor);
        Console.WriteLine($"護甲減免 {damage - actualDamage} 傷害");
        base.TakeDamage(actualDamage);
    }
    
    public override void DisplayStatus()
    {
        base.DisplayStatus();
        Console.WriteLine($"護甲: {Armor}");
        Console.WriteLine("職業: 戰士");
    }
}

class Mage : GameCharacter
{
    public int Mana { get; set; }
    public int MaxMana { get; set; }
    
    public Mage(string name) : base(name, 80)
    {
        MaxMana = 100;
        Mana = MaxMana;
    }
    
    public override void Attack(GameCharacter target)
    {
        if (Mana >= 20)
        {
            int damage = 35 + Level * 8;
            Mana -= 20;
            Console.WriteLine($"{Name} 施放火球術攻擊 {target.Name}！");
            target.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine($"{Name} 魔力不足，無法攻擊！");
        }
    }
    
    public override void SpecialAbility()
    {
        if (Mana >= 50)
        {
            Mana -= 50;
            Console.WriteLine($"{Name} 使用【魔法爆發】！造成範圍傷害！");
        }
        else
        {
            Console.WriteLine($"{Name} 魔力不足！");
        }
    }
    
    public void RestoreMana(int amount)
    {
        Mana += amount;
        if (Mana > MaxMana) Mana = MaxMana;
        Console.WriteLine($"{Name} 恢復 {amount} 魔力，目前魔力: {Mana}/{MaxMana}");
    }
    
    public override void DisplayStatus()
    {
        base.DisplayStatus();
        Console.WriteLine($"魔力: {Mana}/{MaxMana}");
        Console.WriteLine("職業: 法師");
    }
}

class Archer : GameCharacter
{
    public int Arrows { get; set; }
    
    public Archer(string name) : base(name, 100)
    {
        Arrows = 30;
    }
    
    public override void Attack(GameCharacter target)
    {
        if (Arrows > 0)
        {
            int damage = 20 + Level * 6;
            Arrows--;
            Console.WriteLine($"{Name} 射箭攻擊 {target.Name}！剩餘箭矢: {Arrows}");
            target.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine($"{Name} 箭矢用完了！");
        }
    }
    
    public override void SpecialAbility()
    {
        if (Arrows >= 3)
        {
            Arrows -= 3;
            Console.WriteLine($"{Name} 使用【三連射】！");
        }
        else
        {
            Console.WriteLine($"{Name} 箭矢不足！");
        }
    }
    
    public void Reload(int amount)
    {
        Arrows += amount;
        Console.WriteLine($"{Name} 補充 {amount} 支箭，目前箭矢: {Arrows}");
    }
    
    public override void DisplayStatus()
    {
        base.DisplayStatus();
        Console.WriteLine($"箭矢: {Arrows}");
        Console.WriteLine("職業: 弓箭手");
    }
}

// 測試
GameCharacter[] party = 
{
    new Warrior("亞瑟"),
    new Mage("梅林"),
    new Archer("羅賓")
};

Console.WriteLine("=== 冒險開始 ===");
foreach (var character in party)
{
    character.DisplayStatus();
}

Console.WriteLine("\n=== 戰鬥開始 ===");
GameCharacter enemy = new Warrior("哥布林");

party[0].Attack(enemy);  // 戰士攻擊
party[1].Attack(enemy);  // 法師攻擊
party[2].Attack(enemy);  // 弓箭手攻擊

Console.WriteLine("\n=== 使用特殊技能 ===");
foreach (var character in party)
{
    character.SpecialAbility();
}
```
</details>

### 練習 3：建立通知系統
設計一個通知系統，支援多種通知方式。

<details>
<summary>💡 參考答案</summary>

```csharp
interface INotification
{
    void Send(string message);
    bool IsDelivered { get; }
}

abstract class Notification : INotification
{
    public string Recipient { get; set; }
    public DateTime SentTime { get; protected set; }
    public bool IsDelivered { get; protected set; }
    
    public abstract void Send(string message);
    
    protected void LogNotification(string type, string message)
    {
        SentTime = DateTime.Now;
        Console.WriteLine($"[{SentTime:HH:mm:ss}] {type} 通知發送給 {Recipient}");
        Console.WriteLine($"內容: {message}");
    }
}

class EmailNotification : Notification
{
    public string EmailAddress { get; set; }
    public string Subject { get; set; }
    
    public override void Send(string message)
    {
        // 模擬發送郵件
        Console.WriteLine($"\n📧 發送 Email");
        Console.WriteLine($"收件人: {EmailAddress}");
        Console.WriteLine($"主旨: {Subject}");
        LogNotification("Email", message);
        IsDelivered = true;
    }
}

class SmsNotification : Notification
{
    public string PhoneNumber { get; set; }
    
    public override void Send(string message)
    {
        if (message.Length > 160)
        {
            Console.WriteLine("⚠️ 訊息過長，SMS 限制 160 字元");
            message = message.Substring(0, 157) + "...";
        }
        
        Console.WriteLine($"\n📱 發送 SMS");
        Console.WriteLine($"電話: {PhoneNumber}");
        LogNotification("SMS", message);
        IsDelivered = true;
    }
}

class PushNotification : Notification
{
    public string DeviceToken { get; set; }
    public string AppName { get; set; }
    
    public override void Send(string message)
    {
        Console.WriteLine($"\n🔔 發送推播通知");
        Console.WriteLine($"應用程式: {AppName}");
        Console.WriteLine($"裝置: {DeviceToken}");
        LogNotification("Push", message);
        IsDelivered = true;
    }
}

class SlackNotification : Notification
{
    public string Channel { get; set; }
    public string WebhookUrl { get; set; }
    
    public override void Send(string message)
    {
        Console.WriteLine($"\n💬 發送 Slack 訊息");
        Console.WriteLine($"頻道: {Channel}");
        LogNotification("Slack", message);
        IsDelivered = true;
    }
}

// 通知管理器
class NotificationManager
{
    private List<INotification> notifications = new List<INotification>();
    
    public void AddNotification(INotification notification)
    {
        notifications.Add(notification);
    }
    
    public void SendAll(string message)
    {
        Console.WriteLine("=== 發送所有通知 ===");
        
        foreach (var notification in notifications)
        {
            notification.Send(message);
        }
        
        ShowDeliveryStatus();
    }
    
    public void SendByType<T>(string message) where T : INotification
    {
        Console.WriteLine($"=== 發送 {typeof(T).Name} 通知 ===");
        
        foreach (var notification in notifications)
        {
            if (notification is T)
            {
                notification.Send(message);
            }
        }
    }
    
    private void ShowDeliveryStatus()
    {
        Console.WriteLine("\n=== 發送狀態 ===");
        int delivered = notifications.Count(n => n.IsDelivered);
        Console.WriteLine($"已發送: {delivered}/{notifications.Count}");
    }
}

// 測試
NotificationManager manager = new NotificationManager();

manager.AddNotification(new EmailNotification
{
    Recipient = "張三",
    EmailAddress = "zhang@example.com",
    Subject = "系統通知"
});

manager.AddNotification(new SmsNotification
{
    Recipient = "李四",
    PhoneNumber = "0912-345-678"
});

manager.AddNotification(new PushNotification
{
    Recipient = "王五",
    DeviceToken = "device-token-12345",
    AppName = "MyApp"
});

manager.AddNotification(new SlackNotification
{
    Recipient = "開發團隊",
    Channel = "#general",
    WebhookUrl = "https://hooks.slack.com/..."
});

// 發送所有通知
manager.SendAll("系統維護將於今晚 10 點進行，預計需時 2 小時。");

// 只發送 Email
Console.WriteLine("\n\n");
manager.SendByType<EmailNotification>("這是只給 Email 的訊息");
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ 多型的概念與類型
✅ 編譯時期多型（方法多載）
✅ 執行時期多型（方法覆寫）
✅ 抽象類別與介面
✅ 型別檢查與轉換
✅ 實務應用技巧

**建議接下來學習：**
- [05_Interfaces.cs](05_Interfaces.cs) - 介面深入探討
- [深入學習_SOLID原則.md](深入學習_SOLID原則.md) - OCP、LSP 原則
- 設計模式（Strategy、Factory、Template Method）

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 多型](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/object-oriented/polymorphism)
- [Microsoft C# 文件 - 抽象類別](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
- [Microsoft C# 文件 - 介面](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/types/interfaces)

---

**📌 提示**：建議實際執行 [04_Polymorphism.cs](04_Polymorphism.cs) 並嘗試練習題以加深理解！多型是 OOP 最強大的特性，掌握它能讓您的程式設計更靈活！
