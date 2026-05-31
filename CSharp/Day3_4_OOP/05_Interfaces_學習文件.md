# C# 介面 (Interface) 學習文件

## 📚 目錄
1. [什麼是介面 (Interface)](#什麼是介面-interface)
2. [介面的基本語法](#介面的基本語法)
3. [介面的特性](#介面的特性)
4. [多重介面實作](#多重介面實作)
5. [實際應用範例](#實際應用範例)
6. [介面 vs 抽象類別](#介面-vs-抽象類別)
7. [最佳實踐](#最佳實踐)

---

## 什麼是介面 (Interface)

### 定義
介面是一種**契約 (Contract)**，定義了一組類別必須實作的成員（方法、屬性、事件、索引子），但不包含實作細節。

### 核心概念
- **抽象契約**：只定義「做什麼」，不定義「怎麼做」
- **多重實作**：一個類別可以實作多個介面
- **多型基礎**：透過介面實現不同類別的統一操作

### 為什麼需要介面？
```
問題：C# 不支援多重繼承（一個類別繼承多個父類別）
解決：使用介面達成多重實作的效果
優勢：降低耦合度、提高程式碼靈活性
```

---

## 介面的基本語法

### 1. 定義介面

```csharp
interface IVehicle
{
    // 屬性（只定義，不實作）
    string Brand { get; set; }
    string Model { get; set; }
    
    // 方法（只宣告，沒有方法體）
    void Start();
    void Stop();
    void DisplayInfo();
}
```

**命名規範**：
- 介面名稱以 `I` 開頭（如 `IVehicle`、`IElectric`）
- 使用 PascalCase 命名法

### 2. 實作介面

```csharp
class Car : IVehicle
{
    // 必須實作介面中的所有成員
    public string Brand { get; set; }
    public string Model { get; set; }
    
    public void Start()
    {
        Console.WriteLine($"{Brand} {Model} 引擎啟動!");
    }
    
    public void Stop()
    {
        Console.WriteLine($"{Brand} {Model} 引擎熄火!");
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"車輛: {Brand} {Model}");
    }
}
```

**關鍵規則**：
- 實作介面的成員必須是 `public`
- 必須實作介面中的**所有成員**
- 實作時需要提供具體的程式邏輯

---

## 介面的特性

### ✅ 介面可以包含
- 方法宣告
- 屬性宣告
- 事件宣告
- 索引子宣告

### ❌ 介面不能包含
- 欄位（變數）
- 建構子
- 實作細節（方法體）
- 存取修飾詞（成員預設為 public）

### 介面成員特點
```csharp
interface IExample
{
    // ✅ 正確：方法宣告
    void Method();
    
    // ✅ 正確：屬性宣告
    string Property { get; set; }
    
    // ❌ 錯誤：不能有欄位
    // string field;
    
    // ❌ 錯誤：不能有實作
    // void Method() { }
}
```

---

## 多重介面實作

### 語法
```csharp
class ClassName : Interface1, Interface2, Interface3
{
    // 實作所有介面的成員
}
```

### 實際範例

```csharp
// 定義多個介面
interface IVehicle
{
    void Start();
    void Stop();
}

interface IElectric
{
    int BatteryCapacity { get; set; }
    void Charge();
}

interface IFuelVehicle
{
    double FuelCapacity { get; set; }
    void Refuel(double liters);
}

// 實作多個介面
class ElectricCar : IVehicle, IElectric
{
    public string Brand { get; set; }
    public int BatteryCapacity { get; set; }
    private int currentBattery;
    
    // 實作 IVehicle
    public void Start() 
    { 
        Console.WriteLine("電動馬達啟動"); 
    }
    
    public void Stop() 
    { 
        Console.WriteLine("電動馬達關閉"); 
    }
    
    // 實作 IElectric
    public void Charge() 
    { 
        currentBattery = BatteryCapacity;
        Console.WriteLine("充電完成！"); 
    }
}

class Car : IVehicle, IFuelVehicle
{
    public string Brand { get; set; }
    public double FuelCapacity { get; set; }
    private double currentFuel;
    
    // 實作 IVehicle
    public void Start() 
    { 
        Console.WriteLine("引擎啟動"); 
    }
    
    public void Stop() 
    { 
        Console.WriteLine("引擎熄火"); 
    }
    
    // 實作 IFuelVehicle
    public void Refuel(double liters) 
    { 
        currentFuel += liters;
    }
}
```

### 優勢
- **靈活組合**：可依需求組合不同介面
- **避免多重繼承問題**：不會有鑽石問題 (Diamond Problem)
- **清晰的職責分離**：每個介面負責一種行為

---

## 實際應用範例

### 情境：交通工具管理系統

#### 1. 定義介面層次

```csharp
// 基礎交通工具介面
interface IVehicle
{
    string Brand { get; set; }
    string Model { get; set; }
    void Start();
    void Stop();
    void DisplayInfo();
}

// 電動車專用介面
interface IElectric
{
    int BatteryCapacity { get; set; }
    void Charge();
    double GetRemainingRange();
}

// 燃油車專用介面
interface IFuelVehicle
{
    double FuelCapacity { get; set; }
    void Refuel(double liters);
    double GetFuelLevel();
}
```

#### 2. 實作不同類型車輛

```csharp
// 燃油汽車：實作 IVehicle + IFuelVehicle
class Car : IVehicle, IFuelVehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public double FuelCapacity { get; set; }
    private double currentFuel;
    
    public void Start() => Console.WriteLine("引擎啟動");
    public void Stop() => Console.WriteLine("引擎熄火");
    public void Refuel(double liters) => currentFuel += liters;
    public double GetFuelLevel() => currentFuel;
    public void DisplayInfo() 
    {
        Console.WriteLine($"車輛: {Brand} {Model}");
        Console.WriteLine($"油量: {currentFuel}/{FuelCapacity}");
    }
}

// 電動汽車：實作 IVehicle + IElectric
class ElectricCar : IVehicle, IElectric
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int BatteryCapacity { get; set; }
    private int currentBattery;
    
    public void Start() => Console.WriteLine("電動馬達啟動");
    public void Stop() => Console.WriteLine("電動馬達關閉");
    public void Charge() => currentBattery = BatteryCapacity;
    public double GetRemainingRange() => currentBattery * 5;
    public void DisplayInfo() 
    {
        Console.WriteLine($"電動車: {Brand} {Model}");
        Console.WriteLine($"電量: {currentBattery}%");
    }
}
```

#### 3. 使用介面實現多型

```csharp
static void Main()
{
    // 建立不同類型車輛
    Car car = new Car("Toyota", "Camry", 60);
    ElectricCar tesla = new ElectricCar("Tesla", "Model 3", 75);
    Motorcycle bike = new Motorcycle("Yamaha", "MT-07", 14);
    
    // 統一透過 IVehicle 介面操作
    List<IVehicle> vehicles = new List<IVehicle> { car, tesla, bike };
    
    foreach (IVehicle vehicle in vehicles)
    {
        vehicle.Start();      // 多型：不同車輛有不同的啟動方式
        vehicle.DisplayInfo();
        vehicle.Stop();
    }
    
    // 僅操作燃油車輛
    List<IFuelVehicle> fuelVehicles = new List<IFuelVehicle> { car, bike };
    foreach (IFuelVehicle vehicle in fuelVehicles)
    {
        vehicle.Refuel(10);  // 只有燃油車有此功能
    }
    
    // 僅操作電動車輛
    if (tesla is IElectric electric)
    {
        electric.Charge();   // 只有電動車有此功能
    }
}

// 接受介面參數的方法
static void StartAllVehicles(List<IVehicle> vehicles)
{
    foreach (IVehicle vehicle in vehicles)
    {
        vehicle.Start();
    }
}
```

---

## 介面 vs 抽象類別

| 特性 | 介面 (Interface) | 抽象類別 (Abstract Class) |
|------|------------------|--------------------------|
| 多重實作/繼承 | ✅ 可實作多個介面 | ❌ 只能繼承一個抽象類別 |
| 方法實作 | ❌ 不能有實作（C# 8.0 後可有預設實作） | ✅ 可以有實作 |
| 欄位 | ❌ 不能有欄位 | ✅ 可以有欄位 |
| 建構子 | ❌ 不能有建構子 | ✅ 可以有建構子 |
| 存取修飾詞 | ❌ 成員都是 public | ✅ 可以有不同存取層級 |
| 使用時機 | 定義行為契約 | 定義「是什麼」的關係 |

### 選擇建議

**使用介面**：
- 定義不同類別的**共同行為**
- 需要**多重實作**
- 強調「能做什麼」而非「是什麼」

**使用抽象類別**：
- 定義**繼承關係**（IS-A）
- 需要共享**程式碼實作**
- 需要**欄位**或**建構子**

### 組合使用範例

```csharp
// 抽象類別：定義「是什麼」
abstract class Animal
{
    public string Name { get; set; }
    protected int age;
    
    public abstract void MakeSound();
    
    public void Sleep()  // 共用實作
    {
        Console.WriteLine($"{Name} is sleeping");
    }
}

// 介面：定義「能做什麼」
interface ISwimmable
{
    void Swim();
}

interface IFlyable
{
    void Fly();
}

// 組合使用
class Duck : Animal, ISwimmable, IFlyable
{
    public override void MakeSound() 
    { 
        Console.WriteLine("Quack!"); 
    }
    
    public void Swim() 
    { 
        Console.WriteLine("Duck is swimming"); 
    }
    
    public void Fly() 
    { 
        Console.WriteLine("Duck is flying"); 
    }
}
```

---

## 最佳實踐

### 1. 介面隔離原則 (Interface Segregation Principle)
❌ **不好的設計**：
```csharp
interface IWorker
{
    void Work();
    void Eat();
    void Sleep();
}

// 機器人不需要 Eat 和 Sleep
class Robot : IWorker
{
    public void Work() { /* 工作 */ }
    public void Eat() { /* 不需要但必須實作 */ }
    public void Sleep() { /* 不需要但必須實作 */ }
}
```

✅ **好的設計**：
```csharp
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

class Human : IWorkable, IEatable, ISleepable
{
    public void Work() { }
    public void Eat() { }
    public void Sleep() { }
}

class Robot : IWorkable  // 只實作需要的介面
{
    public void Work() { }
}
```

### 2. 依賴介面而非具體類別
❌ **不好**：
```csharp
class CarService
{
    private Car car;  // 依賴具體類別
    
    public void StartCar()
    {
        car.Start();
    }
}
```

✅ **好**：
```csharp
class VehicleService
{
    private IVehicle vehicle;  // 依賴介面
    
    public VehicleService(IVehicle vehicle)
    {
        this.vehicle = vehicle;
    }
    
    public void StartVehicle()
    {
        vehicle.Start();  // 可以是任何實作 IVehicle 的類別
    }
}
```

### 3. 介面命名規範
```csharp
✅ IVehicle      // 名詞：表示「什麼東西」
✅ IMovable      // 形容詞：表示「能做什麼」
✅ IDisposable   // 形容詞：表示「能被處理」

❌ VehicleInterface  // 不要用 Interface 後綴
❌ vehicle           // 不要小寫開頭
```

### 4. 保持介面簡潔
```csharp
✅ 好的介面：職責單一
interface IEmailSender
{
    void SendEmail(string to, string subject, string body);
}

interface ILogger
{
    void Log(string message);
}

❌ 介面過於龐大
interface IService
{
    void SendEmail();
    void LogMessage();
    void SaveToDatabase();
    void GenerateReport();
    // ... 太多不相關的方法
}
```

### 5. 使用 is 和 as 安全轉型
```csharp
IVehicle vehicle = GetVehicle();

// ✅ 使用 is 模式匹配（C# 7.0+）
if (vehicle is IElectric electric)
{
    electric.Charge();  // 安全使用
}

// ✅ 使用 as 安全轉型
IElectric electricVehicle = vehicle as IElectric;
if (electricVehicle != null)
{
    electricVehicle.Charge();
}

// ❌ 直接轉型可能拋出異常
((IElectric)vehicle).Charge();  // 危險！
```

---

## 💡 重點整理

1. **介面是契約**：定義類別必須實作的成員，但不包含實作細節
2. **多重實作**：一個類別可以實作多個介面，克服單一繼承限制
3. **命名規範**：介面名稱以 `I` 開頭（如 `IVehicle`）
4. **成員限制**：介面只能包含方法、屬性、事件、索引子的宣告
5. **多型應用**：透過介面實現不同類別的統一操作
6. **與抽象類別差異**：介面強調「能做什麼」，抽象類別強調「是什麼」
7. **最佳實踐**：遵循介面隔離原則，依賴介面而非具體類別

---

## 📝 練習題

### 基礎題
1. 定義一個 `IShape` 介面，包含 `GetArea()` 和 `GetPerimeter()` 方法
2. 建立 `Circle` 和 `Rectangle` 類別實作 `IShape` 介面

### 進階題
3. 設計一個支付系統：
   - 定義 `IPayment` 介面（方法：`ProcessPayment`、`ValidatePayment`）
   - 實作三種支付方式：`CreditCardPayment`、`PayPalPayment`、`CashPayment`
   - 建立一個接受 `IPayment` 參數的 `PaymentProcessor` 類別

### 挑戰題
4. 設計一個通知系統：
   - 定義 `INotification` 介面（方法：`Send`）
   - 實作多種通知方式：`EmailNotification`、`SmsNotification`、`PushNotification`
   - 每種通知方式可能還需要實作其他介面（如 `IRetryable`、`ILoggable`）
   - 建立統一的 `NotificationService` 來管理所有通知

---

## 📚 延伸學習

- [深入學習：C# 8.0 介面的預設實作](05_Interfaces_學習文件_2.md)
- [深入學習：介面在設計模式中的應用](05_Interfaces_學習文件_3.md)
- SOLID 原則中的介面隔離原則 (ISP)
- 依賴反轉原則 (DIP)
