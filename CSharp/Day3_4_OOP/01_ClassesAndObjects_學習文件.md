# C# 類別與物件 - 初學者學習文件

## 📚 課程概述
本文件將引導您進入物件導向程式設計（OOP）的世界。您將學習如何定義類別、建立物件、使用屬性和方法，以及理解封裝的基本概念。這是學習 C# 物件導向程式設計的第一步。

---

## 📖 目錄
1. [物件導向程式設計概念](#1-物件導向程式設計概念)
2. [類別與物件](#2-類別與物件)
3. [欄位與屬性](#3-欄位與屬性)
4. [建構子](#4-建構子)
5. [方法](#5-方法)
6. [方法多載](#6-方法多載)
7. [靜態成員](#7-靜態成員)
8. [this 關鍵字](#8-this-關鍵字)
9. [實務應用範例](#9-實務應用範例)
10. [重點整理](#-重點整理)
11. [練習題](#-練習題)

---

## 1. 物件導向程式設計概念

### 📝 什麼是 OOP？
物件導向程式設計（Object-Oriented Programming, OOP）是一種程式設計範式，將現實世界的事物抽象化為**物件**，每個物件都有：
- **屬性（Properties）**：描述物件的特徵
- **方法（Methods）**：定義物件的行為

### 🎯 OOP 四大支柱

| 概念 | 說明 | 範例 |
|------|------|------|
| **封裝（Encapsulation）** | 隱藏內部實作細節 | 私有欄位 + 公開屬性 |
| **繼承（Inheritance）** | 子類別繼承父類別特性 | Student 繼承 Person |
| **多型（Polymorphism）** | 相同介面，不同實作 | 方法覆寫 |
| **抽象（Abstraction）** | 只顯示必要資訊 | 抽象類別、介面 |

### 💡 為什麼使用 OOP？

```csharp
// ❌ 程序式寫法（不易維護）
string personName = "張三";
int personAge = 25;
void IntroducePerson()
{
    Console.WriteLine($"我是 {personName}，{personAge} 歲");
}

// ✅ 物件導向寫法（結構清晰）
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    public void Introduce()
    {
        Console.WriteLine($"我是 {Name}，{Age} 歲");
    }
}

Person person = new Person { Name = "張三", Age = 25 };
person.Introduce();
```

---

## 2. 類別與物件

### 📝 基本概念
- **類別（Class）**：物件的**藍圖**或**模板**，定義物件的結構
- **物件（Object）**：類別的**實例**，實際存在的個體

**比喻**：
- 類別 = 房屋設計圖
- 物件 = 實際建造的房屋

### 📐 定義類別

```csharp
// 類別定義
class Person
{
    // 欄位（內部使用）
    private string name;
    private int age;
    
    // 屬性（外部存取）
    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    
    public int Age
    {
        get { return age; }
        set { age = value; }
    }
    
    // 方法
    public void Introduce()
    {
        Console.WriteLine($"我是 {name}，{age} 歲");
    }
}
```

### 💻 建立物件

```csharp
// 方法 1：分步驟建立
Person person1 = new Person();
person1.Name = "張三";
person1.Age = 25;

// 方法 2：物件初始化器（C# 3.0+）
Person person2 = new Person
{
    Name = "李四",
    Age = 30
};

// 方法 3：使用 var（隱式型別）
var person3 = new Person
{
    Name = "王五",
    Age = 28
};

// 呼叫方法
person1.Introduce();  // 我是 張三，25 歲
person2.Introduce();  // 我是 李四，30 歲
```

### 🎯 多個物件

```csharp
// 每個物件都是獨立的實例
Person person1 = new Person { Name = "Alice", Age = 25 };
Person person2 = new Person { Name = "Bob", Age = 30 };
Person person3 = new Person { Name = "Charlie", Age = 28 };

person1.Introduce();  // 我是 Alice，25 歲
person2.Introduce();  // 我是 Bob，30 歲
person3.Introduce();  // 我是 Charlie，28 歲

// 修改其中一個不影響其他
person1.Age = 26;
Console.WriteLine(person1.Age);  // 26
Console.WriteLine(person2.Age);  // 30（不受影響）
```

---

## 3. 欄位與屬性

### 📝 欄位（Fields）
欄位是類別內部的變數，通常設為 **private**。

```csharp
class Person
{
    // 私有欄位（建議使用 camelCase）
    private string name;
    private int age;
    private double salary;
}
```

### 📝 屬性（Properties）
屬性提供對欄位的**受控存取**，可以加入驗證邏輯。

#### 完整屬性

```csharp
class Person
{
    private int age;
    
    // 完整屬性（有驗證邏輯）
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
}

// 使用
Person person = new Person();
person.Age = 25;   // ✅ 有效
person.Age = 150;  // ❌ 會顯示錯誤訊息
```

#### 自動屬性

```csharp
class Person
{
    // 自動實作屬性（簡化寫法）
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}

// 編譯器會自動建立私有欄位
```

#### 唯讀屬性

```csharp
class Student
{
    // 只有 get，沒有 set（唯讀）
    public string StudentId { get; }
    
    public Student(string id)
    {
        StudentId = id;  // 只能在建構子中設定
    }
}

Student student = new Student("S001");
Console.WriteLine(student.StudentId);  // S001
// student.StudentId = "S002";  // ❌ 編譯錯誤
```

#### 唯寫屬性（少用）

```csharp
class Security
{
    private string password;
    
    // 只有 set，沒有 get（唯寫）
    public string Password
    {
        set { password = value; }
    }
}
```

### 🎯 屬性的優點

```csharp
class BankAccount
{
    private decimal balance;
    
    // ✅ 使用屬性：可以加入驗證
    public decimal Balance
    {
        get { return balance; }
        set
        {
            if (value >= 0)
                balance = value;
            else
                throw new ArgumentException("餘額不能為負");
        }
    }
    
    // ❌ 直接使用公開欄位：無法控制
    // public decimal balance;
}
```

### 🎯 屬性初始化器（C# 6.0+）

```csharp
class Configuration
{
    // 自動屬性 + 預設值
    public string Theme { get; set; } = "Light";
    public int Timeout { get; set; } = 30;
    public bool EnableLogging { get; set; } = true;
}

Config config = new Config();
Console.WriteLine(config.Theme);  // Light
```

---

## 4. 建構子

### 📝 基本概念
建構子是**建立物件時自動呼叫**的特殊方法，用於初始化物件。

### 📐 特性
- 名稱與類別名稱相同
- 沒有回傳型別（連 void 都不用）
- 可以多載（不同參數）

### 💻 預設建構子

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // 預設建構子（無參數）
    public Person()
    {
        Name = "未命名";
        Age = 0;
        Console.WriteLine("預設建構子被呼叫");
    }
}

Person person = new Person();  // 預設建構子被呼叫
Console.WriteLine(person.Name);  // 未命名
```

### 💻 參數化建構子

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // 參數化建構子
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
        Console.WriteLine($"建立了 {name}，{age} 歲");
    }
}

Person person = new Person("張三", 25);
// 輸出: 建立了 張三，25 歲
```

### 💻 建構子多載

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    
    // 建構子 1：無參數
    public Person()
    {
        Name = "未命名";
        Age = 0;
    }
    
    // 建構子 2：姓名和年齡
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    // 建構子 3：姓名、年齡和 Email
    public Person(string name, int age, string email)
    {
        Name = name;
        Age = age;
        Email = email;
    }
}

// 使用不同建構子
Person p1 = new Person();
Person p2 = new Person("張三", 25);
Person p3 = new Person("李四", 30, "lee@example.com");
```

### 💻 建構子鏈接（this）

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
    
    // 主要建構子
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
        Console.WriteLine($"主建構子: {name}, {age}");
    }
    
    // 呼叫其他建構子（使用 this）
    public Person(string name, int age, string email) : this(name, age)
    {
        Email = email;
        Console.WriteLine($"Email 已設定: {email}");
    }
}

Person person = new Person("張三", 25, "zhang@example.com");
// 輸出:
// 主建構子: 張三, 25
// Email 已設定: zhang@example.com
```

### 🎯 私有建構子（單例模式）

```csharp
class Singleton
{
    private static Singleton instance;
    
    // 私有建構子（防止外部建立）
    private Singleton()
    {
        Console.WriteLine("單例物件建立");
    }
    
    // 公開方法取得實例
    public static Singleton GetInstance()
    {
        if (instance == null)
        {
            instance = new Singleton();
        }
        return instance;
    }
}

// 使用
Singleton s1 = Singleton.GetInstance();
Singleton s2 = Singleton.GetInstance();
// s1 和 s2 是同一個物件
```

---

## 5. 方法

### 📝 基本概念
方法定義物件的**行為**或**功能**。

### 📐 語法結構

```csharp
存取修飾詞 回傳型別 方法名稱(參數列表)
{
    // 方法主體
    return 值;  // 如果有回傳型別
}
```

### 💻 無回傳值方法（void）

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // 無參數、無回傳值
    public void Introduce()
    {
        Console.WriteLine($"我是 {Name}，{Age} 歲");
    }
    
    // 有參數、無回傳值
    public void Greet(string otherName)
    {
        Console.WriteLine($"{Name}: 你好，{otherName}！");
    }
    
    // 多個參數
    public void SetInfo(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

// 使用
Person person = new Person { Name = "張三", Age = 25 };
person.Introduce();           // 我是 張三，25 歲
person.Greet("李四");         // 張三: 你好，李四！
person.SetInfo("王五", 30);
```

### 💻 有回傳值方法

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    
    // 回傳 int
    public int CalculateYearOfBirth()
    {
        return DateTime.Now.Year - Age;
    }
    
    // 回傳 string
    public string GetFullInfo()
    {
        return $"{Name} ({Age} 歲)";
    }
    
    // 回傳 bool
    public bool IsAdult()
    {
        return Age >= 18;
    }
}

// 使用
Person person = new Person { Name = "張三", Age = 25 };

int birthYear = person.CalculateYearOfBirth();
Console.WriteLine($"出生年份: {birthYear}");

string info = person.GetFullInfo();
Console.WriteLine(info);  // 張三 (25 歲)

if (person.IsAdult())
{
    Console.WriteLine("已成年");
}
```

### 🎯 表達式主體方法（C# 6.0+）

```csharp
class Calculator
{
    // 傳統寫法
    public int Add(int a, int b)
    {
        return a + b;
    }
    
    // 表達式主體（簡化寫法）
    public int Subtract(int a, int b) => a - b;
    public int Multiply(int a, int b) => a * b;
    public double Divide(int a, int b) => (double)a / b;
}
```

### 🎯 參數種類

```csharp
class ParameterDemo
{
    // 值參數（預設）
    public void ByValue(int x)
    {
        x = 100;  // 不影響外部
    }
    
    // ref 參數（參考傳遞，必須先初始化）
    public void ByRef(ref int x)
    {
        x = 100;  // 會影響外部
    }
    
    // out 參數（必須賦值）
    public void ByOut(out int x)
    {
        x = 100;  // 必須在方法內賦值
    }
    
    // 選擇性參數（預設值）
    public void Greet(string name, string greeting = "你好")
    {
        Console.WriteLine($"{greeting}, {name}!");
    }
    
    // params 參數（可變數量）
    public int Sum(params int[] numbers)
    {
        int total = 0;
        foreach (int num in numbers)
        {
            total += num;
        }
        return total;
    }
}

// 使用
ParameterDemo demo = new ParameterDemo();

// 值參數
int a = 10;
demo.ByValue(a);
Console.WriteLine(a);  // 10（未改變）

// ref 參數
int b = 10;
demo.ByRef(ref b);
Console.WriteLine(b);  // 100（已改變）

// out 參數
demo.ByOut(out int c);
Console.WriteLine(c);  // 100

// 選擇性參數
demo.Greet("張三");           // 你好, 張三!
demo.Greet("李四", "早安");   // 早安, 李四!

// params 參數
int sum1 = demo.Sum(1, 2, 3);           // 6
int sum2 = demo.Sum(1, 2, 3, 4, 5);     // 15
```

---

## 6. 方法多載

### 📝 基本概念
方法多載（Method Overloading）允許在同一個類別中定義**多個同名方法**，但**參數不同**。

### 📐 多載規則
方法簽章（Signature）必須不同：
- ✅ 參數**數量**不同
- ✅ 參數**型別**不同
- ✅ 參數**順序**不同
- ❌ 只有回傳型別不同（不允許）

### 💻 基本範例

```csharp
class Student
{
    public string Name { get; set; }
    
    // 多載 1：無參數
    public void Study()
    {
        Console.WriteLine($"{Name} 正在學習...");
    }
    
    // 多載 2：一個參數
    public void Study(string subject)
    {
        Console.WriteLine($"{Name} 正在學習 {subject}");
    }
    
    // 多載 3：兩個參數
    public void Study(string subject, int hours)
    {
        Console.WriteLine($"{Name} 學習 {subject} {hours} 小時");
    }
}

// 使用
Student student = new Student { Name = "張三" };
student.Study();              // 張三 正在學習...
student.Study("數學");        // 張三 正在學習 數學
student.Study("英文", 2);     // 張三 學習 英文 2 小時
```

### 🎯 不同型別的多載

```csharp
class Printer
{
    public void Print(int value)
    {
        Console.WriteLine($"整數: {value}");
    }
    
    public void Print(double value)
    {
        Console.WriteLine($"浮點數: {value:F2}");
    }
    
    public void Print(string value)
    {
        Console.WriteLine($"字串: {value}");
    }
    
    public void Print(bool value)
    {
        Console.WriteLine($"布林: {value}");
    }
}

// 使用
Printer printer = new Printer();
printer.Print(42);        // 整數: 42
printer.Print(3.14);      // 浮點數: 3.14
printer.Print("Hello");   // 字串: Hello
printer.Print(true);      // 布林: True
```

### 🎯 實用範例：計算機

```csharp
class Calculator
{
    // 兩數相加
    public int Add(int a, int b)
    {
        return a + b;
    }
    
    // 三數相加
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }
    
    // 浮點數相加
    public double Add(double a, double b)
    {
        return a + b;
    }
    
    // 陣列相加
    public int Add(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}

// 使用
Calculator calc = new Calculator();
Console.WriteLine(calc.Add(1, 2));           // 3
Console.WriteLine(calc.Add(1, 2, 3));        // 6
Console.WriteLine(calc.Add(1.5, 2.5));       // 4.0
Console.WriteLine(calc.Add(1, 2, 3, 4, 5));  // 15
```

---

## 7. 靜態成員

### 📝 基本概念
- **靜態成員**屬於**類別本身**，而非物件實例
- 可以直接透過類別名稱存取
- 所有實例共享同一個靜態成員

### 💻 靜態屬性

```csharp
class Student
{
    // 實例屬性（每個物件各自擁有）
    public string Name { get; set; }
    public int Grade { get; set; }
    
    // 靜態屬性（所有物件共享）
    public static int TotalStudents { get; set; } = 0;
}

// 使用
Student s1 = new Student { Name = "張三" };
Student.TotalStudents++;  // 透過類別名稱存取

Student s2 = new Student { Name = "李四" };
Student.TotalStudents++;

Console.WriteLine($"總學生數: {Student.TotalStudents}");  // 2
```

### 💻 靜態方法

```csharp
class Student
{
    public string Name { get; set; }
    public static int TotalStudents { get; set; } = 0;
    
    // 靜態方法
    public static void DisplayTotalStudents()
    {
        Console.WriteLine($"總學生數: {TotalStudents}");
    }
    
    // 靜態方法不能存取實例成員
    public static void ShowInfo()
    {
        // Console.WriteLine(Name);  // ❌ 錯誤！
        Console.WriteLine(TotalStudents);  // ✅ 正確
    }
}

// 使用
Student.DisplayTotalStudents();  // 總學生數: 0
```

### 💻 靜態建構子

```csharp
class Configuration
{
    public static string AppName { get; set; }
    public static string Version { get; set; }
    
    // 靜態建構子（只執行一次）
    static Configuration()
    {
        AppName = "MyApp";
        Version = "1.0.0";
        Console.WriteLine("靜態建構子被呼叫");
    }
}

// 第一次存取時會呼叫靜態建構子
Console.WriteLine(Configuration.AppName);  // 靜態建構子被呼叫
Console.WriteLine(Configuration.Version);  // 不再呼叫
```

### 🎯 實用範例：工具類別

```csharp
static class MathHelper
{
    // 靜態類別只能包含靜態成員
    
    public static double Pi { get; } = 3.14159265359;
    
    public static double Square(double x)
    {
        return x * x;
    }
    
    public static double Cube(double x)
    {
        return x * x * x;
    }
    
    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }
    
    public static int Max(int a, int b)
    {
        return a > b ? a : b;
    }
}

// 使用（不需建立實例）
Console.WriteLine(MathHelper.Pi);
Console.WriteLine(MathHelper.Square(5));     // 25
Console.WriteLine(MathHelper.IsEven(10));    // True
Console.WriteLine(MathHelper.Max(10, 20));   // 20
```

### 🎯 計數器範例

```csharp
class WebPage
{
    public string Title { get; set; }
    
    // 靜態計數器
    private static int visitCount = 0;
    
    public static int VisitCount
    {
        get { return visitCount; }
    }
    
    public WebPage(string title)
    {
        Title = title;
        visitCount++;  // 每次建立物件都增加
    }
    
    public static void ResetCounter()
    {
        visitCount = 0;
    }
}

// 使用
WebPage page1 = new WebPage("首頁");
WebPage page2 = new WebPage("關於我們");
WebPage page3 = new WebPage("聯絡我們");

Console.WriteLine($"總訪問次數: {WebPage.VisitCount}");  // 3
```

---

## 8. this 關鍵字

### 📝 基本概念
`this` 代表**當前物件實例**的參考。

### 💻 區分參數與欄位

```csharp
class Person
{
    private string name;
    private int age;
    
    public Person(string name, int age)
    {
        // 使用 this 區分參數和欄位
        this.name = name;  // this.name 是欄位
        this.age = age;    // name 是參數
    }
}
```

### 💻 呼叫其他建構子

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
    
    public Person(string name, int age) 
    {
        Name = name;
        Age = age;
    }
    
    // 使用 this 呼叫另一個建構子
    public Person(string name, int age, string city) : this(name, age)
    {
        City = city;
    }
}
```

### 💻 傳遞當前物件

```csharp
class Person
{
    public string Name { get; set; }
    
    public void IntroduceTo(Person other)
    {
        other.Greet(this);  // 傳遞當前物件
    }
    
    public void Greet(Person person)
    {
        Console.WriteLine($"{Name}: 你好，{person.Name}！");
    }
}

// 使用
Person alice = new Person { Name = "Alice" };
Person bob = new Person { Name = "Bob" };
alice.IntroduceTo(bob);  // Bob: 你好，Alice！
```

### 💻 方法鏈（Fluent API）

```csharp
class PersonBuilder
{
    private string name;
    private int age;
    private string city;
    
    public PersonBuilder SetName(string name)
    {
        this.name = name;
        return this;  // 返回當前物件
    }
    
    public PersonBuilder SetAge(int age)
    {
        this.age = age;
        return this;
    }
    
    public PersonBuilder SetCity(string city)
    {
        this.city = city;
        return this;
    }
    
    public Person Build()
    {
        return new Person 
        { 
            Name = name, 
            Age = age, 
            City = city 
        };
    }
}

// 使用（方法鏈）
Person person = new PersonBuilder()
    .SetName("張三")
    .SetAge(25)
    .SetCity("台北")
    .Build();
```

---

## 9. 實務應用範例

### 🎯 銀行帳戶系統

```csharp
class BankAccount
{
    // 私有欄位
    private decimal balance;
    
    // 公開屬性
    public string AccountNumber { get; }
    public string Owner { get; set; }
    
    public decimal Balance
    {
        get { return balance; }
        private set { balance = value; }  // 只能內部修改
    }
    
    // 建構子
    public BankAccount(string accountNumber, string owner)
    {
        AccountNumber = accountNumber;
        Owner = owner;
        Balance = 0;
    }
    
    public BankAccount(string accountNumber, string owner, decimal initialBalance)
        : this(accountNumber, owner)
    {
        Balance = initialBalance;
    }
    
    // 存款方法
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("存款金額必須大於 0");
            return;
        }
        
        Balance += amount;
        Console.WriteLine($"存款 ${amount}，餘額: ${Balance}");
    }
    
    // 提款方法
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("提款金額必須大於 0");
            return false;
        }
        
        if (amount > Balance)
        {
            Console.WriteLine("餘額不足");
            return false;
        }
        
        Balance -= amount;
        Console.WriteLine($"提款 ${amount}，餘額: ${Balance}");
        return true;
    }
    
    // 顯示帳戶資訊
    public void DisplayInfo()
    {
        Console.WriteLine($"帳號: {AccountNumber}");
        Console.WriteLine($"戶名: {Owner}");
        Console.WriteLine($"餘額: ${Balance}");
    }
}

// 使用
BankAccount account = new BankAccount("001-12345", "張三", 1000);
account.DisplayInfo();
account.Deposit(500);
account.Withdraw(300);
account.DisplayInfo();
```

### 🎯 產品管理系統

```csharp
class Product
{
    private static int nextId = 1;
    
    public int Id { get; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    
    // 計算屬性
    public decimal TotalValue => Price * Stock;
    
    public Product(string name, decimal price, int stock)
    {
        Id = nextId++;
        Name = name;
        Price = price;
        Stock = stock;
    }
    
    // 補貨
    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("補貨數量必須大於 0");
            return;
        }
        
        Stock += quantity;
        Console.WriteLine($"{Name} 補貨 {quantity} 件，目前庫存: {Stock}");
    }
    
    // 銷售
    public bool Sell(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("銷售數量必須大於 0");
            return false;
        }
        
        if (quantity > Stock)
        {
            Console.WriteLine($"{Name} 庫存不足");
            return false;
        }
        
        Stock -= quantity;
        Console.WriteLine($"{Name} 銷售 {quantity} 件，剩餘庫存: {Stock}");
        return true;
    }
    
    // 顯示產品資訊
    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"名稱: {Name}");
        Console.WriteLine($"單價: ${Price}");
        Console.WriteLine($"庫存: {Stock}");
        Console.WriteLine($"總值: ${TotalValue}");
    }
}

// 使用
Product laptop = new Product("筆記型電腦", 30000, 10);
Product mouse = new Product("滑鼠", 500, 50);

laptop.DisplayInfo();
laptop.Sell(3);
laptop.Restock(5);
laptop.DisplayInfo();
```

---

## 🎯 重點整理

### 類別與物件核心概念

```csharp
// 類別定義（藍圖）
class Person
{
    // 欄位（私有）
    private string name;
    
    // 屬性（公開）
    public string Name { get; set; }
    public int Age { get; set; }
    
    // 靜態成員（類別層級）
    public static int Count { get; set; }
    
    // 建構子
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    
    // 方法
    public void Introduce()
    {
        Console.WriteLine($"我是 {Name}");
    }
    
    // 方法多載
    public void Greet() { }
    public void Greet(string name) { }
    
    // 靜態方法
    public static void ShowCount()
    {
        Console.WriteLine($"總數: {Count}");
    }
}

// 建立物件（實例）
Person person = new Person("張三", 25);
person.Introduce();
```

### 關鍵字速查

| 關鍵字 | 用途 | 範例 |
|--------|------|------|
| `class` | 定義類別 | `class Person { }` |
| `new` | 建立物件 | `new Person()` |
| `this` | 當前物件 | `this.name` |
| `static` | 靜態成員 | `static int Count` |
| `private` | 私有存取 | `private string name` |
| `public` | 公開存取 | `public int Age` |
| `get` / `set` | 屬性存取器 | `get { } set { }` |

---

## 📝 練習題

### 練習 1：建立 Rectangle 類別
建立一個矩形類別，包含長度和寬度，計算面積和周長。

<details>
<summary>💡 參考答案</summary>

```csharp
class Rectangle
{
    public double Length { get; set; }
    public double Width { get; set; }
    
    // 建構子
    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }
    
    // 計算面積
    public double GetArea()
    {
        return Length * Width;
    }
    
    // 計算周長
    public double GetPerimeter()
    {
        return 2 * (Length + Width);
    }
    
    // 顯示資訊
    public void DisplayInfo()
    {
        Console.WriteLine($"長度: {Length}");
        Console.WriteLine($"寬度: {Width}");
        Console.WriteLine($"面積: {GetArea()}");
        Console.WriteLine($"周長: {GetPerimeter()}");
    }
}

// 測試
Rectangle rect = new Rectangle(10, 5);
rect.DisplayInfo();
```
</details>

### 練習 2：圖書管理系統
建立一個 Book 類別，包含書名、作者、ISBN、借閱狀態。

<details>
<summary>💡 參考答案</summary>

```csharp
class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; }
    public bool IsBorrowed { get; private set; }
    
    public static int TotalBooks { get; private set; } = 0;
    
    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        IsBorrowed = false;
        TotalBooks++;
    }
    
    public bool Borrow()
    {
        if (IsBorrowed)
        {
            Console.WriteLine($"《{Title}》已被借出");
            return false;
        }
        
        IsBorrowed = true;
        Console.WriteLine($"成功借閱《{Title}》");
        return true;
    }
    
    public void Return()
    {
        if (!IsBorrowed)
        {
            Console.WriteLine($"《{Title}》未被借出");
            return;
        }
        
        IsBorrowed = false;
        Console.WriteLine($"成功歸還《{Title}》");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"書名: {Title}");
        Console.WriteLine($"作者: {Author}");
        Console.WriteLine($"ISBN: {ISBN}");
        Console.WriteLine($"狀態: {(IsBorrowed ? "已借出" : "可借閱")}");
    }
    
    public static void DisplayTotalBooks()
    {
        Console.WriteLine($"圖書總數: {TotalBooks}");
    }
}

// 測試
Book book1 = new Book("C# 入門", "張三", "978-1234567890");
Book book2 = new Book("OOP 設計", "李四", "978-0987654321");

book1.DisplayInfo();
book1.Borrow();
book1.Return();
Book.DisplayTotalBooks();
```
</details>

### 練習 3：溫度轉換器
建立一個溫度類別，支援攝氏、華氏、克氏轉換。

<details>
<summary>💡 參考答案</summary>

```csharp
class Temperature
{
    private double celsius;
    
    public double Celsius
    {
        get { return celsius; }
        set { celsius = value; }
    }
    
    public double Fahrenheit
    {
        get { return celsius * 9 / 5 + 32; }
        set { celsius = (value - 32) * 5 / 9; }
    }
    
    public double Kelvin
    {
        get { return celsius + 273.15; }
        set { celsius = value - 273.15; }
    }
    
    public Temperature(double celsius)
    {
        this.celsius = celsius;
    }
    
    public void DisplayAll()
    {
        Console.WriteLine($"攝氏: {Celsius:F2}°C");
        Console.WriteLine($"華氏: {Fahrenheit:F2}°F");
        Console.WriteLine($"克氏: {Kelvin:F2}K");
    }
}

// 測試
Temperature temp = new Temperature(25);
temp.DisplayAll();

temp.Fahrenheit = 100;  // 設定華氏
temp.DisplayAll();
```
</details>

### 練習 4：學生成績管理
建立學生類別，可以新增、刪除、計算平均成績。

<details>
<summary>💡 參考答案</summary>

```csharp
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public string StudentId { get; }
    private List<int> scores;
    
    public Student(string name, string studentId)
    {
        Name = name;
        StudentId = studentId;
        scores = new List<int>();
    }
    
    public void AddScore(int score)
    {
        if (score < 0 || score > 100)
        {
            Console.WriteLine("分數必須在 0-100 之間");
            return;
        }
        
        scores.Add(score);
        Console.WriteLine($"{Name} 新增分數: {score}");
    }
    
    public void RemoveScore(int index)
    {
        if (index < 0 || index >= scores.Count)
        {
            Console.WriteLine("無效的索引");
            return;
        }
        
        int removed = scores[index];
        scores.RemoveAt(index);
        Console.WriteLine($"{Name} 移除分數: {removed}");
    }
    
    public double GetAverage()
    {
        if (scores.Count == 0)
            return 0;
        
        return scores.Average();
    }
    
    public void DisplayReport()
    {
        Console.WriteLine($"\n學生: {Name} ({StudentId})");
        Console.WriteLine($"所有成績: {string.Join(", ", scores)}");
        Console.WriteLine($"平均分數: {GetAverage():F2}");
        Console.WriteLine($"最高分: {(scores.Count > 0 ? scores.Max() : 0)}");
        Console.WriteLine($"最低分: {(scores.Count > 0 ? scores.Min() : 0)}");
    }
}

// 測試
Student student = new Student("張三", "S001");
student.AddScore(85);
student.AddScore(90);
student.AddScore(78);
student.DisplayReport();
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ 類別與物件的概念
✅ 欄位、屬性的使用
✅ 建構子的定義與多載
✅ 方法的定義與多載
✅ 靜態成員的應用
✅ this 關鍵字的用法

**建議接下來學習：**
- [02_Encapsulation.cs](02_Encapsulation.cs) - 封裝
- [03_Inheritance.cs](03_Inheritance.cs) - 繼承
- [04_Polymorphism.cs](04_Polymorphism.cs) - 多型

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 類別](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/types/classes)
- [Microsoft C# 文件 - 物件](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/object-oriented/)
- [Microsoft C# 文件 - 屬性](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/classes-and-structs/properties)

---

**📌 提示**：建議實際執行 [01_ClassesAndObjects.cs](01_ClassesAndObjects.cs) 並嘗試建立自己的類別，實作練習題以加深理解！物件導向是 C# 的核心，多加練習非常重要！
