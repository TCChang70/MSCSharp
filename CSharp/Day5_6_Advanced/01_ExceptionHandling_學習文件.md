# C# 例外處理 (Exception Handling) 學習文件

## 📚 目錄
1. [什麼是例外處理](#什麼是例外處理)
2. [基本語法：try-catch](#基本語法try-catch)
3. [多重 catch 區塊](#多重-catch-區塊)
4. [try-catch-finally](#try-catch-finally)
5. [拋出例外 (throw)](#拋出例外-throw)
6. [自訂例外類別](#自訂例外類別)
7. [using 語句與資源管理](#using-語句與資源管理)
8. [例外過濾器](#例外過濾器)
9. [最佳實踐](#最佳實踐)
10. [常見例外類型](#常見例外類型)

---

## 什麼是例外處理

### 定義
例外處理是一種機制，用於處理程式執行過程中發生的**非預期錯誤**，避免程式崩潰並提供優雅的錯誤處理方式。

### 為什麼需要例外處理？

**沒有例外處理的程式**：
```csharp
int[] numbers = { 1, 2, 3 };
Console.WriteLine(numbers[5]);  // 💥 程式崩潰！
// 後續程式碼無法執行
```

**有例外處理的程式**：
```csharp
try
{
    int[] numbers = { 1, 2, 3 };
    Console.WriteLine(numbers[5]);
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"錯誤: {ex.Message}");  // ✅ 優雅處理錯誤
}
// 程式繼續執行
```

### 核心概念
- **例外 (Exception)**：程式執行時發生的錯誤事件
- **拋出 (Throw)**：產生一個例外物件
- **捕捉 (Catch)**：攔截並處理例外
- **傳播 (Propagation)**：例外會沿著呼叫堆疊向上傳遞

---

## 基本語法：try-catch

### 語法結構

```csharp
try
{
    // 可能發生例外的程式碼
}
catch (ExceptionType ex)
{
    // 處理例外的程式碼
}
```

### 基本範例

```csharp
Console.WriteLine("--- 基本 try-catch ---");
try
{
    int[] numbers = { 1, 2, 3 };
    Console.WriteLine(numbers[5]); // 索引超出範圍
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($"錯誤: {ex.Message}");
}
```

**執行結果**：
```
錯誤: Index was outside the bounds of the array.
```

### 例外物件的屬性

```csharp
catch (Exception ex)
{
    Console.WriteLine($"訊息: {ex.Message}");        // 錯誤訊息
    Console.WriteLine($"堆疊追蹤: {ex.StackTrace}"); // 呼叫堆疊
    Console.WriteLine($"來源: {ex.Source}");         // 例外來源
    Console.WriteLine($"類型: {ex.GetType()}");      // 例外類型
}
```

---

## 多重 catch 區塊

### 語法規則
- 可以有多個 `catch` 區塊處理不同類型的例外
- **順序很重要**：從最具體到最一般
- 只會執行**第一個匹配**的 `catch` 區塊

### 完整範例

```csharp
Console.WriteLine("--- 多重 catch ---");
try
{
    Console.Write("請輸入一個數字: ");
    string input = Console.ReadLine();
    int number = int.Parse(input);      // 可能拋出 FormatException
    int result = 100 / number;          // 可能拋出 DivideByZeroException
    Console.WriteLine($"100 / {number} = {result}");
}
catch (FormatException)
{
    Console.WriteLine("錯誤: 輸入格式不正確");
}
catch (DivideByZeroException)
{
    Console.WriteLine("錯誤: 不能除以零");
}
catch (Exception ex)
{
    Console.WriteLine($"未預期的錯誤: {ex.Message}");
}
```

### 執行情境

| 輸入 | 拋出的例外 | 捕捉的 catch 區塊 |
|------|----------|-----------------|
| `abc` | `FormatException` | 第一個 catch |
| `0` | `DivideByZeroException` | 第二個 catch |
| `5` | 無例外 | 不執行任何 catch |

### ❌ 錯誤的順序

```csharp
try
{
    // ...
}
catch (Exception ex)  // ❌ 最一般的例外在前面
{
    Console.WriteLine("錯誤");
}
catch (FormatException ex)  // ⚠️ 永遠不會執行（編譯錯誤）
{
    Console.WriteLine("格式錯誤");
}
```

### ✅ 正確的順序

```csharp
try
{
    // ...
}
catch (FormatException ex)      // ✅ 具體例外在前
{
    Console.WriteLine("格式錯誤");
}
catch (DivideByZeroException ex) // ✅ 具體例外
{
    Console.WriteLine("除以零");
}
catch (Exception ex)             // ✅ 最一般的例外在最後
{
    Console.WriteLine("其他錯誤");
}
```

---

## try-catch-finally

### finally 的特性
- **一定會執行**：無論是否發生例外
- **用途**：清理資源（關閉檔案、釋放連線等）
- **執行時機**：在 try 或 catch 區塊結束後

### 語法結構

```csharp
try
{
    // 可能發生例外的程式碼
}
catch (Exception ex)
{
    // 處理例外
}
finally
{
    // 一定會執行的清理程式碼
}
```

### 完整範例

```csharp
Console.WriteLine("--- try-catch-finally ---");
FileStream file = null;
try
{
    file = new FileStream("test.txt", FileMode.Open);
    Console.WriteLine("檔案開啟成功");
    // 讀取檔案...
}
catch (FileNotFoundException)
{
    Console.WriteLine("檔案不存在");
}
finally
{
    // 無論是否發生例外都會執行
    if (file != null)
    {
        file.Close();
        Console.WriteLine("檔案已關閉");
    }
    Console.WriteLine("finally 區塊執行");
}
```

### 執行流程圖

```
情況 1：沒有例外
try → finally → 繼續執行

情況 2：有例外且被捕捉
try → catch → finally → 繼續執行

情況 3：有例外但未被捕捉
try → finally → 程式終止
```

### finally 一定會執行嗎？

**✅ 會執行的情況**：
- try 正常結束
- catch 捕捉到例外
- try 或 catch 中有 `return`

**❌ 不會執行的情況**：
- 程式被強制終止（Environment.Exit()）
- 電源故障、系統崩潰
- 無窮迴圈卡住

```csharp
try
{
    Console.WriteLine("Try");
    return;  // 即使有 return，finally 還是會執行
}
finally
{
    Console.WriteLine("Finally");  // ✅ 還是會執行
}
```

---

## 拋出例外 (throw)

### 使用 throw 的時機
- 偵測到無效的輸入或狀態
- 業務邏輯驗證失敗
- 無法繼續執行的情況

### 基本語法

```csharp
throw new ExceptionType("錯誤訊息");
```

### 範例：驗證方法

```csharp
static void CheckAge(int age)
{
    if (age < 18)
    {
        throw new ArgumentException("年齡必須大於或等於 18 歲");
    }
    Console.WriteLine("年齡驗證通過");
}

// 使用
try
{
    CheckAge(15);  // 拋出例外
}
catch (ArgumentException ex)
{
    Console.WriteLine($"驗證失敗: {ex.Message}");
}
```

### 重新拋出例外

```csharp
// ❌ 不建議：會遺失堆疊追蹤
catch (Exception ex)
{
    Console.WriteLine("發生錯誤");
    throw ex;  // 重設堆疊追蹤
}

// ✅ 建議：保留原始堆疊追蹤
catch (Exception ex)
{
    Console.WriteLine("發生錯誤");
    throw;  // 重新拋出原始例外
}

// ✅ 包裝例外
catch (Exception ex)
{
    throw new ApplicationException("自訂錯誤訊息", ex);  // ex 成為 InnerException
}
```

---

## 自訂例外類別

### 為什麼需要自訂例外？
- 提供**更具體的錯誤資訊**
- 攜帶**額外的資料**
- 符合**業務邏輯**需求

### 自訂例外的標準寫法

```csharp
// 自訂例外類別
class InsufficientFundsException : Exception
{
    // 額外的屬性
    public decimal CurrentBalance { get; }
    public decimal AttemptedAmount { get; }

    // 建構子
    public InsufficientFundsException(decimal balance, decimal amount)
        : base($"餘額不足。餘額: ${balance}，嘗試提款: ${amount}")
    {
        CurrentBalance = balance;
        AttemptedAmount = amount;
    }
}
```

### 最佳實踐：三個建構子

```csharp
class MyCustomException : Exception
{
    // 1. 無參數建構子
    public MyCustomException()
    {
    }

    // 2. 帶訊息的建構子
    public MyCustomException(string message)
        : base(message)
    {
    }

    // 3. 帶訊息和內部例外的建構子
    public MyCustomException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
```

### 完整使用範例

```csharp
// 使用自訂例外的類別
class BankAccount
{
    private decimal balance;

    public BankAccount(decimal initialBalance)
    {
        balance = initialBalance;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > balance)
        {
            // 拋出自訂例外
            throw new InsufficientFundsException(balance, amount);
        }
        balance -= amount;
        Console.WriteLine($"提款成功: ${amount}");
    }
}

// 使用
try
{
    BankAccount account = new BankAccount(1000);
    account.Withdraw(1500);  // 拋出 InsufficientFundsException
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine($"交易失敗: {ex.Message}");
    Console.WriteLine($"目前餘額: ${ex.CurrentBalance}");
    Console.WriteLine($"嘗試提款: ${ex.AttemptedAmount}");
}
```

**執行結果**：
```
交易失敗: 餘額不足。餘額: $1000，嘗試提款: $1500
目前餘額: $1000
嘗試提款: $1500
```

---

## using 語句與資源管理

### 什麼是 IDisposable？
實作 `IDisposable` 介面的物件需要手動釋放資源（如檔案、資料庫連線、網路連線）。

### 傳統方式（繁瑣）

```csharp
StreamWriter writer = null;
try
{
    writer = new StreamWriter("log.txt");
    writer.WriteLine("日誌內容");
}
catch (Exception ex)
{
    Console.WriteLine($"錯誤: {ex.Message}");
}
finally
{
    if (writer != null)
    {
        writer.Dispose();  // 手動釋放資源
    }
}
```

### ✅ 使用 using 語句（推薦）

```csharp
try
{
    using (StreamWriter writer = new StreamWriter("log.txt"))
    {
        writer.WriteLine($"日誌時間: {DateTime.Now}");
        writer.WriteLine("程式執行正常");
        Console.WriteLine("日誌寫入成功");
    }  // writer 會自動呼叫 Dispose()
}
catch (Exception ex)
{
    Console.WriteLine($"日誌寫入失敗: {ex.Message}");
}
```

### C# 8.0+ 簡化語法

```csharp
try
{
    using StreamWriter writer = new StreamWriter("log.txt");  // 沒有大括號
    writer.WriteLine("日誌內容");
    // 在 writer 的作用域結束時自動 Dispose
}
catch (Exception ex)
{
    Console.WriteLine($"錯誤: {ex.Message}");
}
```

### using 的工作原理

```csharp
// 編譯器會將 using 轉換成：
{
    StreamWriter writer = new StreamWriter("log.txt");
    try
    {
        writer.WriteLine("內容");
    }
    finally
    {
        if (writer != null)
            ((IDisposable)writer).Dispose();
    }
}
```

### 常見的 IDisposable 物件
- `FileStream`、`StreamReader`、`StreamWriter`
- `SqlConnection`、`SqlCommand`
- `HttpClient`
- `Graphics`、`Bitmap`

---

## 例外過濾器

### C# 6.0 新功能：when 關鍵字

```csharp
catch (ExceptionType ex) when (condition)
{
    // 只有當 condition 為 true 時才執行
}
```

### 基本範例

```csharp
Console.WriteLine("--- 例外過濾器 ---");
try
{
    int value = -5;
    if (value < 0)
        throw new ArgumentException("值不能為負數", nameof(value));
}
catch (ArgumentException ex) when (ex.ParamName == "value")
{
    Console.WriteLine($"參數錯誤: {ex.Message}");
}
```

### 進階應用

```csharp
// 1. 根據錯誤碼篩選
catch (HttpRequestException ex) when (ex.StatusCode == 404)
{
    Console.WriteLine("找不到資源");
}
catch (HttpRequestException ex) when (ex.StatusCode == 500)
{
    Console.WriteLine("伺服器錯誤");
}

// 2. 根據訊息內容篩選
catch (Exception ex) when (ex.Message.Contains("timeout"))
{
    Console.WriteLine("連線逾時");
}

// 3. 記錄日誌但不處理（總是回傳 false）
catch (Exception ex) when (Log(ex))
{
    // 永遠不會執行，因為 Log 回傳 false
}

static bool Log(Exception ex)
{
    Console.WriteLine($"記錄錯誤: {ex}");
    return false;  // 不捕捉，繼續傳播
}
```

### 優勢
- **更精確的例外處理**
- **避免巢狀 if**
- **可以在不捕捉例外的情況下記錄日誌**

---

## 最佳實踐

### 1. 只捕捉你能處理的例外

❌ **不好**：
```csharp
try
{
    // 程式碼
}
catch (Exception)
{
    // 吞掉所有例外，什麼都不做
}
```

✅ **好**：
```csharp
try
{
    // 程式碼
}
catch (FileNotFoundException ex)
{
    // 處理特定例外
    Console.WriteLine($"檔案不存在: {ex.FileName}");
}
// 讓其他例外向上傳播
```

### 2. 不要使用例外控制正常流程

❌ **不好**：
```csharp
try
{
    int number = int.Parse(input);
}
catch (FormatException)
{
    number = 0;  // 用例外處理正常邏輯
}
```

✅ **好**：
```csharp
if (int.TryParse(input, out int number))
{
    // 使用 number
}
else
{
    number = 0;  // 正常的條件判斷
}
```

### 3. 提供有意義的錯誤訊息

❌ **不好**：
```csharp
throw new Exception("錯誤");  // 訊息太籠統
```

✅ **好**：
```csharp
throw new ArgumentException(
    $"年齡 {age} 無效。年齡必須介於 0 到 120 之間。",
    nameof(age)
);
```

### 4. 保留例外的堆疊追蹤

❌ **不好**：
```csharp
catch (Exception ex)
{
    throw ex;  // 遺失原始堆疊追蹤
}
```

✅ **好**：
```csharp
catch (Exception ex)
{
    throw;  // 保留堆疊追蹤
}
```

### 5. 在最終邊界捕捉所有例外

```csharp
static void Main()
{
    try
    {
        // 應用程式入口
        RunApplication();
    }
    catch (Exception ex)
    {
        // 記錄未處理的例外
        LogError(ex);
        Console.WriteLine("應用程式發生嚴重錯誤");
    }
}
```

### 6. 適當使用 finally 或 using

```csharp
// ✅ 使用 using 自動管理資源
using (var connection = new SqlConnection(connectionString))
{
    // 使用 connection
}  // 自動關閉連線

// ✅ 或使用 finally 手動管理
SqlConnection connection = null;
try
{
    connection = new SqlConnection(connectionString);
    // 使用 connection
}
finally
{
    connection?.Dispose();
}
```

### 7. 例外命名規範

```csharp
✅ InsufficientFundsException      // 以 Exception 結尾
✅ InvalidUserNameException
✅ DatabaseConnectionException

❌ InsufficientFunds               // 缺少 Exception 後綴
❌ InvalidUser
```

---

## 常見例外類型

### 系統例外

| 例外類型 | 說明 | 常見情境 |
|---------|------|---------|
| `ArgumentException` | 參數無效 | 方法接收到無效的參數值 |
| `ArgumentNullException` | 參數為 null | 不允許 null 的參數收到 null |
| `ArgumentOutOfRangeException` | 參數超出範圍 | 索引或數值超出允許範圍 |
| `IndexOutOfRangeException` | 陣列索引超出範圍 | 存取陣列時索引過大或過小 |
| `NullReferenceException` | 物件參考為 null | 存取 null 物件的成員 |
| `DivideByZeroException` | 除以零 | 整數除法的除數為 0 |
| `FormatException` | 格式不正確 | 字串轉換失敗 |
| `InvalidOperationException` | 無效的操作 | 物件狀態不允許此操作 |
| `FileNotFoundException` | 檔案不存在 | 開啟不存在的檔案 |
| `IOException` | I/O 錯誤 | 讀寫檔案時發生錯誤 |
| `OutOfMemoryException` | 記憶體不足 | 系統記憶體耗盡 |
| `StackOverflowException` | 堆疊溢位 | 遞迴太深 |

### 範例對照表

```csharp
// ArgumentNullException
public void SetName(string name)
{
    if (name == null)
        throw new ArgumentNullException(nameof(name));
}

// ArgumentOutOfRangeException
public void SetAge(int age)
{
    if (age < 0 || age > 120)
        throw new ArgumentOutOfRangeException(nameof(age), "年齡必須介於 0 到 120");
}

// InvalidOperationException
public void Close()
{
    if (!isOpen)
        throw new InvalidOperationException("無法關閉未開啟的連線");
}

// FormatException
int.Parse("abc");  // 拋出 FormatException

// NullReferenceException
string text = null;
int length = text.Length;  // 拋出 NullReferenceException
```

---

## 💡 重點整理

1. **try-catch**：捕捉和處理例外，避免程式崩潰
2. **多重 catch**：按具體到一般的順序處理不同例外
3. **finally**：無論是否發生例外都會執行，用於清理資源
4. **throw**：主動拋出例外，用於驗證和錯誤通知
5. **自訂例外**：繼承 `Exception`，攜帶額外資訊
6. **using 語句**：自動管理 IDisposable 物件，確保資源釋放
7. **例外過濾器**：使用 `when` 關鍵字更精確地捕捉例外
8. **最佳實踐**：
   - 只捕捉能處理的例外
   - 不使用例外控制正常流程
   - 提供有意義的錯誤訊息
   - 保留堆疊追蹤資訊

---

## 📝 練習題

### 基礎題

1. **安全的除法計算器**
   ```csharp
   // 實作一個 SafeDivide 方法
   // 要求：處理除以零的例外，回傳錯誤訊息
   static double SafeDivide(int a, int b)
   {
       // 你的程式碼
   }
   ```

2. **檔案讀取**
   ```csharp
   // 讀取檔案內容，處理檔案不存在的情況
   // 使用 try-catch-finally 確保檔案正確關閉
   ```

### 進階題

3. **自訂驗證例外**
   ```csharp
   // 建立 InvalidEmailException 類別
   // 攜帶錯誤的 Email 資訊
   // 實作一個 ValidateEmail 方法使用此例外
   ```

4. **多重例外處理**
   ```csharp
   // 建立一個 CalculateAverage 方法
   // 處理：
   // - 陣列為 null (ArgumentNullException)
   // - 陣列為空 (ArgumentException)
   // - 包含無效值 (自訂例外)
   ```

### 挑戰題

5. **重試機制**
   ```csharp
   // 實作一個 RetryOperation 方法
   // 當操作失敗時自動重試最多 3 次
   // 使用例外處理和迴圈
   static T RetryOperation<T>(Func<T> operation, int maxRetries = 3)
   {
       // 你的程式碼
   }
   ```

6. **資源管理系統**
   ```csharp
   // 建立一個 DatabaseConnection 類別
   // 實作 IDisposable 介面
   // 確保連線在使用後正確關閉
   // 處理連線失敗的例外
   ```

---

## 🎯 實戰範例：完整的錯誤處理系統

```csharp
class UserService
{
    public User CreateUser(string name, string email, int age)
    {
        try
        {
            // 驗證輸入
            ValidateInput(name, email, age);
            
            // 建立使用者
            User user = new User { Name = name, Email = email, Age = age };
            
            // 儲存到資料庫
            SaveToDatabase(user);
            
            return user;
        }
        catch (ValidationException ex)
        {
            // 記錄驗證錯誤
            LogError($"驗證失敗: {ex.Message}");
            throw;  // 重新拋出給呼叫者處理
        }
        catch (DatabaseException ex)
        {
            // 記錄資料庫錯誤
            LogError($"資料庫錯誤: {ex.Message}");
            throw new ApplicationException("無法建立使用者", ex);
        }
        catch (Exception ex)
        {
            // 記錄未預期的錯誤
            LogError($"未預期的錯誤: {ex}");
            throw;
        }
    }
    
    private void ValidateInput(string name, string email, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("名稱不能為空");
            
        if (!email.Contains("@"))
            throw new ValidationException("Email 格式無效");
            
        if (age < 0 || age > 120)
            throw new ValidationException("年齡必須介於 0 到 120");
    }
    
    private void SaveToDatabase(User user)
    {
        using (var connection = new DatabaseConnection())
        {
            connection.Save(user);
        }  // 自動關閉連線
    }
    
    private void LogError(string message)
    {
        try
        {
            using (var writer = new StreamWriter("errors.log", append: true))
            {
                writer.WriteLine($"{DateTime.Now}: {message}");
            }
        }
        catch
        {
            // 記錄失敗也不影響主要流程
        }
    }
}

// 自訂例外
class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

class DatabaseException : Exception
{
    public DatabaseException(string message, Exception inner) 
        : base(message, inner) { }
}
```

---

## 📚 延伸學習

- 非同步例外處理 (`async/await` 中的 try-catch)
- AggregateException（多個例外的容器）
- ExceptionDispatchInfo（捕捉和重新拋出例外）
- Global Exception Handling（全域例外處理）
- Structured Exception Handling (SEH)
