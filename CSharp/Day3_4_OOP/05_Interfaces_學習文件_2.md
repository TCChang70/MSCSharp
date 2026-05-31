# C# 介面（Interface）學習文件（對應 05_Interfaces.cs）

## 📌 本章你會學到什麼
本章用「交通工具」案例說明 C# 介面（Interface）的核心用途：
- 用介面定義**契約（Contract）**：物件必須提供哪些能力
- 同一個物件可以**實作多個介面**（達成「多重能力」）
- 用介面型別的集合（如 `List<IVehicle>`）**統一操作不同類別**
- 透過 `is` 檢查介面能力（例如電動車才有充電）

對應檔案：
- 程式範例：05_Interfaces.cs（位於 `Day3_4_OOP`）

---

## 📚 目錄
1. 介面是什麼？為什麼要用？
2. 本章程式結構總覽
3. 介面定義：IVehicle / IElectric / IFuelVehicle
4. 類別實作介面：Car / ElectricCar / Motorcycle
5. 介面多型：用 `List<IVehicle>` 統一操作
6. 介面能力判斷：`is` 與介面轉型
7. 介面設計建議與常見錯誤
8. 練習題（含參考解答）

---

## 1. 介面是什麼？為什麼要用？

### 1.1 介面的概念
介面（Interface）可以把它想成：
> 「你想成為某種類型的物件，就必須具備哪些方法/屬性。」

介面重點：
- 介面**描述行為（能做什麼）**，而不是描述資料如何儲存
- 類別實作介面時，必須提供介面宣告的成員
- 介面讓程式更容易**擴充**：新增類別只要符合介面，不需要改動使用端

### 1.2 本章想解決的痛點
如果你不用介面，可能會寫出：
- `StartCar()`、`StartBike()`、`StartTesla()`…
- 每多一種車輛就要改一堆呼叫端程式

改用介面後：
- 只要 `StartAllVehicles(List<IVehicle>)`
- 新增車輛類別（例如 `Bus`）只要實作 `IVehicle`，原本流程不用改

---

## 2. 本章程式結構總覽（05_Interfaces.cs）

程式分成三塊：
1. **介面定義**：`IVehicle`、`IElectric`、`IFuelVehicle`
2. **具體類別**：`Car`（燃油）、`ElectricCar`（電動）、`Motorcycle`（燃油）
3. **Main 展示**：
   - 用 `List<IVehicle>` 走一遍 `Start / DisplayInfo / Stop`
   - 用 `List<IFuelVehicle>` 做「加油」操作
   - 用 `is IElectric` 只對電動車「充電」與顯示續航
   - 用 `StartAllVehicles(List<IVehicle>)` 展示介面參數的好處

---

## 3. 介面定義：IVehicle / IElectric / IFuelVehicle

### 3.1 IVehicle（所有車輛都該有的共同行為）
`IVehicle` 定義了「車輛」一定要有的資訊與行為：
- 屬性：`Brand`、`Model`
- 方法：`Start()`、`Stop()`、`DisplayInfo()`

這讓任何「車輛」都可以用同一種方式被操作。

### 3.2 IElectric（電動車的能力）
`IElectric` 專門描述「電動」能力：
- `BatteryCapacity`
- `Charge()`
- `GetRemainingRange()`

重點：不是所有車都有電池與充電，所以不放在 `IVehicle` 裡。

### 3.3 IFuelVehicle（燃油車的能力）
`IFuelVehicle` 描述「燃油」能力：
- `FuelCapacity`
- `Refuel(double liters)`
- `GetFuelLevel()`

同樣地，不是所有車都需要油箱，所以獨立為介面。

---

## 4. 類別實作介面：Car / ElectricCar / Motorcycle

### 4.1 Car：`IVehicle + IFuelVehicle`
`Car` 同時是一台車（能啟動/熄火/顯示資訊），也是燃油車（能加油/查油量）。

設計重點：
- `FuelCapacity` 是「油箱容量」
- `currentFuel` 是內部狀態（private），外界透過介面方法存取

### 4.2 ElectricCar：`IVehicle + IElectric`
`ElectricCar` 也是車輛，但它具備「充電與續航」能力。

設計重點：
- `BatteryCapacity`：範例用 `int` 表示容量
- `currentBattery`：內部電量（private）
- `GetRemainingRange()`：示範「介面方法可以定義計算規則」

> 注意：範例中 `BatteryCapacity` 的單位在輸出顯示為 kWh，但 `Charge()` 卻把 `currentBattery` 當成百分比（%）使用；這是教學範例可接受，但實務上建議統一單位。

### 4.3 Motorcycle：`IVehicle + IFuelVehicle`
`Motorcycle` 和 `Car` 一樣是燃油車，所以實作 `IFuelVehicle`。

重點：
- 不同類別可以用不同方式實作同一介面
- 使用端不用知道差異，只要透過介面呼叫

---

## 5. 介面多型：用 `List<IVehicle>` 統一操作

### 5.1 介面參考的威力
主程式建立三種車：
- `Car`
- `ElectricCar`
- `Motorcycle`

然後放進：
- `List<IVehicle> vehicles = new List<IVehicle> { car, tesla, bike };`

這代表：
> 你可以把不同類別，只要符合 `IVehicle`，就當成 `IVehicle` 來使用。

### 5.2 迴圈統一呼叫

在 `foreach (IVehicle vehicle in vehicles)` 中：
- `vehicle.Start();`
- `vehicle.DisplayInfo();`
- `vehicle.Stop();`

每一台車會執行「自己的實作」，這就是介面多型。

---

## 6. 介面能力判斷：`is` 與介面轉型

### 6.1 為什麼要檢查？
`IVehicle` 只保證你能 Start/Stop/DisplayInfo。
但「充電」只存在於 `IElectric`。

因此要先判斷：
- 這台車是否具備 `IElectric` 能力？

### 6.2 本章用法：`is IElectric electric`

程式：
- `if (tesla is IElectric electric) { ... }`

含義：
- 若 `tesla` 有實作 `IElectric`，就把它當成 `IElectric` 使用
- `electric` 變數只在 if 區塊內有效

這比傳統寫法更安全更簡潔（避免轉型失敗例外）。

---

## 7. 介面設計建議與常見錯誤

### 7.1 介面設計建議
- 把「所有物件都一定具備」的能力放在共同介面（例：`IVehicle`）
- 把「只有部分物件才有」的能力拆成獨立介面（例：`IElectric`、`IFuelVehicle`）
- 使用端盡量依賴介面：
  - 方法參數用 `IVehicle` 或 `IEnumerable<IVehicle>`
  - 集合也用介面型別

### 7.2 常見錯誤
- 把太多行為塞進同一個介面，導致某些類別被迫實作不需要的方法
- 濫用轉型：直接 `(IElectric)vehicle` 可能造成執行時例外
- 介面與狀態混亂：單位不一致（例如電池容量/百分比）會讓維護困難

---

## 🧩 練習題（含參考解答）

### 練習 1：新增一種交通工具 Bus
需求：
- 新增 `Bus` 類別並實作 `IVehicle` 與 `IFuelVehicle`
- 在 `vehicles` 與 `fuelVehicles` 中都能正常運作

<details>
<summary>參考解答</summary>

```csharp
class Bus : IVehicle, IFuelVehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }

    public double FuelCapacity { get; set; }
    private double currentFuel;

    public int Seats { get; set; }

    public Bus(string brand, string model, double fuelCapacity, int seats)
    {
        Brand = brand;
        Model = model;
        FuelCapacity = fuelCapacity;
        currentFuel = fuelCapacity * 0.3;
        Seats = seats;
    }

    public void Start() => Console.WriteLine($"{Brand} {Model} 公車發車!");
    public void Stop() => Console.WriteLine($"{Brand} {Model} 公車進站!");

    public void Refuel(double liters)
    {
        currentFuel += liters;
        if (currentFuel > FuelCapacity) currentFuel = FuelCapacity;
        Console.WriteLine($"公車加油 {liters} 公升，目前油量: {currentFuel:F1}/{FuelCapacity} 公升");
    }

    public double GetFuelLevel() => currentFuel;

    public void DisplayInfo()
    {
        Console.WriteLine($"\n公車: {Brand} {Model}");
        Console.WriteLine($"座位數: {Seats}");
        Console.WriteLine($"油量: {currentFuel:F1}/{FuelCapacity} 公升");
    }
}
```
</details>

---

### 練習 2：寫一個方法只幫電動車充電
需求：
- 方法簽名：`static void ChargeAllElectricVehicles(List<IVehicle> vehicles)`
- 只要物件同時具備 `IElectric`，就呼叫 `Charge()`

<details>
<summary>參考解答</summary>

```csharp
static void ChargeAllElectricVehicles(List<IVehicle> vehicles)
{
    Console.WriteLine("為所有電動車充電:");

    foreach (IVehicle vehicle in vehicles)
    {
        if (vehicle is IElectric electric)
        {
            Console.WriteLine($"充電前續航: {electric.GetRemainingRange()} 公里");
            electric.Charge();
            Console.WriteLine($"充電後續航: {electric.GetRemainingRange()} 公里");
        }
    }
}
```
</details>

---

### 練習 3：改善 ElectricCar 的電量單位
需求：
- 讓 `BatteryCapacity` 和 `currentBattery` 的概念一致
- 其中一種做法：把 `BatteryCapacity` 當成「最大百分比 = 100」，並把輸出單位改成 `%`

<details>
<summary>參考解答（概念示範）</summary>

```csharp
// 示意：把 BatteryCapacity 固定視為 100（%）
public int BatteryCapacity { get; set; } = 100;
private int currentBattery;

public ElectricCar(string brand, string model)
{
    Brand = brand;
    Model = model;
    currentBattery = 50;
}

public void Charge()
{
    currentBattery = BatteryCapacity;
    Console.WriteLine($"充電完成！電量: {currentBattery}%");
}

public double GetRemainingRange()
{
    return currentBattery * 5;
}

public void DisplayInfo()
{
    Console.WriteLine($"\n電動車: {Brand} {Model}");
    Console.WriteLine($"目前電量: {currentBattery}%");
    Console.WriteLine($"續航里程: {GetRemainingRange()} 公里");
}
```
</details>

---

## ✅ 本章重點整理
- 介面用來定義「必須具備的行為」，讓使用端只依賴契約
- 類別可以實作多個介面，組合出多種能力（燃油/電動）
- 把不同類別放進 `List<IVehicle>` 仍能統一操作（介面多型）
- 用 `is IElectric electric` 安全判斷能力並呼叫專屬方法

下一章如果你要更深入：
- 介面繼承、顯式介面實作（explicit interface implementation）
- 預設介面方法（C# 8.0+）
- 依賴反轉（DIP）與策略模式（Strategy Pattern）
