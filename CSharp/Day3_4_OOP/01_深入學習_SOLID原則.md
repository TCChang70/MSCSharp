# 深入學習：物件導向設計原則（SOLID）

## 📚 課程概述
本文件深入探討物件導向程式設計的五大設計原則（SOLID），這些原則由 Robert C. Martin 提出，是撰寫高品質、可維護程式碼的基礎。理解並應用這些原則，能幫助您設計出更好的類別結構。

---

## 📖 目錄
1. [SOLID 原則概述](#1-solid-原則概述)
2. [單一職責原則 (SRP)](#2-單一職責原則-srp)
3. [開放封閉原則 (OCP)](#3-開放封閉原則-ocp)
4. [里氏替換原則 (LSP)](#4-里氏替換原則-lsp)
5. [介面隔離原則 (ISP)](#5-介面隔離原則-isp)
6. [依賴反轉原則 (DIP)](#6-依賴反轉原則-dip)
7. [實務整合範例](#7-實務整合範例)
8. [重點整理](#-重點整理)
9. [練習題](#-練習題)

---

## 1. SOLID 原則概述

### 📝 什麼是 SOLID？

SOLID 是五個物件導向設計原則的縮寫：

| 原則 | 英文全名 | 中文名稱 | 核心概念 |
|------|---------|---------|---------|
| **S** | Single Responsibility Principle | 單一職責原則 | 一個類別只做一件事 |
| **O** | Open/Closed Principle | 開放封閉原則 | 對擴展開放，對修改封閉 |
| **L** | Liskov Substitution Principle | 里氏替換原則 | 子類別可替換父類別 |
| **I** | Interface Segregation Principle | 介面隔離原則 | 不應強迫實作不需要的方法 |
| **D** | Dependency Inversion Principle | 依賴反轉原則 | 依賴抽象而非具體實作 |

### 🎯 為什麼要學習 SOLID？

```csharp
// ❌ 違反 SOLID 原則的程式碼
class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    
    // 混雜多種職責
    public void SaveToDatabase() { }      // 資料存取
    public void SendEmail() { }           // 通知
    public void ValidateEmail() { }       // 驗證
    public void GenerateReport() { }      // 報表
}

// ✅ 遵循 SOLID 原則的程式碼
class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

class UserRepository
{
    public void Save(User user) { }  // 單一職責：資料存取
}

class EmailService
{
    public void Send(User user) { }  // 單一職責：發送郵件
}
```

---

## 2. 單一職責原則 (SRP)

### 📝 定義
**一個類別應該只有一個引起它變化的原因**，也就是說，一個類別只負責一項職責。

### ❌ 違反 SRP 的範例

```csharp
// 錯誤：Employee 類別負責太多事情
class Employee
{
    public string Name { get; set; }
    public decimal Salary { get; set; }
    
    // 職責 1：計算薪資
    public decimal CalculateSalary()
    {
        return Salary * 1.1m;  // 加上獎金
    }
    
    // 職責 2：儲存到資料庫
    public void SaveToDatabase()
    {
        // 資料庫邏輯
        Console.WriteLine("儲存員工到資料庫");
    }
    
    // 職責 3：產生報表
    public void GenerateReport()
    {
        // 報表邏輯
        Console.WriteLine($"員工報表：{Name}");
    }
}
```

**問題：**
- 薪資計算邏輯改變 → 需要修改 Employee
- 資料庫結構改變 → 需要修改 Employee
- 報表格式改變 → 需要修改 Employee

### ✅ 遵循 SRP 的範例

```csharp
// 正確：分離職責
class Employee
{
    public string Name { get; set; }
    public decimal Salary { get; set; }
}

// 職責 1：薪資計算
class SalaryCalculator
{
    public decimal Calculate(Employee employee)
    {
        return employee.Salary * 1.1m;
    }
}

// 職責 2：資料存取
class EmployeeRepository
{
    public void Save(Employee employee)
    {
        Console.WriteLine($"儲存員工 {employee.Name} 到資料庫");
    }
    
    public Employee GetById(int id)
    {
        // 從資料庫取得員工
        return new Employee();
    }
}

// 職責 3：報表產生
class EmployeeReportGenerator
{
    public void Generate(Employee employee)
    {
        Console.WriteLine($"員工報表：{employee.Name}");
        Console.WriteLine($"薪資：{employee.Salary}");
    }
}

// 使用
Employee emp = new Employee { Name = "張三", Salary = 50000 };

SalaryCalculator calculator = new SalaryCalculator();
decimal totalSalary = calculator.Calculate(emp);

EmployeeRepository repository = new EmployeeRepository();
repository.Save(emp);

EmployeeReportGenerator reportGen = new EmployeeReportGenerator();
reportGen.Generate(emp);
```

### 🎯 實務範例：電子商務訂單

```csharp
// ❌ 違反 SRP
class Order
{
    public void CalculateTotal() { }
    public void SaveToDatabase() { }
    public void SendConfirmationEmail() { }
    public void ApplyDiscount() { }
    public void ProcessPayment() { }
}

// ✅ 遵循 SRP
class Order
{
    public int OrderId { get; set; }
    public List<OrderItem> Items { get; set; }
    public decimal Total { get; set; }
}

class OrderCalculator
{
    public decimal CalculateTotal(Order order)
    {
        return order.Items.Sum(item => item.Price * item.Quantity);
    }
}

class OrderRepository
{
    public void Save(Order order) { }
    public Order GetById(int id) { return new Order(); }
}

class EmailNotificationService
{
    public void SendOrderConfirmation(Order order) { }
}

class DiscountService
{
    public decimal ApplyDiscount(Order order, string discountCode)
    {
        return order.Total * 0.9m;
    }
}

class PaymentProcessor
{
    public bool ProcessPayment(Order order)
    {
        return true;
    }
}
```

---

## 3. 開放封閉原則 (OCP)

### 📝 定義
**軟體實體應該對擴展開放，對修改封閉**。也就是說，在不修改現有程式碼的前提下，應該能夠擴展功能。

### ❌ 違反 OCP 的範例

```csharp
// 錯誤：每次新增形狀都要修改 AreaCalculator
class AreaCalculator
{
    public double CalculateArea(object shape)
    {
        if (shape is Rectangle rect)
        {
            return rect.Width * rect.Height;
        }
        else if (shape is Circle circle)
        {
            return Math.PI * circle.Radius * circle.Radius;
        }
        // 新增三角形時，必須修改這個方法
        else if (shape is Triangle triangle)
        {
            return 0.5 * triangle.Base * triangle.Height;
        }
        
        return 0;
    }
}

class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
}

class Circle
{
    public double Radius { get; set; }
}
```

### ✅ 遵循 OCP 的範例

```csharp
// 正確：使用抽象化，新增形狀時不需修改現有程式碼
abstract class Shape
{
    public abstract double CalculateArea();
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public override double CalculateArea()
    {
        return Width * Height;
    }
}

class Circle : Shape
{
    public double Radius { get; set; }
    
    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Triangle : Shape
{
    public double Base { get; set; }
    public double Height { get; set; }
    
    public override double CalculateArea()
    {
        return 0.5 * Base * Height;
    }
}

// 計算器不需修改，只需要知道 Shape 介面
class AreaCalculator
{
    public double CalculateTotal(List<Shape> shapes)
    {
        double total = 0;
        foreach (var shape in shapes)
        {
            total += shape.CalculateArea();
        }
        return total;
    }
}

// 使用
List<Shape> shapes = new List<Shape>
{
    new Rectangle { Width = 10, Height = 5 },
    new Circle { Radius = 3 },
    new Triangle { Base = 4, Height = 6 }
};

AreaCalculator calculator = new AreaCalculator();
double totalArea = calculator.CalculateTotal(shapes);
Console.WriteLine($"總面積: {totalArea}");
```

### 🎯 實務範例：折扣計算系統

```csharp
// ❌ 違反 OCP
class DiscountCalculator
{
    public decimal Calculate(decimal price, string discountType)
    {
        if (discountType == "Percentage")
        {
            return price * 0.9m;
        }
        else if (discountType == "Fixed")
        {
            return price - 100;
        }
        // 新增折扣類型時必須修改這裡
        return price;
    }
}

// ✅ 遵循 OCP
interface IDiscountStrategy
{
    decimal Calculate(decimal price);
}

class PercentageDiscount : IDiscountStrategy
{
    private decimal percentage;
    
    public PercentageDiscount(decimal percentage)
    {
        this.percentage = percentage;
    }
    
    public decimal Calculate(decimal price)
    {
        return price * (1 - percentage);
    }
}

class FixedAmountDiscount : IDiscountStrategy
{
    private decimal amount;
    
    public FixedAmountDiscount(decimal amount)
    {
        this.amount = amount;
    }
    
    public decimal Calculate(decimal price)
    {
        return price - amount;
    }
}

// 新增折扣類型時，只需要新增類別，不需修改現有程式碼
class BuyOneGetOneFreeDiscount : IDiscountStrategy
{
    public decimal Calculate(decimal price)
    {
        return price * 0.5m;
    }
}

class DiscountCalculator
{
    public decimal Calculate(decimal price, IDiscountStrategy strategy)
    {
        return strategy.Calculate(price);
    }
}

// 使用
decimal originalPrice = 1000;

DiscountCalculator calculator = new DiscountCalculator();
decimal price1 = calculator.Calculate(originalPrice, new PercentageDiscount(0.2m));
decimal price2 = calculator.Calculate(originalPrice, new FixedAmountDiscount(150));
decimal price3 = calculator.Calculate(originalPrice, new BuyOneGetOneFreeDiscount());

Console.WriteLine($"百分比折扣: {price1}");  // 800
Console.WriteLine($"固定金額折扣: {price2}");  // 850
Console.WriteLine($"買一送一: {price3}");  // 500
```

---

## 4. 里氏替換原則 (LSP)

### 📝 定義
**子類別必須能夠替換掉它們的父類別**，而程式的行為不會改變。子類別應該增強而非改變父類別的行為。

### ❌ 違反 LSP 的範例

```csharp
// 錯誤：正方形繼承矩形，但破壞了矩形的行為
class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    
    public int GetArea()
    {
        return Width * Height;
    }
}

class Square : Rectangle
{
    private int side;
    
    public override int Width
    {
        get { return side; }
        set { side = value; }
    }
    
    public override int Height
    {
        get { return side; }
        set { side = value; }
    }
}

// 測試
void TestRectangle(Rectangle rect)
{
    rect.Width = 5;
    rect.Height = 10;
    Console.WriteLine($"面積應該是 50: {rect.GetArea()}");
}

Rectangle rectangle = new Rectangle();
TestRectangle(rectangle);  // ✅ 輸出 50

Square square = new Square();
TestRectangle(square);     // ❌ 輸出 100（違反預期）
```

### ✅ 遵循 LSP 的範例

```csharp
// 正確：使用抽象基底類別或介面
interface IShape
{
    int GetArea();
}

class Rectangle : IShape
{
    public int Width { get; set; }
    public int Height { get; set; }
    
    public int GetArea()
    {
        return Width * Height;
    }
}

class Square : IShape
{
    public int Side { get; set; }
    
    public int GetArea()
    {
        return Side * Side;
    }
}

// 使用
void CalculateArea(IShape shape)
{
    Console.WriteLine($"面積: {shape.GetArea()}");
}

Rectangle rect = new Rectangle { Width = 5, Height = 10 };
CalculateArea(rect);  // 面積: 50

Square square = new Square { Side = 5 };
CalculateArea(square);  // 面積: 25
```

### 🎯 實務範例：鳥類系統

```csharp
// ❌ 違反 LSP
class Bird
{
    public virtual void Fly()
    {
        Console.WriteLine("飛行中...");
    }
}

class Sparrow : Bird
{
    // 麻雀可以飛，沒問題
}

class Penguin : Bird
{
    public override void Fly()
    {
        // 企鵝不會飛！違反 LSP
        throw new NotImplementedException("企鵝不會飛");
    }
}

// ✅ 遵循 LSP
abstract class Bird
{
    public abstract void Move();
}

interface IFlyable
{
    void Fly();
}

class Sparrow : Bird, IFlyable
{
    public override void Move()
    {
        Fly();
    }
    
    public void Fly()
    {
        Console.WriteLine("麻雀飛行中...");
    }
}

class Penguin : Bird
{
    public override void Move()
    {
        Swim();
    }
    
    public void Swim()
    {
        Console.WriteLine("企鵝游泳中...");
    }
}

// 使用
void MakeBirdMove(Bird bird)
{
    bird.Move();  // 安全，所有鳥類都能移動
}

MakeBirdMove(new Sparrow());  // 麻雀飛行中...
MakeBirdMove(new Penguin());  // 企鵝游泳中...
```

---

## 5. 介面隔離原則 (ISP)

### 📝 定義
**不應該強迫客戶端依賴它們不使用的方法**。應該將大介面拆分成更小、更具體的介面。

### ❌ 違反 ISP 的範例

```csharp
// 錯誤：胖介面，強迫實作不需要的方法
interface IWorker
{
    void Work();
    void Eat();
    void Sleep();
}

class HumanWorker : IWorker
{
    public void Work()
    {
        Console.WriteLine("人類工作中");
    }
    
    public void Eat()
    {
        Console.WriteLine("人類吃飯");
    }
    
    public void Sleep()
    {
        Console.WriteLine("人類睡覺");
    }
}

class RobotWorker : IWorker
{
    public void Work()
    {
        Console.WriteLine("機器人工作中");
    }
    
    // 機器人不需要吃飯和睡覺！
    public void Eat()
    {
        throw new NotImplementedException();
    }
    
    public void Sleep()
    {
        throw new NotImplementedException();
    }
}
```

### ✅ 遵循 ISP 的範例

```csharp
// 正確：拆分介面
interface IWorkable
{
    void Work();
}

interface IEatable
{
    void Eat();
}

interface ISleepable
{
    void Sleep();
}

class HumanWorker : IWorkable, IEatable, ISleepable
{
    public void Work()
    {
        Console.WriteLine("人類工作中");
    }
    
    public void Eat()
    {
        Console.WriteLine("人類吃飯");
    }
    
    public void Sleep()
    {
        Console.WriteLine("人類睡覺");
    }
}

class RobotWorker : IWorkable
{
    public void Work()
    {
        Console.WriteLine("機器人工作中");
    }
    // 不需要實作 Eat 和 Sleep
}

// 使用
void ManageWorker(IWorkable worker)
{
    worker.Work();
}

ManageWorker(new HumanWorker());
ManageWorker(new RobotWorker());
```

### 🎯 實務範例：多功能印表機

```csharp
// ❌ 違反 ISP
interface IMultiFunctionDevice
{
    void Print();
    void Scan();
    void Fax();
    void Staple();
}

class AllInOnePrinter : IMultiFunctionDevice
{
    public void Print() { Console.WriteLine("列印"); }
    public void Scan() { Console.WriteLine("掃描"); }
    public void Fax() { Console.WriteLine("傳真"); }
    public void Staple() { Console.WriteLine("裝訂"); }
}

class SimplePrinter : IMultiFunctionDevice
{
    public void Print() { Console.WriteLine("列印"); }
    
    // 簡單印表機不需要這些功能
    public void Scan() { throw new NotImplementedException(); }
    public void Fax() { throw new NotImplementedException(); }
    public void Staple() { throw new NotImplementedException(); }
}

// ✅ 遵循 ISP
interface IPrinter
{
    void Print();
}

interface IScanner
{
    void Scan();
}

interface IFax
{
    void Fax();
}

interface IStapler
{
    void Staple();
}

class SimplePrinter : IPrinter
{
    public void Print()
    {
        Console.WriteLine("列印");
    }
}

class AllInOnePrinter : IPrinter, IScanner, IFax, IStapler
{
    public void Print() { Console.WriteLine("列印"); }
    public void Scan() { Console.WriteLine("掃描"); }
    public void Fax() { Console.WriteLine("傳真"); }
    public void Staple() { Console.WriteLine("裝訂"); }
}

class ScannerPrinter : IPrinter, IScanner
{
    public void Print() { Console.WriteLine("列印"); }
    public void Scan() { Console.WriteLine("掃描"); }
}

// 使用
void DoPrinting(IPrinter printer)
{
    printer.Print();
}

DoPrinting(new SimplePrinter());
DoPrinting(new AllInOnePrinter());
DoPrinting(new ScannerPrinter());
```

---

## 6. 依賴反轉原則 (DIP)

### 📝 定義
**高階模組不應該依賴低階模組，兩者都應該依賴抽象**。抽象不應該依賴細節，細節應該依賴抽象。

### ❌ 違反 DIP 的範例

```csharp
// 錯誤：高階模組直接依賴低階模組
class MySQLDatabase
{
    public void Save(string data)
    {
        Console.WriteLine($"儲存到 MySQL: {data}");
    }
}

class UserService
{
    private MySQLDatabase database;
    
    public UserService()
    {
        // 直接依賴具體實作
        database = new MySQLDatabase();
    }
    
    public void SaveUser(string userName)
    {
        database.Save(userName);
    }
}

// 問題：如果要換成 MongoDB，必須修改 UserService
```

### ✅ 遵循 DIP 的範例

```csharp
// 正確：依賴抽象
interface IDatabase
{
    void Save(string data);
    string Load(string id);
}

class MySQLDatabase : IDatabase
{
    public void Save(string data)
    {
        Console.WriteLine($"儲存到 MySQL: {data}");
    }
    
    public string Load(string id)
    {
        return "MySQL 資料";
    }
}

class MongoDBDatabase : IDatabase
{
    public void Save(string data)
    {
        Console.WriteLine($"儲存到 MongoDB: {data}");
    }
    
    public string Load(string id)
    {
        return "MongoDB 資料";
    }
}

class UserService
{
    private IDatabase database;
    
    // 透過建構子注入依賴
    public UserService(IDatabase database)
    {
        this.database = database;
    }
    
    public void SaveUser(string userName)
    {
        database.Save(userName);
    }
    
    public void LoadUser(string userId)
    {
        string data = database.Load(userId);
        Console.WriteLine(data);
    }
}

// 使用
IDatabase mysqlDb = new MySQLDatabase();
UserService userService1 = new UserService(mysqlDb);
userService1.SaveUser("張三");

IDatabase mongoDb = new MongoDBDatabase();
UserService userService2 = new UserService(mongoDb);
userService2.SaveUser("李四");
```

### 🎯 實務範例：通知系統

```csharp
// ❌ 違反 DIP
class EmailSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Email: {message}");
    }
}

class NotificationService
{
    private EmailSender emailSender;
    
    public NotificationService()
    {
        emailSender = new EmailSender();
    }
    
    public void Notify(string message)
    {
        emailSender.Send(message);
    }
}

// ✅ 遵循 DIP
interface IMessageSender
{
    void Send(string message);
}

class EmailSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"📧 Email: {message}");
    }
}

class SmsSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"📱 SMS: {message}");
    }
}

class PushNotificationSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"🔔 推播: {message}");
    }
}

class NotificationService
{
    private List<IMessageSender> senders;
    
    public NotificationService(List<IMessageSender> senders)
    {
        this.senders = senders;
    }
    
    public void NotifyAll(string message)
    {
        foreach (var sender in senders)
        {
            sender.Send(message);
        }
    }
}

// 使用
List<IMessageSender> senders = new List<IMessageSender>
{
    new EmailSender(),
    new SmsSender(),
    new PushNotificationSender()
};

NotificationService service = new NotificationService(senders);
service.NotifyAll("系統維護通知");
```

---

## 7. 實務整合範例

### 🎯 電子商務系統（整合所有原則）

```csharp
// SRP: 單一職責
class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

class Order
{
    public int OrderId { get; set; }
    public List<Product> Products { get; set; }
    public decimal Total { get; set; }
}

// SRP: 分離職責
interface IOrderRepository
{
    void Save(Order order);
    Order GetById(int id);
}

interface IPaymentProcessor
{
    bool Process(Order order);
}

interface INotificationService
{
    void SendConfirmation(Order order);
}

// DIP + ISP: 依賴抽象，介面隔離
class OrderService
{
    private IOrderRepository repository;
    private IPaymentProcessor paymentProcessor;
    private INotificationService notificationService;
    
    public OrderService(
        IOrderRepository repository,
        IPaymentProcessor paymentProcessor,
        INotificationService notificationService)
    {
        this.repository = repository;
        this.paymentProcessor = paymentProcessor;
        this.notificationService = notificationService;
    }
    
    public void PlaceOrder(Order order)
    {
        // 處理訂單邏輯
        repository.Save(order);
        
        if (paymentProcessor.Process(order))
        {
            notificationService.SendConfirmation(order);
        }
    }
}

// OCP: 擴展不修改
abstract class PaymentMethod : IPaymentProcessor
{
    public abstract bool Process(Order order);
}

class CreditCardPayment : PaymentMethod
{
    public override bool Process(Order order)
    {
        Console.WriteLine("信用卡付款處理中...");
        return true;
    }
}

class PayPalPayment : PaymentMethod
{
    public override bool Process(Order order)
    {
        Console.WriteLine("PayPal 付款處理中...");
        return true;
    }
}

// 新增付款方式不需修改現有程式碼
class CryptoCurrencyPayment : PaymentMethod
{
    public override bool Process(Order order)
    {
        Console.WriteLine("加密貨幣付款處理中...");
        return true;
    }
}

// LSP: 子類別可替換父類別
abstract class NotificationChannel : INotificationService
{
    public abstract void SendConfirmation(Order order);
}

class EmailNotification : NotificationChannel
{
    public override void SendConfirmation(Order order)
    {
        Console.WriteLine($"Email 確認已發送 - 訂單 #{order.OrderId}");
    }
}

class SmsNotification : NotificationChannel
{
    public override void SendConfirmation(Order order)
    {
        Console.WriteLine($"SMS 確認已發送 - 訂單 #{order.OrderId}");
    }
}

// 實作
class DatabaseOrderRepository : IOrderRepository
{
    public void Save(Order order)
    {
        Console.WriteLine($"訂單 #{order.OrderId} 已儲存");
    }
    
    public Order GetById(int id)
    {
        return new Order { OrderId = id };
    }
}

// 使用
class Program
{
    static void Main()
    {
        // 依賴注入（符合 DIP）
        IOrderRepository repository = new DatabaseOrderRepository();
        IPaymentProcessor payment = new CreditCardPayment();
        INotificationService notification = new EmailNotification();
        
        OrderService orderService = new OrderService(
            repository,
            payment,
            notification
        );
        
        Order order = new Order
        {
            OrderId = 1001,
            Products = new List<Product>
            {
                new Product { Id = 1, Name = "商品A", Price = 500 }
            },
            Total = 500
        };
        
        orderService.PlaceOrder(order);
        
        // 輕鬆切換實作（符合 OCP）
        IPaymentProcessor newPayment = new PayPalPayment();
        OrderService newService = new OrderService(
            repository,
            newPayment,
            notification
        );
    }
}
```

---

## 🎯 重點整理

### SOLID 原則速查表

| 原則 | 問題 | 解決方案 | 檢查方式 |
|------|------|---------|---------|
| **SRP** | 類別職責過多 | 分離職責到不同類別 | 問：這個類別只有一個改變的理由嗎？ |
| **OCP** | 修改現有程式碼風險高 | 使用抽象化和多型 | 問：能在不修改程式碼的情況下擴展嗎？ |
| **LSP** | 子類別破壞父類別行為 | 確保子類別能替換父類別 | 問：用子類別替換父類別會出問題嗎？ |
| **ISP** | 介面過大，強迫實作不需要的方法 | 拆分成小介面 | 問：有實作空方法或拋例外嗎？ |
| **DIP** | 高階模組依賴低階模組 | 依賴抽象而非具體 | 問：能輕鬆替換實作嗎？ |

### 應用順序建議

```csharp
// 步驟 1：SRP - 分離職責
class User { }
class UserRepository { }
class UserValidator { }

// 步驟 2：DIP - 依賴抽象
interface IUserRepository { }
class SqlUserRepository : IUserRepository { }

// 步驟 3：OCP - 開放擴展
abstract class Validator { }
class EmailValidator : Validator { }
class PhoneValidator : Validator { }

// 步驟 4：ISP - 介面隔離
interface IReadable { }
interface IWritable { }

// 步驟 5：LSP - 確保可替換性
// 測試所有子類別是否能替換父類別
```

---

## 📝 練習題

### 練習 1：重構日誌系統（SRP + OCP）
將以下程式碼重構，套用 SRP 和 OCP 原則。

```csharp
// 需要重構的程式碼
class Logger
{
    public void Log(string message, string level)
    {
        if (level == "Console")
        {
            Console.WriteLine(message);
        }
        else if (level == "File")
        {
            File.WriteAllText("log.txt", message);
        }
        else if (level == "Database")
        {
            // 儲存到資料庫
        }
    }
}
```

<details>
<summary>💡 參考答案</summary>

```csharp
// SRP: 分離職責
interface ILogger
{
    void Log(string message);
}

// OCP: 可擴展
class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[Console] {message}");
    }
}

class FileLogger : ILogger
{
    private string filePath;
    
    public FileLogger(string filePath)
    {
        this.filePath = filePath;
    }
    
    public void Log(string message)
    {
        File.AppendAllText(filePath, $"{DateTime.Now}: {message}\n");
    }
}

class DatabaseLogger : ILogger
{
    public void Log(string message)
    {
        // 儲存到資料庫
        Console.WriteLine($"[Database] {message}");
    }
}

// 複合日誌器
class CompositeLogger : ILogger
{
    private List<ILogger> loggers = new List<ILogger>();
    
    public void AddLogger(ILogger logger)
    {
        loggers.Add(logger);
    }
    
    public void Log(string message)
    {
        foreach (var logger in loggers)
        {
            logger.Log(message);
        }
    }
}

// 使用
CompositeLogger logger = new CompositeLogger();
logger.AddLogger(new ConsoleLogger());
logger.AddLogger(new FileLogger("app.log"));
logger.AddLogger(new DatabaseLogger());
logger.Log("系統啟動");
```
</details>

### 練習 2：設計圖形繪製系統（OCP + LSP）
建立一個圖形繪製系統，支援不同圖形和繪製方式。

<details>
<summary>💡 參考答案</summary>

```csharp
// OCP: 可擴展的圖形系統
interface IShape
{
    void Draw();
    double CalculateArea();
}

class Circle : IShape
{
    public double Radius { get; set; }
    
    public void Draw()
    {
        Console.WriteLine($"繪製圓形，半徑: {Radius}");
    }
    
    public double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Rectangle : IShape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public void Draw()
    {
        Console.WriteLine($"繪製矩形，寬: {Width}, 高: {Height}");
    }
    
    public double CalculateArea()
    {
        return Width * Height;
    }
}

// LSP: 所有圖形都可替換
class ShapeRenderer
{
    public void RenderShape(IShape shape)
    {
        shape.Draw();
        Console.WriteLine($"面積: {shape.CalculateArea():F2}");
    }
    
    public void RenderAll(List<IShape> shapes)
    {
        foreach (var shape in shapes)
        {
            RenderShape(shape);
        }
    }
}

// 使用
List<IShape> shapes = new List<IShape>
{
    new Circle { Radius = 5 },
    new Rectangle { Width = 10, Height = 5 }
};

ShapeRenderer renderer = new ShapeRenderer();
renderer.RenderAll(shapes);
```
</details>

### 練習 3：重構購物車系統（應用所有原則）
設計一個購物車系統，支援多種折扣策略和付款方式。

<details>
<summary>💡 參考答案</summary>

```csharp
// SRP: 單一職責
class CartItem
{
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    
    public decimal GetTotal()
    {
        return Price * Quantity;
    }
}

class ShoppingCart
{
    private List<CartItem> items = new List<CartItem>();
    
    public void AddItem(CartItem item)
    {
        items.Add(item);
    }
    
    public decimal GetSubtotal()
    {
        return items.Sum(item => item.GetTotal());
    }
    
    public List<CartItem> GetItems()
    {
        return new List<CartItem>(items);
    }
}

// OCP + ISP: 折扣策略
interface IDiscountStrategy
{
    decimal ApplyDiscount(decimal amount);
}

class NoDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal amount)
    {
        return amount;
    }
}

class PercentageDiscount : IDiscountStrategy
{
    private decimal percentage;
    
    public PercentageDiscount(decimal percentage)
    {
        this.percentage = percentage;
    }
    
    public decimal ApplyDiscount(decimal amount)
    {
        return amount * (1 - percentage);
    }
}

class SeasonalDiscount : IDiscountStrategy
{
    public decimal ApplyDiscount(decimal amount)
    {
        if (DateTime.Now.Month == 12)
        {
            return amount * 0.8m;  // 12月特價
        }
        return amount;
    }
}

// OCP + DIP: 付款處理
interface IPaymentProcessor
{
    bool Process(decimal amount);
}

class CreditCardProcessor : IPaymentProcessor
{
    public bool Process(decimal amount)
    {
        Console.WriteLine($"信用卡付款: ${amount}");
        return true;
    }
}

class CashProcessor : IPaymentProcessor
{
    public bool Process(decimal amount)
    {
        Console.WriteLine($"現金付款: ${amount}");
        return true;
    }
}

// SRP: 結帳服務
class CheckoutService
{
    private IDiscountStrategy discountStrategy;
    private IPaymentProcessor paymentProcessor;
    
    public CheckoutService(
        IDiscountStrategy discountStrategy,
        IPaymentProcessor paymentProcessor)
    {
        this.discountStrategy = discountStrategy;
        this.paymentProcessor = paymentProcessor;
    }
    
    public bool Checkout(ShoppingCart cart)
    {
        decimal subtotal = cart.GetSubtotal();
        decimal total = discountStrategy.ApplyDiscount(subtotal);
        
        Console.WriteLine($"小計: ${subtotal}");
        Console.WriteLine($"折扣後: ${total}");
        
        return paymentProcessor.Process(total);
    }
}

// 使用
ShoppingCart cart = new ShoppingCart();
cart.AddItem(new CartItem { ProductName = "商品A", Price = 100, Quantity = 2 });
cart.AddItem(new CartItem { ProductName = "商品B", Price = 50, Quantity = 3 });

IDiscountStrategy discount = new PercentageDiscount(0.1m);
IPaymentProcessor payment = new CreditCardProcessor();

CheckoutService checkout = new CheckoutService(discount, payment);
checkout.Checkout(cart);
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ SOLID 五大設計原則
✅ 如何識別違反原則的程式碼
✅ 如何重構以符合原則
✅ 實務應用場景

**建議接下來學習：**
- 設計模式（Design Patterns）
- 依賴注入（Dependency Injection）
- 單元測試（Unit Testing）

---

## 📚 延伸閱讀
- [Microsoft - SOLID 原則](https://docs.microsoft.com/zh-tw/dotnet/architecture/modern-web-apps-azure/architectural-principles)
- [Clean Code by Robert C. Martin](https://www.amazon.com/Clean-Code-Handbook-Software-Craftsmanship/dp/0132350882)
- [Agile Software Development, Principles, Patterns, and Practices](https://www.amazon.com/Software-Development-Principles-Patterns-Practices/dp/0135974445)

---

**📌 提示**：SOLID 原則是撰寫高品質程式碼的基礎，建議在每次設計類別時都思考是否符合這些原則！
