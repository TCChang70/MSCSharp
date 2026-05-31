# C# 介面 (Interface) - 初學者學習文件

## 📚 課程概述
本文件介紹 C# 中極其重要的概念：**介面 (Interface)**。介面定義了類別必須遵守的「契約」，是實現解耦、多重繼承效果以及現代軟體架構（如依賴注入）的基石。

---

## 📖 目錄
1. [什麼是介面](#1-什麼是介面)
2. [介面的語法](#2-介面的語法)
3. [實作介面](#3-實作介面)
4. [多重介面實作](#4-多重介面實作)
5. [介面作為型別（多型）](#5-介面作為型別多型)
6. [介面 vs 抽象類別](#6-介面-vs-抽象類別)
7. [介面的優點](#7-介面的優點)
8. [重點整理](#-重點整理)
9. [練習題](#-練習題)

---

## 1. 什麼是介面

### 📝 定義
**介面 (Interface)** 是一種引用型別，它只定義「行為的規格」，而不包含「行為的實作」。
*   它告訴類別「你應該做什麼」，但不告訴類別「你該怎麼做」。
*   類別實作介面時，就像簽署了一份**契約**，保證會提供介面中定義的所有成員。

### 💡 現實世界的比喻：USB 介面
*   **介面規格**：定義了插槽形狀、電壓、資料傳輸協議。
*   **實作裝置**：隨身碟、滑鼠、鍵盤、風扇。
*   **結果**：只要符合 USB 規格，電腦不需要知道接上的是什麼，都能與其互動。

---

## 2. 介面的語法

### 💻 定義介面
在 C# 中，慣例上介面名稱以大寫 **`I`** 開頭。

```csharp
interface IVehicle
{
    // 屬性（只有定義，沒有欄位）
    string Brand { get; set; }
    string Model { get; set; }

    // 方法（只有簽章，沒有主體 `{ }`）
    void Start();
    void Stop();
    void DisplayInfo();
}
```

### ⚠️ 注意事項
1.  介面成員預設是 `public`，且不能包含存取修飾詞（如 `private`）。
2.  介面不能包含**欄位 (Fields)**（例如 `private int speed;` 是不允許的）。
3.  介面不能包含**建構子**。

---

## 3. 實作介面

類別使用冒號 `:` 來實作介面，並必須提供所有成員的具體實作。

```csharp
class Car : IVehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }

    public void Start()
    {
        Console.WriteLine($"{Brand} 引擎啟動！");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} 引擎熄火。");
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"車輛資訊: {Brand} {Model}");
    }
}
```

---

## 4. 多重介面實作

C# 不支援類別的多重繼承（一個類別只能繼承一個父類別），但支援**實作多個介面**。這是介面最強大的地方之一。

### 💻 範例：電動車
電動車既是「交通工具」，也是「電子產品」。

```csharp
interface IElectric
{
    int BatteryCapacity { get; set; }
    void Charge();
}

// 實作多個介面，用逗號隔開
class ElectricCar : IVehicle, IElectric
{
    // 來自 IVehicle 的實作
    public string Brand { get; set; }
    public string Model { get; set; }
    public void Start() { /* ... */ }
    public void Stop() { /* ... */ }
    public void DisplayInfo() { /* ... */ }

    // 來自 IElectric 的實作
    public int BatteryCapacity { get; set; }
    public void Charge()
    {
        Console.WriteLine("正在充電中...");
    }
}
```

---

## 5. 介面作為型別（多型）

你可以使用介面作為變數的型別，這允許你處理不同類型的物件，只要它們實作了相同的介面。

### 💻 統一處理不同物件
```csharp
List<IVehicle> vehicles = new List<IVehicle>();
vehicles.Add(new Car("Toyota", "Altis"));
vehicles.Add(new ElectricCar("Tesla", "Model 3"));
vehicles.Add(new Motorcycle("Yamaha", "R3"));

foreach (IVehicle v in vehicles)
{
    v.Start(); // 每個物件會執行自己的 Start 實作
}
```

### 💻 檢查介面實作 (is 關鍵字)
```csharp
if (myVehicle is IElectric electricDevice)
{
    electricDevice.Charge(); // 只有實作了 IElectric 的物件才能充電
}
```

---

## 6. 介面 vs 抽象類別

這是面試中最常見的問題之一。

| 特性 | 介面 (Interface) | 抽象類別 (Abstract Class) |
| :--- | :--- | :--- |
| **繼承** | 一個類別可實作多個介面 | 一個類別只能繼承一個類別 |
| **實作內容** | 通常不包含實作（C# 8.0+ 可有預設實作） | 可以包含具體的方法實作與欄位 |
| **欄位** | 不允許包含欄位 | 允許包含欄位 |
| **存取修飾詞** | 成員預設為 public | 可以有各種存取修飾詞 |
| **語意** | 定義「行為」(Can-do) | 定義「身份」(Is-a) |

---

## 7. 介面的優點

1.  **解耦 (Decoupling)**：呼叫者只需要知道介面，不需要知道背後的具體類別。
2.  **可擴展性**：新增一個實作介面的類別，不需要修改現有的呼叫程式碼。
3.  **多重行為**：類別可以具備多種身份（例如：一個物件可以是 `IDrawable` 也可以是 `ISerializable`）。
4.  **單元測試**：容易使用 Mock 物件來替代真實的介面實作。

---

## 🎯 重點整理
*   介面是**契約**，定義了「做什麼」。
*   使用 `interface` 關鍵字定義，名稱慣例以 `I` 開頭。
*   類別可以實作**多個**介面。
*   介面成員預設為 `public`。
*   介面是實現**多型**的重要手段。

---

## 📝 練習題

### 練習 1：多媒體播放器
請定義一個 `IPlayable` 介面，包含 `Play()`、`Pause()`、`Stop()` 方法。然後建立 `VideoPlayer` 和 `MusicPlayer` 類別來實作它。

<details>
<summary>💡 參考答案</summary>

```csharp
interface IPlayable
{
    void Play();
    void Pause();
    void Stop();
}

class MusicPlayer : IPlayable
{
    public void Play() => Console.WriteLine("播放音樂中...");
    public void Pause() => Console.WriteLine("音樂已暫停。");
    public void Stop() => Console.WriteLine("停止播放音樂。");
}

class VideoPlayer : IPlayable
{
    public void Play() => Console.WriteLine("播放影片中...");
    public void Pause() => Console.WriteLine("影片已暫停。");
    public void Stop() => Console.WriteLine("停止播放影片。");
}
```
</details>

### 練習 2：儲存系統
定義一個 `IStorage` 介面，包含 `Save(string data)` 和 `Load()` 方法。實作 `FileStorage` (存到檔案) 和 `DatabaseStorage` (存到資料庫)。

<details>
<summary>💡 參考答案</summary>

```csharp
interface IStorage
{
    void Save(string data);
    string Load();
}

class FileStorage : IStorage
{
    public void Save(string data) => Console.WriteLine($"將資料 '{data}' 儲存到檔案。");
    public string Load() => "從檔案讀取的資料";
}

class DatabaseStorage : IStorage
{
    public void Save(string data) => Console.WriteLine($"將資料 '{data}' 儲存到資料庫。");
    public string Load() => "從資料庫讀取的資料";
}
```
</details>

---

## 🚀 下一步
恭喜你完成了介面的學習！這是物件導向進階開發的門檻。
建議接下來可以嘗試：
*   查看 [Practice_BankSystem.cs](Practice_BankSystem.cs) 看看介面如何應用在實際系統中。
*   學習 **SOLID 原則** 中的「介面隔離原則 (Interface Segregation Principle)」。
