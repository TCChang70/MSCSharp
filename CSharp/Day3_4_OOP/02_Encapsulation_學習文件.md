# C# 封裝 (Encapsulation) - 初學者學習文件

## 📚 課程概述
本文件深入介紹物件導向程式設計的核心概念之一：**封裝（Encapsulation）**。您將學習如何隱藏內部實作細節、提供受控制的存取介面，以及保護資料的完整性和安全性。

---

## 📖 目錄
1. [什麼是封裝](#1-什麼是封裝)
2. [存取修飾詞](#2-存取修飾詞)
3. [欄位與屬性的封裝](#3-欄位與屬性的封裝)
4. [方法封裝](#4-方法封裝)
5. [封裝的優點](#5-封裝的優點)
6. [實務應用範例](#6-實務應用範例)
7. [常見錯誤與解決方案](#7-常見錯誤與解決方案)
8. [最佳實踐](#8-最佳實踐)
9. [重點整理](#-重點整理)
10. [練習題](#-練習題)

---

## 1. 什麼是封裝

### 📝 定義
**封裝（Encapsulation）** 是將資料（欄位）和操作資料的方法（方法）包裝在一起，並**隱藏內部實作細節**，只對外提供**公開的介面**。

### 🎯 核心概念

```csharp
// ❌ 沒有封裝（不安全）
class BankAccount
{
    public decimal balance;  // 任何人都能直接修改
}

BankAccount account = new BankAccount();
account.balance = -1000000;  // 可以設定負數，不合理！

// ✅ 使用封裝（安全）
class BankAccount
{
    private decimal balance;  // 私有欄位，外部無法直接存取
    
    public decimal Balance
    {
        get { return balance; }
        private set { balance = value; }  // 只有內部可設定
    }
    
    public void Deposit(decimal amount)
    {
        if (amount > 0)  // 驗證
            balance += amount;
    }
}

BankAccount account = new BankAccount();
// account.balance = -1000000;  // ❌ 編譯錯誤！
account.Deposit(1000);  // ✅ 透過方法安全操作
```

### 💡 為什麼需要封裝？

| 問題 | 沒有封裝 | 有封裝 |
|------|---------|--------|
| **資料安全** | 可隨意修改，容易出錯 | 必須透過驗證的方法 |
| **程式碼維護** | 修改會影響所有使用者 | 內部修改不影響外部 |
| **邏輯控制** | 無法控制資料變更 | 可加入驗證和邏輯 |
| **除錯難度** | 不知道誰修改了資料 | 只有固定入口點 |

### 🎯 現實世界的比喻

```
封裝就像 ATM 提款機：

❌ 沒有封裝：
   - 你可以直接打開銀行金庫拿錢
   - 你可以修改資料庫中的帳戶餘額
   - 沒有任何驗證或記錄

✅ 有封裝：
   - 你只能透過 ATM 介面操作（提款、存款、查詢）
   - ATM 會驗證密碼、餘額、限額
   - 所有操作都有記錄
   - 內部機制對你是隱藏的
```

---

## 2. 存取修飾詞

### 📝 C# 存取層級

| 修飾詞 | 存取範圍 | 使用情境 |
|--------|---------|---------|
| `private` | 只有同一個類別內部 | 欄位、內部輔助方法 |
| `public` | 任何地方都可存取 | 公開 API、屬性、方法 |
| `protected` | 同類別及子類別 | 繼承時需要存取的成員 |
| `internal` | 同一個組件（Assembly） | 組件內共享的功能 |
| `protected internal` | 同組件或子類別 | 較少使用 |
| `private protected` | 同組件的子類別 | C# 7.2+ |

### 💻 存取修飾詞範例

```csharp
class Example
{
    // Private: 最嚴格，只有類別內部可存取
    private int secretValue = 42;
    
    // Public: 完全開放
    public string PublicData { get; set; }
    
    // Protected: 繼承類別可存取
    protected int ProtectedValue { get; set; }
    
    // Internal: 同組件可存取
    internal void InternalMethod() { }
    
    // Private 方法（內部使用）
    private void CalculateInternal()
    {
        // 可以存取 secretValue
        secretValue += 10;
    }
    
    // Public 方法（對外介面）
    public void PublicMethod()
    {
        // 可以呼叫私有方法
        CalculateInternal();
    }
}

// 使用
Example obj = new Example();
obj.PublicMethod();  // ✅ 可以
// obj.secretValue;  // ❌ 編譯錯誤
// obj.CalculateInternal();  // ❌ 編譯錯誤
```

### 🎯 預設存取層級

```csharp
class MyClass
{
    int field1;              // 預設 private
    void Method1() { }       // 預設 private
    
    public int field2;       // 明確指定 public
    public void Method2() { } // 明確指定 public
}

// 類別預設是 internal
class InternalClass { }

// 明確指定 public
public class PublicClass { }
```

---

## 3. 欄位與屬性的封裝

### 📝 私有欄位 + 公開屬性

```csharp
class Person
{
    // 私有欄位（內部儲存）
    private string name;
    private int age;
    
    // 公開屬性（對外介面）
    public string Name
    {
        get { return name; }
        set
        {
            // 驗證：名字不可為空
            if (!string.IsNullOrWhiteSpace(value))
                name = value;
        }
    }
    
    public int Age
    {
        get { return age; }
        set
        {
            // 驗證：年齡必須在合理範圍
            if (value >= 0 && value <= 150)
                age = value;
        }
    }
}

// 使用
Person person = new Person();
person.Name = "張三";   // ✅ 通過驗證
person.Age = 25;       // ✅ 通過驗證

person.Name = "";      // ❌ 驗證失敗，不會設定
person.Age = -5;       // ❌ 驗證失敗，不會設定
person.Age = 200;      // ❌ 驗證失敗，不會設定
```

### 💻 唯讀屬性

```csharp
class BankAccount
{
    private string accountNumber;
    private decimal balance;
    
    // 唯讀屬性（只有 get）
    public string AccountNumber
    {
        get { return accountNumber; }
    }
    
    // 餘額只能內部修改
    public decimal Balance
    {
        get { return balance; }
        private set { balance = value; }
    }
    
    public BankAccount(string accountNumber, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.balance = initialBalance >= 0 ? initialBalance : 0;
    }
    
    public void Deposit(decimal amount)
    {
        if (amount > 0)
            balance += amount;  // 內部可以修改
    }
}

// 使用
BankAccount account = new BankAccount("ACC001", 1000);
Console.WriteLine(account.AccountNumber);  // ✅ 可以讀取
Console.WriteLine(account.Balance);        // ✅ 可以讀取

// account.AccountNumber = "ACC002";  // ❌ 編譯錯誤（唯讀）
// account.Balance = 10000;           // ❌ 編譯錯誤（私有 setter）
```

### 🎯 自動屬性的封裝

```csharp
class Product
{
    // 自動屬性（編譯器自動建立私有欄位）
    public string Name { get; set; }
    public decimal Price { get; set; }
    
    // 唯讀自動屬性
    public string ProductId { get; }
    
    // 私有 setter
    public DateTime CreatedAt { get; private set; }
    
    public Product(string id)
    {
        ProductId = id;
        CreatedAt = DateTime.Now;
    }
}

// 使用
Product product = new Product("P001");
product.Name = "筆記型電腦";
product.Price = 30000;

Console.WriteLine(product.ProductId);    // P001
Console.WriteLine(product.CreatedAt);    // 建立時間

// product.ProductId = "P002";     // ❌ 編譯錯誤
// product.CreatedAt = DateTime.Now;  // ❌ 編譯錯誤
```

### 🎯 計算屬性

```csharp
class Rectangle
{
    private double width;
    private double height;
    
    public double Width
    {
        get { return width; }
        set
        {
            if (value > 0)
                width = value;
        }
    }
    
    public double Height
    {
        get { return height; }
        set
        {
            if (value > 0)
                height = value;
        }
    }
    
    // 計算屬性（唯讀，無底層欄位）
    public double Area
    {
        get { return width * height; }
    }
    
    public double Perimeter
    {
        get { return 2 * (width + height); }
    }
    
    public bool IsSquare
    {
        get { return width == height; }
    }
}

// 使用
Rectangle rect = new Rectangle();
rect.Width = 10;
rect.Height = 5;

Console.WriteLine($"面積: {rect.Area}");        // 50
Console.WriteLine($"周長: {rect.Perimeter}");   // 30
Console.WriteLine($"是正方形: {rect.IsSquare}"); // False
```

---

## 4. 方法封裝

### 📝 公開方法 vs 私有方法

```csharp
class EmailService
{
    // 公開方法（對外介面）
    public void SendEmail(string to, string subject, string body)
    {
        // 驗證
        if (!ValidateEmail(to))
        {
            Console.WriteLine("Email 地址無效");
            return;
        }
        
        // 格式化內容
        string formattedBody = FormatEmailBody(body);
        
        // 發送
        SendToServer(to, subject, formattedBody);
    }
    
    // 私有方法（內部實作）
    private bool ValidateEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains("@");
    }
    
    private string FormatEmailBody(string body)
    {
        return $"<html><body>{body}</body></html>";
    }
    
    private void SendToServer(string to, string subject, string body)
    {
        Console.WriteLine($"發送郵件到 {to}");
        Console.WriteLine($"主旨: {subject}");
    }
}

// 使用
EmailService emailService = new EmailService();
emailService.SendEmail("user@example.com", "測試", "這是測試郵件");
// emailService.ValidateEmail("test");  // ❌ 編譯錯誤（私有方法）
```

### 💻 封裝複雜邏輯

```csharp
class Calculator
{
    // 公開方法（簡單介面）
    public double CalculateCircleArea(double radius)
    {
        if (radius <= 0)
        {
            Console.WriteLine("半徑必須大於 0");
            return 0;
        }
        
        return CalculateArea(radius);
    }
    
    // 私有方法（實際計算）
    private double CalculateArea(double radius)
    {
        const double PI = 3.14159265359;
        return PI * radius * radius;
    }
    
    // 公開方法
    public double CalculateCircleCircumference(double radius)
    {
        if (radius <= 0)
        {
            Console.WriteLine("半徑必須大於 0");
            return 0;
        }
        
        return CalculateCircumference(radius);
    }
    
    // 私有方法
    private double CalculateCircumference(double radius)
    {
        const double PI = 3.14159265359;
        return 2 * PI * radius;
    }
}
```

### 🎯 方法封裝的好處

```csharp
class UserService
{
    private List<string> users = new List<string>();
    
    // ❌ 不好的設計：直接暴露內部資料
    public List<string> Users
    {
        get { return users; }  // 外部可以修改 List
    }
    
    // ✅ 好的設計：提供受控制的介面
    public void AddUser(string username)
    {
        if (!string.IsNullOrWhiteSpace(username) && !users.Contains(username))
        {
            users.Add(username);
        }
    }
    
    public bool RemoveUser(string username)
    {
        return users.Remove(username);
    }
    
    public string[] GetAllUsers()
    {
        return users.ToArray();  // 返回副本，不是原始 List
    }
    
    public int GetUserCount()
    {
        return users.Count;
    }
}

// 使用
UserService service = new UserService();
service.AddUser("alice");
service.AddUser("bob");

string[] allUsers = service.GetAllUsers();
Console.WriteLine($"使用者數量: {service.GetUserCount()}");
```

---

## 5. 封裝的優點

### 📝 資料保護

```csharp
class TemperatureController
{
    private double temperature;
    
    // 沒有封裝的問題
    // public double temperature;  // 可設定任意值，包括不合理的 -1000

    // 有封裝的保護
    public double Temperature
    {
        get { return temperature; }
        set
        {
            if (value >= -273.15 && value <= 1000)  // 絕對零度到合理最高溫
                temperature = value;
            else
                throw new ArgumentException("溫度超出合理範圍");
        }
    }
}

// 使用
TemperatureController controller = new TemperatureController();
controller.Temperature = 25;    // ✅ 合理
// controller.Temperature = -500;  // ❌ 拋出例外
```

### 💻 彈性修改

```csharp
// 版本 1：直接儲存全名
class Person_V1
{
    public string FullName { get; set; }
}

// 版本 2：分開儲存，但對外介面不變
class Person_V2
{
    private string firstName;
    private string lastName;
    
    // 對外介面保持一致
    public string FullName
    {
        get { return $"{firstName} {lastName}"; }
        set
        {
            string[] parts = value.Split(' ');
            if (parts.Length >= 2)
            {
                firstName = parts[0];
                lastName = parts[1];
            }
        }
    }
    
    // 新增功能
    public string FirstName => firstName;
    public string LastName => lastName;
}

// 使用程式碼不需修改
Person_V2 person = new Person_V2();
person.FullName = "張 三";
Console.WriteLine(person.FullName);  // 張 三
```

### 🎯 邏輯集中

```csharp
class ShoppingCart
{
    private List<decimal> itemPrices = new List<decimal>();
    
    public void AddItem(decimal price)
    {
        if (price > 0)
            itemPrices.Add(price);
    }
    
    // 邏輯集中在一處
    public decimal GetTotal()
    {
        decimal total = 0;
        foreach (decimal price in itemPrices)
        {
            total += price;
        }
        return total;
    }
    
    // 折扣邏輯也集中管理
    public decimal GetTotalWithDiscount(decimal discountPercentage)
    {
        decimal total = GetTotal();
        return total * (1 - discountPercentage);
    }
}
```

---

## 6. 實務應用範例

### 🎯 銀行帳戶系統（完整範例）

```csharp
class BankAccount
{
    // 私有欄位
    private string accountNumber;
    private string accountHolder;
    private decimal balance;
    
    // 公開屬性（唯讀）
    public string AccountNumber
    {
        get { return accountNumber; }
    }
    
    // 可修改戶名（帶驗證）
    public string AccountHolder
    {
        get { return accountHolder; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                accountHolder = value;
        }
    }
    
    // 餘額外部唯讀
    public decimal Balance
    {
        get { return balance; }
        private set { balance = value; }
    }
    
    // 建構子
    public BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = initialBalance >= 0 ? initialBalance : 0;
    }
    
    // 存款方法
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"存款成功！存入 ${amount:N2}，目前餘額: ${balance:N2}");
        }
        else
        {
            Console.WriteLine("存款金額必須大於零");
        }
    }
    
    // 提款方法
    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("提款金額必須大於零");
            return false;
        }
        
        if (amount > balance)
        {
            Console.WriteLine($"餘額不足！目前餘額: ${balance:N2}");
            return false;
        }
        
        balance -= amount;
        Console.WriteLine($"提款成功！提出 ${amount:N2}，目前餘額: ${balance:N2}");
        return true;
    }
    
    // 轉帳方法
    public void Transfer(BankAccount targetAccount, decimal amount)
    {
        if (this.Withdraw(amount))
        {
            targetAccount.Deposit(amount);
            Console.WriteLine($"轉帳成功！從 {this.AccountHolder} 轉給 {targetAccount.AccountHolder} ${amount:N2}");
        }
    }
    
    // 顯示資訊
    public void DisplayAccountInfo()
    {
        Console.WriteLine($"\n帳戶資訊:");
        Console.WriteLine($"帳號: {accountNumber}");
        Console.WriteLine($"戶名: {accountHolder}");
        Console.WriteLine($"餘額: ${balance:N2}\n");
    }
}

// 使用
BankAccount account1 = new BankAccount("1001", "張三", 10000);
BankAccount account2 = new BankAccount("1002", "李四", 5000);

account1.Deposit(2000);      // 存款
account1.Withdraw(3000);     // 提款
account1.Transfer(account2, 2000);  // 轉帳

account1.DisplayAccountInfo();
account2.DisplayAccountInfo();
```

### 🎯 學生成績系統

```csharp
class Student
{
    private string studentId;
    private string name;
    private List<int> scores = new List<int>();
    
    // 唯讀屬性
    public string StudentId
    {
        get { return studentId; }
    }
    
    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                name = value;
        }
    }
    
    // 計算屬性
    public double Average
    {
        get
        {
            if (scores.Count == 0)
                return 0;
            
            double sum = 0;
            foreach (int score in scores)
            {
                sum += score;
            }
            return sum / scores.Count;
        }
    }
    
    public int HighestScore
    {
        get
        {
            if (scores.Count == 0)
                return 0;
            
            int max = scores[0];
            foreach (int score in scores)
            {
                if (score > max)
                    max = score;
            }
            return max;
        }
    }
    
    public int LowestScore
    {
        get
        {
            if (scores.Count == 0)
                return 0;
            
            int min = scores[0];
            foreach (int score in scores)
            {
                if (score < min)
                    min = score;
            }
            return min;
        }
    }
    
    public Student(string studentId, string name)
    {
        this.studentId = studentId;
        this.name = name;
    }
    
    // 新增成績（帶驗證）
    public void AddScore(int score)
    {
        if (score >= 0 && score <= 100)
        {
            scores.Add(score);
            Console.WriteLine($"{name} 新增成績: {score}");
        }
        else
        {
            Console.WriteLine("成績必須在 0-100 之間");
        }
    }
    
    // 取得所有成績（返回副本）
    public int[] GetAllScores()
    {
        return scores.ToArray();
    }
    
    // 顯示成績報告
    public void DisplayReport()
    {
        Console.WriteLine($"\n學生: {name} ({studentId})");
        Console.WriteLine($"成績: {string.Join(", ", scores)}");
        Console.WriteLine($"平均: {Average:F2}");
        Console.WriteLine($"最高分: {HighestScore}");
        Console.WriteLine($"最低分: {LowestScore}\n");
    }
}

// 使用
Student student = new Student("S001", "張三");
student.AddScore(85);
student.AddScore(90);
student.AddScore(78);
student.AddScore(92);

student.DisplayReport();
```

### 🎯 產品庫存管理

```csharp
class Product
{
    private string productId;
    private string name;
    private decimal price;
    private int stock;
    
    public string ProductId => productId;
    public string Name => name;
    
    public decimal Price
    {
        get { return price; }
        set
        {
            if (value >= 0)
                price = value;
        }
    }
    
    public int Stock
    {
        get { return stock; }
        private set { stock = value; }
    }
    
    // 計算屬性
    public decimal TotalValue => price * stock;
    public bool InStock => stock > 0;
    public bool LowStock => stock > 0 && stock < 10;
    
    public Product(string productId, string name, decimal price, int initialStock)
    {
        this.productId = productId;
        this.name = name;
        this.price = price >= 0 ? price : 0;
        this.stock = initialStock >= 0 ? initialStock : 0;
    }
    
    // 補貨
    public void Restock(int quantity)
    {
        if (quantity > 0)
        {
            stock += quantity;
            Console.WriteLine($"{name} 補貨 {quantity} 件，目前庫存: {stock}");
        }
    }
    
    // 銷售
    public bool Sell(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("銷售數量必須大於 0");
            return false;
        }
        
        if (quantity > stock)
        {
            Console.WriteLine($"{name} 庫存不足（需要 {quantity}，剩餘 {stock}）");
            return false;
        }
        
        stock -= quantity;
        Console.WriteLine($"{name} 銷售 {quantity} 件，剩餘庫存: {stock}");
        return true;
    }
    
    // 顯示產品資訊
    public void DisplayInfo()
    {
        Console.WriteLine($"\n產品: {name} ({productId})");
        Console.WriteLine($"單價: ${price}");
        Console.WriteLine($"庫存: {stock}");
        Console.WriteLine($"總值: ${TotalValue}");
        Console.WriteLine($"狀態: {(InStock ? (LowStock ? "庫存不足" : "正常") : "缺貨")}\n");
    }
}

// 使用
Product laptop = new Product("P001", "筆記型電腦", 30000, 10);
Product mouse = new Product("P002", "滑鼠", 500, 5);

laptop.Sell(3);
laptop.Restock(5);
laptop.DisplayInfo();

mouse.Sell(4);
mouse.DisplayInfo();
```

---

## 7. 常見錯誤與解決方案

### ❌ 錯誤 1：直接暴露欄位

```csharp
// ❌ 錯誤
class Person
{
    public string name;  // 任何人都能修改
    public int age;
}

Person person = new Person();
person.age = -10;  // 沒有驗證

// ✅ 正確
class Person
{
    private string name;
    private int age;
    
    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                name = value;
        }
    }
    
    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0 && value <= 150)
                age = value;
        }
    }
}
```

### ❌ 錯誤 2：返回內部集合的參考

```csharp
// ❌ 錯誤
class Team
{
    private List<string> members = new List<string>();
    
    public List<string> Members
    {
        get { return members; }  // 返回原始 List，外部可修改
    }
}

Team team = new Team();
team.Members.Add("Hacker");  // 繞過驗證！

// ✅ 正確
class Team
{
    private List<string> members = new List<string>();
    
    // 方法 1：返回副本
    public string[] GetMembers()
    {
        return members.ToArray();
    }
    
    // 方法 2：提供控制方法
    public void AddMember(string name)
    {
        if (!string.IsNullOrWhiteSpace(name) && !members.Contains(name))
        {
            members.Add(name);
        }
    }
    
    public bool RemoveMember(string name)
    {
        return members.Remove(name);
    }
    
    public int MemberCount => members.Count;
}
```

### ❌ 錯誤 3：過度封裝

```csharp
// ❌ 過度封裝（不必要）
class Point
{
    private int x;
    private int y;
    
    // X 和 Y 座標通常不需要驗證，過度封裝
    public int X
    {
        get { return x; }
        set { x = value; }
    }
    
    public int Y
    {
        get { return y; }
        set { y = value; }
    }
}

// ✅ 適度封裝
class Point
{
    // 座標值可以直接使用自動屬性
    public int X { get; set; }
    public int Y { get; set; }
    
    // 計算屬性仍有價值
    public double DistanceFromOrigin => Math.Sqrt(X * X + Y * Y);
}
```

### ❌ 錯誤 4：setter 沒有驗證

```csharp
// ❌ 錯誤
class Product
{
    public decimal Price { get; set; }  // 沒有驗證
}

Product p = new Product();
p.Price = -100;  // 負價格！

// ✅ 正確
class Product
{
    private decimal price;
    
    public decimal Price
    {
        get { return price; }
        set
        {
            if (value >= 0)
                price = value;
            else
                throw new ArgumentException("價格不能為負");
        }
    }
}
```

---

## 8. 最佳實踐

### 📝 封裝原則速查

```csharp
class BestPractices
{
    // ✅ 1. 欄位永遠設為 private
    private string data;
    
    // ✅ 2. 使用屬性對外公開（加入驗證）
    public string Data
    {
        get { return data; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                data = value;
        }
    }
    
    // ✅ 3. 唯讀資料使用唯讀屬性或私有 setter
    public string ReadOnlyData { get; }
    public DateTime CreatedAt { get; private set; }
    
    // ✅ 4. 計算值使用計算屬性
    public int Length => data?.Length ?? 0;
    
    // ✅ 5. 內部輔助方法設為 private
    private void InternalHelper() { }
    
    // ✅ 6. 對外介面設為 public
    public void PublicAPI() { }
}
```

### 💻 命名慣例

```csharp
class NamingConventions
{
    // 私有欄位：camelCase（可選：加底線前綴）
    private string userName;
    private int _userId;  // 底線前綴風格
    
    // 公開屬性：PascalCase
    public string UserName { get; set; }
    public int UserId { get; set; }
    
    // 私有方法：PascalCase
    private void CalculateInternal() { }
    
    // 公開方法：PascalCase
    public void Calculate() { }
}
```

### 🎯 封裝檢查清單

```
✅ 檢查項目：

資料保護：
□ 所有欄位都是 private 嗎？
□ 屬性有適當的驗證嗎？
□ 不該修改的資料有保護嗎？

介面設計：
□ 公開方法簡單易用嗎？
□ 複雜邏輯隱藏在內部了嗎？
□ 返回集合時有保護嗎？

彈性維護：
□ 內部實作改變時，外部介面保持穩定嗎？
□ 有保留擴展空間嗎？
```

---

## 🎯 重點整理

### 封裝核心概念

```csharp
// 封裝三要素
class EncapsulationExample
{
    // 1️⃣ 隱藏資料（private 欄位）
    private string secretData;
    
    // 2️⃣ 提供介面（public 屬性/方法）
    public string PublicData
    {
        get { return secretData; }
        set
        {
            // 3️⃣ 控制存取（驗證）
            if (!string.IsNullOrEmpty(value))
                secretData = value;
        }
    }
}
```

### 存取修飾詞選擇

| 情況 | 修飾詞 |
|------|--------|
| 內部儲存的欄位 | `private` |
| 對外公開的介面 | `public` |
| 繼承時需要的成員 | `protected` |
| 組件內共享 | `internal` |
| 內部輔助方法 | `private` |

### 封裝的好處

```
1. 資料安全 🔒
   - 防止無效資料
   - 保護資料完整性

2. 易於維護 🔧
   - 內部修改不影響外部
   - 邏輯集中管理

3. 彈性擴展 📈
   - 可以改變實作方式
   - 向後相容

4. 降低耦合 🔗
   - 清楚的介面定義
   - 減少相依性
```

---

## 📝 練習題

### 練習 1：建立封裝完整的 Email 類別
建立一個 Email 類別，包含地址驗證和格式化功能。

<details>
<summary>💡 參考答案</summary>

```csharp
class Email
{
    private string address;
    
    public string Address
    {
        get { return address; }
        set
        {
            if (ValidateEmail(value))
                address = value;
            else
                throw new ArgumentException("Email 格式不正確");
        }
    }
    
    public string Username
    {
        get
        {
            if (string.IsNullOrEmpty(address))
                return string.Empty;
            
            int atIndex = address.IndexOf('@');
            return atIndex > 0 ? address.Substring(0, atIndex) : string.Empty;
        }
    }
    
    public string Domain
    {
        get
        {
            if (string.IsNullOrEmpty(address))
                return string.Empty;
            
            int atIndex = address.IndexOf('@');
            return atIndex > 0 ? address.Substring(atIndex + 1) : string.Empty;
        }
    }
    
    public Email(string address)
    {
        Address = address;
    }
    
    private bool ValidateEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && 
               email.Contains("@") && 
               email.IndexOf('@') > 0 && 
               email.IndexOf('@') < email.Length - 1;
    }
    
    public void Send(string subject, string body)
    {
        Console.WriteLine($"發送郵件到: {address}");
        Console.WriteLine($"主旨: {subject}");
        Console.WriteLine($"內容: {body}");
    }
}

// 測試
Email email = new Email("user@example.com");
Console.WriteLine($"使用者名稱: {email.Username}");  // user
Console.WriteLine($"網域: {email.Domain}");          // example.com
email.Send("測試", "這是測試郵件");
```
</details>

### 練習 2：建立圖書館圖書類別
建立一個 Book 類別，管理圖書的借閱狀態。

<details>
<summary>💡 參考答案</summary>

```csharp
class Book
{
    private string isbn;
    private string title;
    private string author;
    private bool isBorrowed;
    private string borrower;
    private DateTime? borrowDate;
    
    public string ISBN => isbn;
    public string Title => title;
    public string Author => author;
    public bool IsBorrowed => isBorrowed;
    public string Borrower => borrower;
    
    public int DaysBorrowed
    {
        get
        {
            if (!isBorrowed || !borrowDate.HasValue)
                return 0;
            
            return (DateTime.Now - borrowDate.Value).Days;
        }
    }
    
    public Book(string isbn, string title, string author)
    {
        this.isbn = isbn;
        this.title = title;
        this.author = author;
        this.isBorrowed = false;
    }
    
    public bool Borrow(string borrowerName)
    {
        if (isBorrowed)
        {
            Console.WriteLine($"《{title}》已被 {borrower} 借閱");
            return false;
        }
        
        if (string.IsNullOrWhiteSpace(borrowerName))
        {
            Console.WriteLine("借閱者姓名不可為空");
            return false;
        }
        
        isBorrowed = true;
        borrower = borrowerName;
        borrowDate = DateTime.Now;
        Console.WriteLine($"{borrowerName} 成功借閱《{title}》");
        return true;
    }
    
    public bool Return()
    {
        if (!isBorrowed)
        {
            Console.WriteLine($"《{title}》未被借出");
            return false;
        }
        
        Console.WriteLine($"{borrower} 歸還《{title}》（借閱 {DaysBorrowed} 天）");
        isBorrowed = false;
        borrower = null;
        borrowDate = null;
        return true;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"\n書名: {title}");
        Console.WriteLine($"作者: {author}");
        Console.WriteLine($"ISBN: {isbn}");
        Console.WriteLine($"狀態: {(isBorrowed ? $"已借出（借閱者: {borrower}，已借 {DaysBorrowed} 天）" : "可借閱")}");
    }
}

// 測試
Book book = new Book("978-1234567890", "C# 程式設計", "張三");
book.DisplayInfo();

book.Borrow("李四");
book.DisplayInfo();

book.Return();
book.DisplayInfo();
```
</details>

### 練習 3：建立溫度計類別
建立一個 Thermometer 類別，支援攝氏、華氏轉換，並限制溫度範圍。

<details>
<summary>💡 參考答案</summary>

```csharp
class Thermometer
{
    private double celsius;
    private const double MIN_TEMP = -273.15;  // 絕對零度
    private const double MAX_TEMP = 1000;     // 合理最高溫
    
    public double Celsius
    {
        get { return celsius; }
        set
        {
            if (value < MIN_TEMP)
            {
                Console.WriteLine($"溫度不能低於絕對零度 ({MIN_TEMP}°C)");
                celsius = MIN_TEMP;
            }
            else if (value > MAX_TEMP)
            {
                Console.WriteLine($"溫度不能超過 {MAX_TEMP}°C");
                celsius = MAX_TEMP;
            }
            else
            {
                celsius = value;
            }
        }
    }
    
    public double Fahrenheit
    {
        get { return celsius * 9 / 5 + 32; }
        set { Celsius = (value - 32) * 5 / 9; }
    }
    
    public double Kelvin
    {
        get { return celsius + 273.15; }
        set { Celsius = value - 273.15; }
    }
    
    public string Status
    {
        get
        {
            if (celsius < 0) return "結冰";
            if (celsius < 20) return "寒冷";
            if (celsius < 30) return "舒適";
            if (celsius < 40) return "炎熱";
            return "極熱";
        }
    }
    
    public Thermometer(double celsius)
    {
        Celsius = celsius;
    }
    
    public void DisplayReadings()
    {
        Console.WriteLine($"\n溫度讀數:");
        Console.WriteLine($"攝氏: {Celsius:F2}°C");
        Console.WriteLine($"華氏: {Fahrenheit:F2}°F");
        Console.WriteLine($"克氏: {Kelvin:F2}K");
        Console.WriteLine($"狀態: {Status}\n");
    }
    
    public void IncreaseTemperature(double amount)
    {
        if (amount > 0)
        {
            Celsius += amount;
            Console.WriteLine($"溫度上升 {amount}°C");
        }
    }
    
    public void DecreaseTemperature(double amount)
    {
        if (amount > 0)
        {
            Celsius -= amount;
            Console.WriteLine($"溫度下降 {amount}°C");
        }
    }
}

// 測試
Thermometer thermo = new Thermometer(25);
thermo.DisplayReadings();

thermo.IncreaseTemperature(10);
thermo.DisplayReadings();

thermo.Fahrenheit = 100;  // 設定華氏溫度
thermo.DisplayReadings();

thermo.Celsius = -300;  // 嘗試設定不合理的溫度
thermo.DisplayReadings();
```
</details>

### 練習 4：建立停車場管理系統
建立一個 ParkingLot 類別，管理車位和收費。

<details>
<summary>💡 參考答案</summary>

```csharp
class ParkingLot
{
    private int totalSpaces;
    private int occupiedSpaces;
    private decimal hourlyRate;
    private List<string> parkedCars = new List<string>();
    
    public int TotalSpaces => totalSpaces;
    public int OccupiedSpaces => occupiedSpaces;
    public int AvailableSpaces => totalSpaces - occupiedSpaces;
    public bool IsFull => occupiedSpaces >= totalSpaces;
    public decimal OccupancyRate => totalSpaces > 0 ? (decimal)occupiedSpaces / totalSpaces * 100 : 0;
    
    public decimal HourlyRate
    {
        get { return hourlyRate; }
        set
        {
            if (value >= 0)
                hourlyRate = value;
        }
    }
    
    public ParkingLot(int totalSpaces, decimal hourlyRate)
    {
        this.totalSpaces = totalSpaces > 0 ? totalSpaces : 10;
        this.hourlyRate = hourlyRate >= 0 ? hourlyRate : 30;
        this.occupiedSpaces = 0;
    }
    
    public bool ParkCar(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            Console.WriteLine("車牌號碼無效");
            return false;
        }
        
        if (parkedCars.Contains(licensePlate))
        {
            Console.WriteLine($"車牌 {licensePlate} 已在停車場內");
            return false;
        }
        
        if (IsFull)
        {
            Console.WriteLine("停車場已滿");
            return false;
        }
        
        parkedCars.Add(licensePlate);
        occupiedSpaces++;
        Console.WriteLine($"車輛 {licensePlate} 成功停車");
        return true;
    }
    
    public decimal RemoveCar(string licensePlate, int hours)
    {
        if (!parkedCars.Contains(licensePlate))
        {
            Console.WriteLine($"找不到車牌 {licensePlate}");
            return 0;
        }
        
        parkedCars.Remove(licensePlate);
        occupiedSpaces--;
        
        decimal fee = CalculateFee(hours);
        Console.WriteLine($"車輛 {licensePlate} 離場，停車 {hours} 小時，費用: ${fee}");
        return fee;
    }
    
    private decimal CalculateFee(int hours)
    {
        if (hours <= 0)
            return 0;
        
        return hours * hourlyRate;
    }
    
    public void DisplayStatus()
    {
        Console.WriteLine($"\n停車場狀態:");
        Console.WriteLine($"總車位: {totalSpaces}");
        Console.WriteLine($"已占用: {occupiedSpaces}");
        Console.WriteLine($"可用: {AvailableSpaces}");
        Console.WriteLine($"使用率: {OccupancyRate:F1}%");
        Console.WriteLine($"時費: ${hourlyRate}/小時\n");
    }
}

// 測試
ParkingLot parking = new ParkingLot(10, 30);
parking.DisplayStatus();

parking.ParkCar("ABC-1234");
parking.ParkCar("XYZ-5678");
parking.ParkCar("DEF-9999");

parking.DisplayStatus();

parking.RemoveCar("ABC-1234", 3);
parking.DisplayStatus();
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ 封裝的概念與重要性
✅ 存取修飾詞的使用
✅ 欄位與屬性的封裝技巧
✅ 方法封裝的最佳實踐
✅ 常見錯誤與解決方案

**建議接下來學習：**
- [03_Inheritance.cs](03_Inheritance.cs) - 繼承
- [04_Polymorphism.cs](04_Polymorphism.cs) - 多型
- [05_Interfaces.cs](05_Interfaces.cs) - 介面

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 存取修飾詞](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/classes-and-structs/access-modifiers)
- [Microsoft C# 文件 - 屬性](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [深入學習_SOLID原則.md](深入學習_SOLID原則.md) - 單一職責原則相關

---

**📌 提示**：建議實際執行 [02_Encapsulation.cs](02_Encapsulation.cs) 並嘗試練習題以加深理解！封裝是物件導向程式設計的基礎，務必充分掌握！
