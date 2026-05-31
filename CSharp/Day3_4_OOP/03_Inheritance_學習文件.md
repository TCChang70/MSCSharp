# C# 繼承 (Inheritance) - 初學者學習文件

## 📚 課程概述
本文件深入介紹物件導向程式設計的核心概念之一：**繼承（Inheritance）**。您將學習如何建立類別階層、重用程式碼、覆寫方法，以及理解基底類別與衍生類別之間的關係。

---

## 📖 目錄
1. [什麼是繼承](#1-什麼是繼承)
2. [繼承語法](#2-繼承語法)
3. [base 關鍵字](#3-base-關鍵字)
4. [方法覆寫 (Override)](#4-方法覆寫-override)
5. [virtual、override、new 關鍵字](#5-virtualoverridenew-關鍵字)
6. [繼承的優點與限制](#6-繼承的優點與限制)
7. [繼承層次設計](#7-繼承層次設計)
8. [實務應用範例](#8-實務應用範例)
9. [最佳實踐](#9-最佳實踐)
10. [重點整理](#-重點整理)
11. [練習題](#-練習題)

---

## 1. 什麼是繼承

### 📝 定義
**繼承（Inheritance）** 是一種機制，允許新類別（衍生類別/子類別）**繼承**現有類別（基底類別/父類別）的屬性和方法，從而實現**程式碼重用**和**建立類別階層**。

### 🎯 核心概念

```csharp
// 基底類別（父類別）
class Animal
{
    public string Name { get; set; }
    
    public void Eat()
    {
        Console.WriteLine($"{Name} 正在吃東西");
    }
}

// 衍生類別（子類別）繼承 Animal
class Dog : Animal
{
    // Dog 繼承了 Name 屬性和 Eat() 方法
    
    // 新增自己的方法
    public void Bark()
    {
        Console.WriteLine($"{Name} 汪汪叫");
    }
}

// 使用
Dog dog = new Dog();
dog.Name = "小黑";   // 繼承自 Animal
dog.Eat();          // 繼承自 Animal
dog.Bark();         // Dog 自己的方法
```

### 💡 現實世界的比喻

```
繼承就像生物分類：

動物 (Animal)
├─ 狗 (Dog)
│  ├─ 拉布拉多
│  └─ 黃金獵犬
├─ 貓 (Cat)
│  ├─ 波斯貓
│  └─ 暹羅貓
└─ 鳥 (Bird)
   ├─ 麻雀
   └─ 老鷹

- 所有動物都會「吃」和「睡」（共同特性）
- 狗會「吠叫」、貓會「喵叫」、鳥會「飛」（特有行為）
- 子類別繼承父類別的特性，並加入自己的特性
```

### 🎯 繼承的關係

| 術語 | 英文 | 說明 | 範例 |
|------|------|------|------|
| **基底類別** | Base Class | 被繼承的類別 | Animal |
| **衍生類別** | Derived Class | 繼承的類別 | Dog, Cat |
| **父類別** | Parent Class | 基底類別的別稱 | Animal |
| **子類別** | Child Class | 衍生類別的別稱 | Dog, Cat |
| **超類別** | Superclass | 基底類別的別稱 | Animal |
| **子類別** | Subclass | 衍生類別的別稱 | Dog, Cat |

---

## 2. 繼承語法

### 📝 基本語法

```csharp
// 語法：class 子類別 : 父類別
class 衍生類別名稱 : 基底類別名稱
{
    // 衍生類別的成員
}
```

### 💻 基本繼承範例

```csharp
// 基底類別
class Vehicle
{
    public string Brand { get; set; }
    public int Year { get; set; }
    
    public void Start()
    {
        Console.WriteLine($"{Brand} 啟動了");
    }
    
    public void Stop()
    {
        Console.WriteLine($"{Brand} 停止了");
    }
}

// 衍生類別 1
class Car : Vehicle
{
    public int Doors { get; set; }
    
    public void OpenTrunk()
    {
        Console.WriteLine("打開後車廂");
    }
}

// 衍生類別 2
class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }
    
    public void Wheelie()
    {
        Console.WriteLine("翹孤輪！");
    }
}

// 使用
Car car = new Car();
car.Brand = "Toyota";   // 繼承自 Vehicle
car.Year = 2024;        // 繼承自 Vehicle
car.Doors = 4;          // Car 自己的屬性
car.Start();            // 繼承自 Vehicle
car.OpenTrunk();        // Car 自己的方法

Motorcycle bike = new Motorcycle();
bike.Brand = "Yamaha";
bike.Start();
bike.Wheelie();
```

### 🎯 繼承成員的存取

```csharp
class Parent
{
    public string PublicField = "公開";
    protected string ProtectedField = "受保護";
    private string PrivateField = "私有";
    
    public void PublicMethod() { }
    protected void ProtectedMethod() { }
    private void PrivateMethod() { }
}

class Child : Parent
{
    public void Test()
    {
        // ✅ 可以存取 public 成員
        Console.WriteLine(PublicField);
        PublicMethod();
        
        // ✅ 可以存取 protected 成員
        Console.WriteLine(ProtectedField);
        ProtectedMethod();
        
        // ❌ 不能存取 private 成員
        // Console.WriteLine(PrivateField);  // 編譯錯誤
        // PrivateMethod();  // 編譯錯誤
    }
}
```

### 🎯 C# 繼承限制

```csharp
// ✅ 單一繼承（只能繼承一個類別）
class Dog : Animal { }

// ❌ 多重繼承（不允許）
// class Dog : Animal, Pet { }  // 編譯錯誤

// ✅ 多層繼承
class Animal { }
class Mammal : Animal { }
class Dog : Mammal { }

// ✅ 類別可以實作多個介面
class Dog : Animal, IComparable, IDisposable { }
```

---

## 3. base 關鍵字

### 📝 什麼是 base？

`base` 關鍵字用於**存取基底類別的成員**，特別是在**呼叫基底類別建構子**或**存取被覆寫的方法**時。

### 💻 呼叫基底類別建構子

```csharp
class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
        Console.WriteLine($"Animal 建構子: {name}, {age}");
    }
}

class Dog : Animal
{
    public string Breed { get; set; }
    
    // 使用 base 呼叫父類別建構子
    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
        Console.WriteLine($"Dog 建構子: {breed}");
    }
}

// 使用
Dog dog = new Dog("小黑", 3, "拉布拉多");
// 輸出:
// Animal 建構子: 小黑, 3
// Dog 建構子: 拉布拉多
```

### 💻 呼叫基底類別方法

```csharp
class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }
    
    public virtual decimal CalculateSalary()
    {
        return BaseSalary;
    }
}

class Manager : Employee
{
    public decimal Bonus { get; set; }
    
    public override decimal CalculateSalary()
    {
        // 使用 base 呼叫父類別的方法
        decimal salary = base.CalculateSalary();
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
Console.WriteLine($"總薪資: {total}");  // 60000
```

### 🎯 base 的常見用法

```csharp
class Shape
{
    protected string color;
    
    public Shape(string color)
    {
        this.color = color;
    }
    
    public virtual void Draw()
    {
        Console.WriteLine($"繪製 {color} 的圖形");
    }
}

class Circle : Shape
{
    private double radius;
    
    // 1. 呼叫基底建構子
    public Circle(string color, double radius) : base(color)
    {
        this.radius = radius;
    }
    
    // 2. 覆寫方法時呼叫基底方法
    public override void Draw()
    {
        base.Draw();  // 先呼叫父類別的 Draw
        Console.WriteLine($"半徑: {radius}");
    }
    
    // 3. 存取基底類別的成員
    public void ChangeColor(string newColor)
    {
        base.color = newColor;  // 存取 protected 成員
    }
}

// 使用
Circle circle = new Circle("紅色", 5);
circle.Draw();
// 輸出:
// 繪製 紅色 的圖形
// 半徑: 5
```

---

## 4. 方法覆寫 (Override)

### 📝 什麼是方法覆寫？

方法覆寫允許衍生類別**提供父類別虛擬方法的新實作**。父類別用 `virtual` 標記可覆寫的方法，子類別用 `override` 提供新實作。

### 💻 基本覆寫範例

```csharp
class Animal
{
    public string Name { get; set; }
    
    // 虛擬方法（可被覆寫）
    public virtual void MakeSound()
    {
        Console.WriteLine($"{Name} 發出聲音");
    }
}

class Dog : Animal
{
    // 覆寫父類別方法
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 汪汪汪！");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 喵喵喵~");
    }
}

// 使用
Dog dog = new Dog { Name = "小黑" };
Cat cat = new Cat { Name = "小花" };

dog.MakeSound();  // 小黑 汪汪汪！
cat.MakeSound();  // 小花 喵喵喵~
```

### 🎯 多型的威力

```csharp
// 使用基底類別的參考
Animal animal1 = new Dog { Name = "小黑" };
Animal animal2 = new Cat { Name = "小花" };
Animal animal3 = new Bird { Name = "小白" };

// 呼叫相同方法，但執行不同行為
animal1.MakeSound();  // 汪汪汪！
animal2.MakeSound();  // 喵喵喵~
animal3.MakeSound();  // 啾啾啾！

// 陣列中的多型
Animal[] animals = { 
    new Dog { Name = "狗1" }, 
    new Cat { Name = "貓1" }, 
    new Bird { Name = "鳥1" } 
};

foreach (Animal animal in animals)
{
    animal.MakeSound();  // 每個動物發出自己的聲音
}
```

### 🎯 虛擬屬性

```csharp
class Product
{
    public string Name { get; set; }
    public decimal BasePrice { get; set; }
    
    // 虛擬屬性
    public virtual decimal Price
    {
        get { return BasePrice; }
    }
}

class DiscountedProduct : Product
{
    public decimal DiscountPercentage { get; set; }
    
    // 覆寫屬性
    public override decimal Price
    {
        get { return BasePrice * (1 - DiscountPercentage); }
    }
}

// 使用
Product normalProduct = new Product 
{ 
    Name = "商品A", 
    BasePrice = 1000 
};

DiscountedProduct saleProduct = new DiscountedProduct
{
    Name = "商品B",
    BasePrice = 1000,
    DiscountPercentage = 0.2m
};

Console.WriteLine(normalProduct.Price);    // 1000
Console.WriteLine(saleProduct.Price);      // 800
```

---

## 5. virtual、override、new 關鍵字

### 📝 關鍵字比較

| 關鍵字 | 用途 | 位置 | 說明 |
|--------|------|------|------|
| `virtual` | 允許覆寫 | 基底類別 | 標記可被子類別覆寫的方法 |
| `override` | 覆寫方法 | 衍生類別 | 覆寫父類別的虛擬方法 |
| `new` | 隱藏方法 | 衍生類別 | 隱藏（不是覆寫）父類別方法 |
| `abstract` | 強制覆寫 | 抽象類別 | 必須被子類別實作 |
| `sealed` | 防止覆寫 | 衍生類別 | 防止進一步被覆寫 |

### 💻 virtual 和 override

```csharp
class BaseClass
{
    // 虛擬方法
    public virtual void Method1()
    {
        Console.WriteLine("BaseClass.Method1");
    }
    
    // 非虛擬方法（不能被覆寫）
    public void Method2()
    {
        Console.WriteLine("BaseClass.Method2");
    }
}

class DerivedClass : BaseClass
{
    // ✅ 覆寫虛擬方法
    public override void Method1()
    {
        Console.WriteLine("DerivedClass.Method1");
    }
    
    // ❌ 不能覆寫非虛擬方法
    // public override void Method2() { }  // 編譯錯誤
}
```

### 💻 new 關鍵字（隱藏）

```csharp
class Parent
{
    public virtual void Method1()
    {
        Console.WriteLine("Parent.Method1");
    }
    
    public void Method2()
    {
        Console.WriteLine("Parent.Method2");
    }
}

class Child : Parent
{
    // 覆寫（多型行為）
    public override void Method1()
    {
        Console.WriteLine("Child.Method1 (override)");
    }
    
    // 隱藏（非多型行為）
    public new void Method2()
    {
        Console.WriteLine("Child.Method2 (new)");
    }
}

// 使用
Child child = new Child();
child.Method1();  // Child.Method1 (override)
child.Method2();  // Child.Method2 (new)

// 多型測試
Parent parent = child;
parent.Method1();  // Child.Method1 (override) - 多型
parent.Method2();  // Parent.Method2 - 非多型！
```

### 🎯 override vs new 差異

```csharp
class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("動物叫聲");
    }
}

class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("汪汪");
    }
}

class Cat : Animal
{
    public new void MakeSound()
    {
        Console.WriteLine("喵喵");
    }
}

// 測試
Dog dog = new Dog();
Cat cat = new Cat();

// 直接呼叫
dog.MakeSound();  // 汪汪
cat.MakeSound();  // 喵喵

// 多型呼叫
Animal animal1 = dog;
Animal animal2 = cat;

animal1.MakeSound();  // 汪汪（override，多型有效）
animal2.MakeSound();  // 動物叫聲（new，多型無效！）
```

### 🎯 sealed 關鍵字

```csharp
class Animal
{
    public virtual void Move()
    {
        Console.WriteLine("移動");
    }
}

class Mammal : Animal
{
    // 覆寫並密封（不允許進一步覆寫）
    public sealed override void Move()
    {
        Console.WriteLine("哺乳類移動");
    }
}

class Dog : Mammal
{
    // ❌ 不能再覆寫被密封的方法
    // public override void Move() { }  // 編譯錯誤
}
```

---

## 6. 繼承的優點與限制

### 📝 繼承的優點

```csharp
// 1. 程式碼重用
class Employee
{
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }
    
    public void Work()
    {
        Console.WriteLine($"{Name} 正在工作");
    }
}

// 不需要重複寫 Name, BaseSalary, Work
class Manager : Employee
{
    public int TeamSize { get; set; }
}

class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }
}

// 2. 邏輯組織
// 建立清晰的類別階層
class Shape { }
class TwoDShape : Shape { }
class ThreeDShape : Shape { }
class Circle : TwoDShape { }
class Sphere : ThreeDShape { }

// 3. 多型
void ProcessEmployee(Employee employee)
{
    employee.Work();  // 可以接受所有員工類型
}

ProcessEmployee(new Manager());
ProcessEmployee(new Developer());
```

### 💻 繼承的限制

```csharp
// 1. 單一繼承限制
class Animal { }
class Pet { }
// class Dog : Animal, Pet { }  // ❌ 不允許多重繼承

// 2. 緊密耦合
class Parent
{
    protected int internalValue;
    
    public void DoSomething()
    {
        internalValue = 10;
    }
}

class Child : Parent
{
    // 子類別依賴父類別的內部實作
    public void UseParentValue()
    {
        Console.WriteLine(internalValue);  // 緊密耦合
    }
}

// 3. 脆弱基底類別問題
class Base
{
    public virtual void Method()
    {
        Console.WriteLine("Base");
    }
}

class Derived : Base
{
    public override void Method()
    {
        base.Method();  // 依賴父類別實作
        Console.WriteLine("Derived");
    }
}
// 如果 Base.Method() 改變，Derived 可能會壞掉
```

### 🎯 何時使用繼承

```
✅ 使用繼承：
- 有明確的 "is-a" 關係（狗「是一種」動物）
- 子類別是父類別的特殊化版本
- 需要多型行為
- 共享大量程式碼和行為

❌ 避免繼承（考慮組合）：
- 只是想重用某些程式碼
- 沒有 "is-a" 關係（汽車「有一個」引擎，不是「是一種」引擎）
- 需要多個父類別的功能
- 類別階層可能經常變動
```

---

## 7. 繼承層次設計

### 📝 良好的繼承設計

```csharp
// 抽象基底類別
abstract class Shape
{
    public string Color { get; set; }
    
    // 抽象方法（強制子類別實作）
    public abstract double CalculateArea();
    public abstract double CalculatePerimeter();
    
    // 虛擬方法（可選覆寫）
    public virtual void Draw()
    {
        Console.WriteLine($"繪製 {Color} 的圖形");
    }
}

class Circle : Shape
{
    public double Radius { get; set; }
    
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
    
    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
    
    public override void Draw()
    {
        base.Draw();
        Console.WriteLine($"圓形，半徑: {Radius}");
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public override double CalculateArea()
    {
        return Width * Height;
    }
    
    public override double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }
}
```

### 💻 多層繼承

```csharp
// 三層繼承
class LivingThing
{
    public bool IsAlive { get; set; } = true;
    
    public virtual void Breathe()
    {
        Console.WriteLine("呼吸中...");
    }
}

class Animal : LivingThing
{
    public string Name { get; set; }
    
    public virtual void Move()
    {
        Console.WriteLine("移動中...");
    }
}

class Mammal : Animal
{
    public double BodyTemperature { get; set; } = 37.0;
    
    public void ProduceMilk()
    {
        Console.WriteLine("產生乳汁");
    }
}

class Dog : Mammal
{
    public void Bark()
    {
        Console.WriteLine("汪汪叫");
    }
}

// Dog 繼承了所有祖先的成員
Dog dog = new Dog { Name = "小黑" };
dog.Breathe();      // 來自 LivingThing
dog.Move();         // 來自 Animal
dog.ProduceMilk();  // 來自 Mammal
dog.Bark();         // Dog 自己的
```

### 🎯 組合 vs 繼承

```csharp
// ❌ 不好的設計（濫用繼承）
class Employee : ArrayList  // Employee 不是 ArrayList！
{
    public string Name { get; set; }
}

// ✅ 好的設計（使用組合）
class Employee
{
    public string Name { get; set; }
    private List<string> skills = new List<string>();  // 組合
    
    public void AddSkill(string skill)
    {
        skills.Add(skill);
    }
    
    public string[] GetSkills()
    {
        return skills.ToArray();
    }
}
```

---

## 8. 實務應用範例

### 🎯 動物園管理系統

```csharp
// 基底類別
class Animal
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Species { get; protected set; }
    
    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    public virtual void Eat()
    {
        Console.WriteLine($"{Name} 正在吃東西");
    }
    
    public virtual void Sleep()
    {
        Console.WriteLine($"{Name} 正在睡覺");
    }
    
    public virtual void MakeSound()
    {
        Console.WriteLine($"{Name} 發出聲音");
    }
    
    public virtual void Move()
    {
        Console.WriteLine($"{Name} 正在移動");
    }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n動物資訊:");
        Console.WriteLine($"名字: {Name}");
        Console.WriteLine($"年齡: {Age}");
        Console.WriteLine($"種類: {Species}");
    }
}

// 衍生類別 - 狗
class Dog : Animal
{
    public string Breed { get; set; }
    
    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
        Species = "犬科";
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 汪汪汪！");
    }
    
    public override void Move()
    {
        Console.WriteLine($"{Name} 正在奔跑");
    }
    
    public void Fetch()
    {
        Console.WriteLine($"{Name} 正在撿球");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"品種: {Breed}");
    }
}

// 衍生類別 - 貓
class Cat : Animal
{
    public bool IsIndoor { get; set; }
    
    public Cat(string name, int age, bool isIndoor) : base(name, age)
    {
        IsIndoor = isIndoor;
        Species = "貓科";
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 喵喵喵~");
    }
    
    public override void Move()
    {
        Console.WriteLine($"{Name} 優雅地走動");
    }
    
    public void Scratch()
    {
        Console.WriteLine($"{Name} 正在磨爪子");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"室內貓: {(IsIndoor ? "是" : "否")}");
    }
}

// 衍生類別 - 鳥
class Bird : Animal
{
    public double WingSpan { get; set; }
    
    public Bird(string name, int age, double wingSpan) : base(name, age)
    {
        WingSpan = wingSpan;
        Species = "鳥類";
    }
    
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} 啾啾啾！");
    }
    
    public override void Move()
    {
        Console.WriteLine($"{Name} 正在飛翔");
    }
    
    public void Fly()
    {
        Console.WriteLine($"{Name} 展開 {WingSpan}cm 的翅膀飛行");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"翼展: {WingSpan}cm");
    }
}

// 使用
Dog dog = new Dog("小黑", 3, "拉布拉多");
Cat cat = new Cat("小花", 2, true);
Bird bird = new Bird("小白", 1, 30.5);

// 多型陣列
Animal[] animals = { dog, cat, bird };

foreach (Animal animal in animals)
{
    animal.DisplayInfo();
    animal.MakeSound();
    animal.Move();
    Console.WriteLine();
}
```

### 🎯 員工管理系統

```csharp
abstract class Employee
{
    public string EmployeeId { get; set; }
    public string Name { get; set; }
    public decimal BaseSalary { get; set; }
    public DateTime HireDate { get; set; }
    
    public Employee(string id, string name, decimal baseSalary)
    {
        EmployeeId = id;
        Name = name;
        BaseSalary = baseSalary;
        HireDate = DateTime.Now;
    }
    
    // 抽象方法（每種員工計算薪資方式不同）
    public abstract decimal CalculateSalary();
    
    // 虛擬方法
    public virtual void Work()
    {
        Console.WriteLine($"{Name} 正在工作");
    }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n員工編號: {EmployeeId}");
        Console.WriteLine($"姓名: {Name}");
        Console.WriteLine($"基本薪資: ${BaseSalary}");
        Console.WriteLine($"實際薪資: ${CalculateSalary()}");
    }
}

class FullTimeEmployee : Employee
{
    public decimal Bonus { get; set; }
    
    public FullTimeEmployee(string id, string name, decimal baseSalary) 
        : base(id, name, baseSalary)
    {
    }
    
    public override decimal CalculateSalary()
    {
        return BaseSalary + Bonus;
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"獎金: ${Bonus}");
        Console.WriteLine("類型: 全職員工");
    }
}

class PartTimeEmployee : Employee
{
    public int HoursWorked { get; set; }
    public decimal HourlyRate { get; set; }
    
    public PartTimeEmployee(string id, string name, decimal hourlyRate)
        : base(id, name, 0)
    {
        HourlyRate = hourlyRate;
    }
    
    public override decimal CalculateSalary()
    {
        return HoursWorked * HourlyRate;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"\n員工編號: {EmployeeId}");
        Console.WriteLine($"姓名: {Name}");
        Console.WriteLine($"時薪: ${HourlyRate}");
        Console.WriteLine($"工時: {HoursWorked}小時");
        Console.WriteLine($"薪資: ${CalculateSalary()}");
        Console.WriteLine("類型: 兼職員工");
    }
}

class Manager : FullTimeEmployee
{
    public int TeamSize { get; set; }
    public decimal ManagementBonus { get; set; }
    
    public Manager(string id, string name, decimal baseSalary)
        : base(id, name, baseSalary)
    {
    }
    
    public override decimal CalculateSalary()
    {
        return base.CalculateSalary() + ManagementBonus;
    }
    
    public override void Work()
    {
        base.Work();
        Console.WriteLine($"{Name} 正在管理 {TeamSize} 人的團隊");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"管理人數: {TeamSize}");
        Console.WriteLine($"管理獎金: ${ManagementBonus}");
        Console.WriteLine("類型: 經理");
    }
}

// 使用
List<Employee> employees = new List<Employee>
{
    new FullTimeEmployee("E001", "張三", 50000) { Bonus = 5000 },
    new PartTimeEmployee("E002", "李四", 200) { HoursWorked = 80 },
    new Manager("M001", "王五", 80000) { Bonus = 10000, TeamSize = 5, ManagementBonus = 15000 }
};

foreach (Employee emp in employees)
{
    emp.DisplayInfo();
    emp.Work();
}

decimal totalSalary = 0;
foreach (Employee emp in employees)
{
    totalSalary += emp.CalculateSalary();
}
Console.WriteLine($"\n總薪資支出: ${totalSalary}");
```

---

## 9. 最佳實踐

### 📝 設計原則

```csharp
// ✅ 1. 使用 "is-a" 關係
class Dog : Animal { }  // Dog IS-A Animal ✅

// ❌ 避免不當繼承
class Car : Engine { }  // Car IS-A Engine ❌ (應該用組合)

// ✅ 2. 基底類別應該是通用的
class Shape { }
class Circle : Shape { }
class Rectangle : Shape { }

// ✅ 3. 保持繼承層次淺（通常不超過3層）
class A { }
class B : A { }
class C : B { }  // 3層還可以
// class D : C { }  // 避免太深

// ✅ 4. 使用抽象類別作為基底
abstract class Animal
{
    public abstract void MakeSound();  // 強制實作
}

// ✅ 5. 保護不變性
class BaseClass
{
    private int value;  // private 保護
    
    protected int GetValue()  // protected 允許子類別存取
    {
        return value;
    }
}
```

### 💻 命名慣例

```csharp
// 基底類別通常較抽象
class Vehicle { }
class Animal { }
class Shape { }

// 衍生類別較具體
class Car : Vehicle { }
class Dog : Animal { }
class Circle : Shape { }

// 抽象類別可使用 Base 或 Abstract 前綴
abstract class BaseRepository { }
abstract class AbstractFactory { }
```

### 🎯 繼承檢查清單

```
✅ 繼承設計檢查：

關係檢查：
□ 子類別真的「是一種」父類別嗎？
□ 還是只是想重用程式碼？（考慮組合）

設計檢查：
□ 繼承層次是否合理（不超過3-4層）？
□ 基底類別的改變會影響所有子類別嗎？
□ 是否正確使用 virtual/abstract？

封裝檢查：
□ protected 成員真的需要給子類別存取嗎？
□ 是否暴露了太多實作細節？

多型檢查：
□ 是否利用了多型的優勢？
□ 可以用基底類別參考呼叫嗎？
```

---

## 🎯 重點整理

### 繼承語法速查

```csharp
// 基本繼承
class Child : Parent { }

// 呼叫基底建構子
public Child(int x) : base(x) { }

// 覆寫方法
public override void Method() { }

// 呼叫基底方法
base.Method();

// 存取基底成員
base.fieldName
```

### 關鍵字總結

| 關鍵字 | 說明 | 範例 |
|--------|------|------|
| `:` | 繼承 | `class Dog : Animal` |
| `base` | 存取基底類別 | `base.Method()` |
| `virtual` | 可覆寫 | `public virtual void M()` |
| `override` | 覆寫 | `public override void M()` |
| `abstract` | 抽象 | `public abstract void M()` |
| `sealed` | 密封 | `public sealed override void M()` |
| `new` | 隱藏 | `public new void M()` |

### 存取層級繼承

```
成員可見性（從高到低）：
public      ↓ 繼承後仍是 public
↓
protected   ↓ 繼承後仍是 protected
↓
internal    ↓ 同組件可見
↓
private     ✗ 不能被繼承存取
```

---

## 📝 練習題

### 練習 1：建立交通工具繼承系統
設計一個交通工具類別階層，包含汽車、機車、腳踏車。

<details>
<summary>💡 參考答案</summary>

```csharp
abstract class Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    
    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }
    
    public abstract void Start();
    public abstract void Stop();
    public abstract double CalculateFuelEfficiency();
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n{Brand} {Model} ({Year})");
    }
}

class Car : Vehicle
{
    public int Doors { get; set; }
    public double EngineSize { get; set; }
    
    public Car(string brand, string model, int year, int doors, double engineSize)
        : base(brand, model, year)
    {
        Doors = doors;
        EngineSize = engineSize;
    }
    
    public override void Start()
    {
        Console.WriteLine($"{Brand} {Model} 發動引擎");
    }
    
    public override void Stop()
    {
        Console.WriteLine($"{Brand} {Model} 熄火");
    }
    
    public override double CalculateFuelEfficiency()
    {
        return 15.0 - (EngineSize * 2);  // 簡化計算
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"車門數: {Doors}");
        Console.WriteLine($"引擎: {EngineSize}L");
        Console.WriteLine($"油耗: {CalculateFuelEfficiency()}km/L");
    }
}

class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }
    public int EngineCC { get; set; }
    
    public Motorcycle(string brand, string model, int year, int engineCC)
        : base(brand, model, year)
    {
        EngineCC = engineCC;
    }
    
    public override void Start()
    {
        Console.WriteLine($"{Brand} {Model} 啟動");
    }
    
    public override void Stop()
    {
        Console.WriteLine($"{Brand} {Model} 停止");
    }
    
    public override double CalculateFuelEfficiency()
    {
        return 40.0 - (EngineCC / 50.0);
    }
    
    public void Wheelie()
    {
        Console.WriteLine("翹孤輪！");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"排氣量: {EngineCC}cc");
        Console.WriteLine($"邊車: {(HasSidecar ? "有" : "無")}");
        Console.WriteLine($"油耗: {CalculateFuelEfficiency()}km/L");
    }
}

class Bicycle : Vehicle
{
    public int Gears { get; set; }
    public string Type { get; set; }
    
    public Bicycle(string brand, string model, int year, int gears, string type)
        : base(brand, model, year)
    {
        Gears = gears;
        Type = type;
    }
    
    public override void Start()
    {
        Console.WriteLine($"{Brand} {Model} 開始踩踏");
    }
    
    public override void Stop()
    {
        Console.WriteLine($"{Brand} {Model} 停止");
    }
    
    public override double CalculateFuelEfficiency()
    {
        return 0;  // 不需要燃料
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"變速: {Gears}速");
        Console.WriteLine($"類型: {Type}");
        Console.WriteLine("燃料: 人力");
    }
}

// 測試
Vehicle[] vehicles = 
{
    new Car("Toyota", "Camry", 2024, 4, 2.5),
    new Motorcycle("Yamaha", "R1", 2023, 1000),
    new Bicycle("Giant", "Escape", 2024, 21, "公路車")
};

foreach (Vehicle vehicle in vehicles)
{
    vehicle.DisplayInfo();
    vehicle.Start();
    vehicle.Stop();
}
```
</details>

### 練習 2：建立圖書館系統
建立書籍類別階層，包含一般書、教科書、雜誌。

<details>
<summary>💡 參考答案</summary>

```csharp
abstract class LibraryItem
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Publisher { get; set; }
    public int PublicationYear { get; set; }
    public bool IsBorrowed { get; protected set; }
    
    public LibraryItem(string id, string title, string publisher, int year)
    {
        Id = id;
        Title = title;
        Publisher = publisher;
        PublicationYear = year;
        IsBorrowed = false;
    }
    
    public abstract int GetBorrowPeriod();
    
    public virtual bool Borrow()
    {
        if (IsBorrowed)
        {
            Console.WriteLine($"《{Title}》已被借出");
            return false;
        }
        
        IsBorrowed = true;
        Console.WriteLine($"借閱《{Title}》成功，借閱期限: {GetBorrowPeriod()}天");
        return true;
    }
    
    public virtual void Return()
    {
        if (!IsBorrowed)
        {
            Console.WriteLine($"《{Title}》未被借出");
            return;
        }
        
        IsBorrowed = false;
        Console.WriteLine($"歸還《{Title}》成功");
    }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\nID: {Id}");
        Console.WriteLine($"標題: {Title}");
        Console.WriteLine($"出版社: {Publisher}");
        Console.WriteLine($"出版年份: {PublicationYear}");
        Console.WriteLine($"狀態: {(IsBorrowed ? "已借出" : "可借閱")}");
    }
}

class Book : LibraryItem
{
    public string Author { get; set; }
    public string ISBN { get; set; }
    public int Pages { get; set; }
    
    public Book(string id, string title, string author, string publisher, int year, string isbn)
        : base(id, title, publisher, year)
    {
        Author = author;
        ISBN = isbn;
    }
    
    public override int GetBorrowPeriod()
    {
        return 14;  // 一般書籍14天
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"作者: {Author}");
        Console.WriteLine($"ISBN: {ISBN}");
        Console.WriteLine("類型: 一般書籍");
    }
}

class TextBook : Book
{
    public string Subject { get; set; }
    public int Edition { get; set; }
    
    public TextBook(string id, string title, string author, string publisher, int year, string isbn, string subject, int edition)
        : base(id, title, author, publisher, year, isbn)
    {
        Subject = subject;
        Edition = edition;
    }
    
    public override int GetBorrowPeriod()
    {
        return 30;  // 教科書30天
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"科目: {Subject}");
        Console.WriteLine($"版本: 第{Edition}版");
        Console.WriteLine("類型: 教科書");
    }
}

class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }
    public string Month { get; set; }
    
    public Magazine(string id, string title, string publisher, int year, int issueNumber, string month)
        : base(id, title, publisher, year)
    {
        IssueNumber = issueNumber;
        Month = month;
    }
    
    public override int GetBorrowPeriod()
    {
        return 7;  // 雜誌7天
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"期數: 第{IssueNumber}期");
        Console.WriteLine($"月份: {Month}");
        Console.WriteLine("類型: 雜誌");
    }
}

// 測試
LibraryItem[] items = 
{
    new Book("B001", "C# 程式設計", "張三", "出版社A", 2024, "978-1234567890"),
    new TextBook("T001", "資料結構", "李四", "出版社B", 2023, "978-0987654321", "電腦科學", 5),
    new Magazine("M001", "科技月刊", "出版社C", 2024, 123, "12月")
};

foreach (LibraryItem item in items)
{
    item.DisplayInfo();
    item.Borrow();
}

Console.WriteLine("\n--- 歸還 ---");
items[0].Return();
```
</details>

### 練習 3：建立銀行帳戶系統
建立不同類型的銀行帳戶（儲蓄、支票、信用卡）。

<details>
<summary>💡 參考答案</summary>

```csharp
abstract class BankAccount
{
    public string AccountNumber { get; protected set; }
    public string AccountHolder { get; set; }
    protected decimal balance;
    
    public decimal Balance
    {
        get { return balance; }
        protected set { balance = value; }
    }
    
    public BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
    {
        AccountNumber = accountNumber;
        AccountHolder = accountHolder;
        balance = initialBalance >= 0 ? initialBalance : 0;
    }
    
    public abstract bool Withdraw(decimal amount);
    public abstract decimal CalculateInterest();
    
    public virtual void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"存款 ${amount}，餘額: ${balance}");
        }
    }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n帳號: {AccountNumber}");
        Console.WriteLine($"戶名: {AccountHolder}");
        Console.WriteLine($"餘額: ${balance}");
    }
}

class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; set; }
    public int WithdrawalsThisMonth { get; private set; }
    private const int MAX_FREE_WITHDRAWALS = 3;
    
    public SavingsAccount(string accountNumber, string accountHolder, decimal initialBalance, decimal interestRate)
        : base(accountNumber, accountHolder, initialBalance)
    {
        InterestRate = interestRate;
    }
    
    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("金額必須大於 0");
            return false;
        }
        
        decimal fee = WithdrawalsThisMonth >= MAX_FREE_WITHDRAWALS ? 5 : 0;
        decimal totalAmount = amount + fee;
        
        if (totalAmount > balance)
        {
            Console.WriteLine("餘額不足");
            return false;
        }
        
        balance -= totalAmount;
        WithdrawalsThisMonth++;
        
        if (fee > 0)
        {
            Console.WriteLine($"提款 ${amount}，手續費 ${fee}，餘額: ${balance}");
        }
        else
        {
            Console.WriteLine($"提款 ${amount}，餘額: ${balance}");
        }
        
        return true;
    }
    
    public override decimal CalculateInterest()
    {
        return balance * InterestRate;
    }
    
    public void AddInterest()
    {
        decimal interest = CalculateInterest();
        balance += interest;
        Console.WriteLine($"新增利息 ${interest}，餘額: ${balance}");
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"利率: {InterestRate * 100}%");
        Console.WriteLine($"本月提款次數: {WithdrawalsThisMonth}");
        Console.WriteLine("類型: 儲蓄帳戶");
    }
}

class CheckingAccount : BankAccount
{
    public decimal OverdraftLimit { get; set; }
    
    public CheckingAccount(string accountNumber, string accountHolder, decimal initialBalance, decimal overdraftLimit)
        : base(accountNumber, accountHolder, initialBalance)
    {
        OverdraftLimit = overdraftLimit;
    }
    
    public override bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("金額必須大於 0");
            return false;
        }
        
        if (balance - amount < -OverdraftLimit)
        {
            Console.WriteLine($"超過透支額度（${OverdraftLimit}）");
            return false;
        }
        
        balance -= amount;
        Console.WriteLine($"提款 ${amount}，餘額: ${balance}");
        
        if (balance < 0)
        {
            Console.WriteLine($"警告: 帳戶透支 ${-balance}");
        }
        
        return true;
    }
    
    public override decimal CalculateInterest()
    {
        return 0;  // 支票帳戶無利息
    }
    
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"透支額度: ${OverdraftLimit}");
        Console.WriteLine("類型: 支票帳戶");
    }
}

class CreditCardAccount : BankAccount
{
    public decimal CreditLimit { get; set; }
    public decimal APR { get; set; }  // 年利率
    
    public decimal AvailableCredit => CreditLimit + balance;
    
    public CreditCardAccount(string accountNumber, string accountHolder, decimal creditLimit, decimal apr)
        : base(accountNumber, accountHolder, 0)
    {
        CreditLimit = creditLimit;
        APR = apr;
    }
    
    public override bool Withdraw(decimal amount)
    {
        // 信用卡是"消費"
        if (amount <= 0)
        {
            Console.WriteLine("金額必須大於 0");
            return false;
        }
        
        if (amount > AvailableCredit)
        {
            Console.WriteLine($"超過信用額度（可用: ${AvailableCredit}）");
            return false;
        }
        
        balance -= amount;
        Console.WriteLine($"消費 ${amount}，欠款: ${-balance}，可用額度: ${AvailableCredit}");
        return true;
    }
    
    public override void Deposit(decimal amount)
    {
        // 信用卡的存款是"還款"
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"還款 ${amount}，欠款: ${-balance}，可用額度: ${AvailableCredit}");
        }
    }
    
    public override decimal CalculateInterest()
    {
        if (balance >= 0)
            return 0;
        
        return -balance * (APR / 12);  // 月利息
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"\n卡號: {AccountNumber}");
        Console.WriteLine($"持卡人: {AccountHolder}");
        Console.WriteLine($"欠款: ${-balance}");
        Console.WriteLine($"信用額度: ${CreditLimit}");
        Console.WriteLine($"可用額度: ${AvailableCredit}");
        Console.WriteLine($"年利率: {APR * 100}%");
        Console.WriteLine("類型: 信用卡");
    }
}

// 測試
BankAccount[] accounts = 
{
    new SavingsAccount("SAV001", "張三", 10000, 0.02m),
    new CheckingAccount("CHK001", "李四", 5000, 1000),
    new CreditCardAccount("CC001", "王五", 50000, 0.18m)
};

foreach (BankAccount account in accounts)
{
    account.DisplayInfo();
}

// 測試各種操作
Console.WriteLine("\n--- 測試操作 ---");
accounts[0].Withdraw(1000);
((SavingsAccount)accounts[0]).AddInterest();

accounts[1].Withdraw(6000);  // 測試透支

accounts[2].Withdraw(1000);  // 消費
accounts[2].Deposit(500);    // 還款
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ 繼承的概念與語法
✅ base 關鍵字的使用
✅ 方法覆寫（virtual、override）
✅ 多型的應用
✅ 繼承層次設計
✅ 最佳實踐

**建議接下來學習：**
- [04_Polymorphism.cs](04_Polymorphism.cs) - 多型
- [05_Interfaces.cs](05_Interfaces.cs) - 介面
- [深入學習_SOLID原則.md](深入學習_SOLID原則.md) - LSP 里氏替換原則

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 繼承](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/object-oriented/inheritance)
- [Microsoft C# 文件 - 多型](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/object-oriented/polymorphism)
- [繼承 vs 組合](https://learn.microsoft.com/zh-tw/dotnet/standard/design-guidelines/choosing-between-class-and-struct)

---

**📌 提示**：建議實際執行 [03_Inheritance.cs](03_Inheritance.cs) 並嘗試練習題以加深理解！繼承是物件導向的核心，配合多型使用威力更強大！
