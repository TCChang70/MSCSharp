# C# Async/Await 完整教學文件

## 📚 目錄
1. [概念與基礎](#1-概念與基礎)
2. [為什麼需要非同步程式設計](#2-為什麼需要非同步程式設計)
3. [Task 與非同步基礎](#3-task-與非同步基礎)
4. [Async/Await 語法詳解](#4-asyncawait-語法詳解)
5. [錯誤處理與除錯](#5-錯誤處理與除錯)
6. [取消操作 (CancellationToken)](#6-取消操作-cancellationtoken)
7. [進階主題](#7-進階主題)
8. [最佳實踐與常見陷阱](#8-最佳實踐與常見陷阱)
9. [實戰範例](#9-實戰範例)
10. [練習題](#10-練習題)
11. [速查表](#11-速查表)

---

## 1. 概念與基礎

### 1.1 什麼是非同步程式設計？
非同步程式設計允許程式在等待耗時操作（如網路請求、檔案讀寫、資料庫查詢）時，不會阻塞當前執行緒，而是讓執行緒去處理其他工作。

```csharp
// 🔴 同步方式 - 阻塞執行緒
public void DownloadFile(string url)
{
    var client = new HttpClient();
    var result = client.GetStringAsync(url).Result; // ❌ 阻塞，執行緒被卡住
    Console.WriteLine("下載完成");
}

// ✅ 非同步方式 - 不阻塞執行緒
public async Task DownloadFileAsync(string url)
{
    var client = new HttpClient();
    var result = await client.GetStringAsync(url); // ✅ 不阻塞，執行緒可處理其他工作
    Console.WriteLine("下載完成");
}
```

### 1.2 非同步 ≠ 多執行緒
**重要觀念：**
- 非同步不一定需要多執行緒
- `await` 不會創建新執行緒
- 非同步主要用於 I/O 密集型操作（網路、磁碟、資料庫）
- CPU 密集型操作需要使用 `Task.Run` 在背景執行緒執行

```csharp
// I/O 密集型 - 使用 async/await（不需要額外執行緒）
public async Task<string> ReadFileAsync(string path)
{
    return await File.ReadAllTextAsync(path);
}

// CPU 密集型 - 使用 Task.Run（需要背景執行緒）
public Task<int> CalculateAsync(int[] numbers)
{
    return Task.Run(() => numbers.Sum()); // 在背景執行緒執行
}
```

---

## 2. 為什麼需要非同步程式設計

### 2.1 同步程式設計的問題

#### 問題 1: 執行緒阻塞
```csharp
public void ProcessOrders()
{
    var order1 = GetOrder(1);    // 等待 2 秒
    var order2 = GetOrder(2);    // 等待 2 秒
    var order3 = GetOrder(3);    // 等待 2 秒
    // 總共需要 6 秒，執行緒被阻塞
}
```

#### 問題 2: UI 凍結
```csharp
// WPF/WinForms 應用程式
private void Button_Click(object sender, EventArgs e)
{
    // ❌ UI 執行緒被阻塞，視窗凍結
    var data = DownloadLargeFile();
    textBox.Text = data;
}
```

#### 問題 3: 伺服器資源浪費
```csharp
// ASP.NET Core API
[HttpGet]
public IActionResult GetData()
{
    var data = _database.Query().ToList(); // ❌ 執行緒等待資料庫，無法處理其他請求
    return Ok(data);
}
```

### 2.2 非同步程式設計的優勢

#### 優勢 1: 提高回應性
```csharp
// ✅ UI 保持回應
private async void Button_Click(object sender, EventArgs e)
{
    var data = await DownloadLargeFileAsync();
    textBox.Text = data;
    // UI 可以繼續處理使用者輸入
}
```

#### 優勢 2: 提高吞吐量
```csharp
// ✅ ASP.NET Core - 執行緒池可以處理更多請求
[HttpGet]
public async Task<IActionResult> GetDataAsync()
{
    var data = await _database.Query().ToListAsync();
    return Ok(data);
}
```

#### 優勢 3: 並行處理
```csharp
public async Task ProcessOrdersAsync()
{
    // 同時發起三個請求
    var task1 = GetOrderAsync(1);
    var task2 = GetOrderAsync(2);
    var task3 = GetOrderAsync(3);
    
    // 等待所有請求完成
    await Task.WhenAll(task1, task2, task3);
    // 總共只需要約 2 秒（並行執行）
}
```

### 2.3 適用場景

| 場景 | 是否適合非同步 | 說明 |
|------|---------------|------|
| HTTP 請求 | ✅ 非常適合 | I/O 密集，等待時間長 |
| 資料庫查詢 | ✅ 非常適合 | I/O 密集，釋放執行緒 |
| 檔案讀寫 | ✅ 適合 | I/O 操作 |
| 簡單計算 | ❌ 不適合 | CPU 密集，無等待時間 |
| 大量計算 | ⚠️ 使用 Task.Run | 需要背景執行緒 |

---

## 3. Task 與非同步基礎

### 3.1 認識 Task

#### Task 的本質
```csharp
// Task 代表一個非同步操作
Task task = DoSomethingAsync();

// Task<T> 代表一個有返回值的非同步操作
Task<string> taskWithResult = GetDataAsync();
```

#### Task 的狀態
```csharp
Task task = SomeAsyncOperation();

// Task 的生命週期狀態
switch (task.Status)
{
    case TaskStatus.Created:
        Console.WriteLine("已建立，但尚未啟動");
        break;
    case TaskStatus.WaitingForActivation:
        Console.WriteLine("等待內部啟動");
        break;
    case TaskStatus.WaitingToRun:
        Console.WriteLine("已排程，等待執行");
        break;
    case TaskStatus.Running:
        Console.WriteLine("正在執行");
        break;
    case TaskStatus.RanToCompletion:
        Console.WriteLine("✅ 成功完成");
        break;
    case TaskStatus.Faulted:
        Console.WriteLine("❌ 發生例外");
        break;
    case TaskStatus.Canceled:
        Console.WriteLine("⚠️ 已取消");
        break;
}
```

### 3.2 建立 Task

#### 方法 1: 使用 async/await（推薦）
```csharp
public async Task<string> GetDataAsync()
{
    await Task.Delay(1000);
    return "Hello";
}
```

#### 方法 2: Task.Run（CPU 密集型）
```csharp
public Task<int> CalculateAsync()
{
    return Task.Run(() =>
    {
        // CPU 密集型運算
        int sum = 0;
        for (int i = 0; i < 1000000; i++)
        {
            sum += i;
        }
        return sum;
    });
}
```

#### 方法 3: Task.FromResult（立即返回）
```csharp
public Task<int> GetCachedValueAsync()
{
    // 如果值已經在快取中，直接返回
    if (_cache.TryGetValue("key", out int value))
    {
        return Task.FromResult(value); // 不需要真正的非同步操作
    }
    
    return FetchFromDatabaseAsync();
}
```

#### 方法 4: TaskCompletionSource（手動控制）
```csharp
public Task<string> WaitForUserInputAsync()
{
    var tcs = new TaskCompletionSource<string>();
    
    // 在某個事件中完成 Task
    _userInputReceived += (sender, input) =>
    {
        tcs.SetResult(input);
    };
    
    return tcs.Task;
}
```

### 3.3 Task vs ValueTask

#### Task 的特性
```csharp
// Task 是引用類型，會分配在堆積（Heap）上
public async Task<int> GetValueAsync()
{
    await Task.Delay(100);
    return 42;
}
```

#### ValueTask 的優勢
```csharp
// ValueTask 是值類型，避免不必要的堆積分配
public ValueTask<int> GetCachedValueAsync()
{
    if (_cache.TryGetValue("key", out int value))
    {
        // 同步完成，不分配 Task 物件
        return new ValueTask<int>(value);
    }
    
    // 需要非同步操作時才分配
    return new ValueTask<int>(FetchFromDatabaseAsync());
}
```

#### 使用建議
```csharp
// ✅ 使用 Task 的情況
// - 大多數情況下的預設選擇
// - 需要多次 await 同一個結果
// - 需要使用 Task 的其他方法（WhenAll, WhenAny 等）

// ✅ 使用 ValueTask 的情況
// - 高效能場景，經常同步完成
// - 只會被 await 一次
public ValueTask<User> GetUserAsync(int id)
{
    if (_cache.TryGetValue(id, out var user))
        return new ValueTask<User>(user); // 快取命中，無分配
    
    return new ValueTask<User>(LoadUserFromDbAsync(id)); // 快取未命中
}
```

---

## 4. Async/Await 語法詳解

### 4.1 基本語法

#### async 關鍵字
```csharp
// ✅ 正確的 async 方法簽章
public async Task DoWorkAsync()
{
    await Task.Delay(1000);
}

public async Task<string> GetDataAsync()
{
    await Task.Delay(1000);
    return "data";
}

// ⚠️ 僅用於事件處理器
public async void Button_Click(object sender, EventArgs e)
{
    await DoWorkAsync();
}

// ❌ 錯誤：async 方法不能返回 void（除非是事件處理器）
// public async void DoWorkAsync() // 避免使用
```

#### await 關鍵字
```csharp
public async Task ProcessDataAsync()
{
    // await 會：
    // 1. 檢查 Task 是否已完成
    // 2. 如果未完成，暫停方法執行並返回
    // 3. Task 完成後，從暫停處繼續執行
    
    string data = await GetDataAsync();
    Console.WriteLine(data); // Task 完成後才執行
}
```

### 4.2 執行流程詳解

```csharp
public static async Task Main()
{
    Console.WriteLine("1. 開始");
    
    await ProcessAsync();
    
    Console.WriteLine("5. 結束");
}

public static async Task ProcessAsync()
{
    Console.WriteLine("2. ProcessAsync 開始");
    
    // 遇到 await，方法暫停，控制權返回給呼叫者
    await Task.Delay(1000);
    
    // Delay 完成後，從這裡繼續執行
    Console.WriteLine("4. ProcessAsync 繼續");
}

// 輸出順序：
// 1. 開始
// 2. ProcessAsync 開始
// （等待 1 秒）
// 4. ProcessAsync 繼續
// 5. 結束
```

### 4.3 返回類型規則

```csharp
// ✅ Task - 無返回值的非同步方法
public async Task SendEmailAsync()
{
    await _emailService.SendAsync();
    // 不需要 return
}

// ✅ Task<T> - 有返回值的非同步方法
public async Task<User> GetUserAsync(int id)
{
    var user = await _database.Users.FindAsync(id);
    return user; // 返回 User，方法返回 Task<User>
}

// ⚠️ async void - 僅用於事件處理器
public async void Button_Click(object sender, EventArgs e)
{
    await ProcessAsync();
    // 無法捕捉例外，無法被 await
}

// ✅ ValueTask<T> - 高效能場景
public async ValueTask<int> GetCountAsync()
{
    return await _cache.GetOrAddAsync("count", () => _db.Count());
}
```

### 4.4 多個 await 的串聯

#### 順序執行（Sequential）
```csharp
public async Task<decimal> CalculateTotalAsync()
{
    // 依序執行，每次等待完成後才執行下一個
    var user = await GetUserAsync();           // 1 秒
    var orders = await GetOrdersAsync(user.Id); // 2 秒
    var total = await CalculateAsync(orders);  // 1 秒
    
    return total; // 總共 4 秒
}
```

#### 並行執行（Concurrent）
```csharp
public async Task<decimal> CalculateTotalFastAsync()
{
    // 同時發起多個請求
    var userTask = GetUserAsync();
    var settingsTask = GetSettingsAsync();
    
    // 等待所有請求完成
    await Task.WhenAll(userTask, settingsTask);
    
    // 取得結果
    var user = await userTask;       // 已完成，立即返回
    var settings = await settingsTask; // 已完成，立即返回
    
    // 總共約 2 秒（取決於最慢的那個）
}
```

---

## 5. 錯誤處理與除錯

### 5.1 例外處理

#### 基本 try-catch
```csharp
public async Task ProcessDataAsync()
{
    try
    {
        var data = await GetDataAsync();
        await SaveDataAsync(data);
    }
    catch (HttpRequestException ex)
    {
        // 處理網路錯誤
        _logger.LogError(ex, "網路請求失敗");
        throw;
    }
    catch (Exception ex)
    {
        // 處理其他錯誤
        _logger.LogError(ex, "處理資料時發生錯誤");
        throw;
    }
    finally
    {
        // 清理資源
        _logger.LogInformation("處理完成");
    }
}
```

#### 多個 Task 的例外處理
```csharp
public async Task ProcessMultipleAsync()
{
    var task1 = GetDataAsync(1);
    var task2 = GetDataAsync(2);
    var task3 = GetDataAsync(3);
    
    try
    {
        // WhenAll 會等待所有 Task 完成
        await Task.WhenAll(task1, task2, task3);
    }
    catch (Exception ex)
    {
        // 只會捕捉到第一個例外
        _logger.LogError(ex, "有一個或多個操作失敗");
        
        // 要取得所有例外，需要檢查每個 Task
        if (task1.IsFaulted)
            _logger.LogError(task1.Exception, "Task1 失敗");
        if (task2.IsFaulted)
            _logger.LogError(task2.Exception, "Task2 失敗");
        if (task3.IsFaulted)
            _logger.LogError(task3.Exception, "Task3 失敗");
    }
}
```

#### AggregateException 處理
```csharp
public async Task HandleAggregateExceptionAsync()
{
    try
    {
        var tasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(ProcessItemAsync(i));
        }
        
        await Task.WhenAll(tasks);
    }
    catch (Exception)
    {
        // 取得所有例外
        foreach (var task in tasks.Where(t => t.IsFaulted))
        {
            foreach (var ex in task.Exception.InnerExceptions)
            {
                _logger.LogError(ex, "處理項目失敗");
            }
        }
    }
}
```

### 5.2 常見錯誤

#### 錯誤 1: 忘記 await（Fire and Forget）
```csharp
// ❌ 錯誤：沒有 await，例外會被忽略
public async Task BadMethodAsync()
{
    ProcessDataAsync(); // 缺少 await，方法立即返回
    Console.WriteLine("完成"); // 實際上還沒完成
}

// ✅ 正確
public async Task GoodMethodAsync()
{
    await ProcessDataAsync(); // 等待完成
    Console.WriteLine("完成"); // 真的完成了
}

// ✅ 如果真的需要 Fire and Forget
public async Task FireAndForgetMethodAsync()
{
    _ = ProcessDataAsync().ContinueWith(t =>
    {
        if (t.IsFaulted)
            _logger.LogError(t.Exception, "背景任務失敗");
    });
}
```

#### 錯誤 2: 使用 .Result 或 .Wait()（死鎖）
```csharp
// ❌ 錯誤：可能導致死鎖（特別是在 UI 或 ASP.NET 環境）
public void BadMethod()
{
    var result = GetDataAsync().Result; // 阻塞執行緒，可能死鎖
}

// ✅ 正確：使用 async/await
public async Task GoodMethodAsync()
{
    var result = await GetDataAsync();
}
```

#### 錯誤 3: async void 的濫用
```csharp
// ❌ 錯誤：無法捕捉例外，無法被 await
public async void BadMethodAsync()
{
    await ProcessDataAsync();
    // 例外會直接拋到 SynchronizationContext
}

// ✅ 正確：返回 Task
public async Task GoodMethodAsync()
{
    await ProcessDataAsync();
}

// ✅ 例外：事件處理器可以使用 async void
private async void Button_Click(object sender, EventArgs e)
{
    try
    {
        await ProcessDataAsync();
    }
    catch (Exception ex)
    {
        // 必須在這裡處理例外
        MessageBox.Show($"錯誤：{ex.Message}");
    }
}
```

### 5.3 除錯技巧

#### 使用 Task 名稱
```csharp
public async Task ProcessAsync()
{
    var getUserTask = GetUserAsync();
    getUserTask.ConfigureAwait(false); // 除錯時可以看到 Task 名稱
    
    var user = await getUserTask;
}
```

#### 記錄 Task 狀態
```csharp
public async Task MonitorTaskAsync()
{
    var task = LongRunningOperationAsync();
    
    while (!task.IsCompleted)
    {
        _logger.LogInformation($"Task 狀態: {task.Status}");
        await Task.Delay(100);
    }
    
    if (task.IsFaulted)
        _logger.LogError(task.Exception, "Task 失敗");
    else if (task.IsCanceled)
        _logger.LogWarning("Task 已取消");
    else
        _logger.LogInformation("Task 成功完成");
}
```

---

## 6. 取消操作 (CancellationToken)

### 6.1 基本用法

```csharp
public async Task ProcessDataAsync(CancellationToken cancellationToken)
{
    for (int i = 0; i < 100; i++)
    {
        // 檢查是否已請求取消
        cancellationToken.ThrowIfCancellationRequested();
        
        // 或手動檢查
        if (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("操作已取消");
            return;
        }
        
        await ProcessItemAsync(i, cancellationToken);
    }
}

// 呼叫方
public async Task CallProcessAsync()
{
    var cts = new CancellationTokenSource();
    
    // 5 秒後自動取消
    cts.CancelAfter(TimeSpan.FromSeconds(5));
    
    try
    {
        await ProcessDataAsync(cts.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("操作已取消");
    }
    finally
    {
        cts.Dispose();
    }
}
```

### 6.2 進階場景

#### 組合多個 CancellationToken
```csharp
public async Task ProcessWithTimeoutAsync(CancellationToken userToken)
{
    // 建立超時 token
    using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
    
    // 組合使用者的 token 和超時 token
    using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
        userToken, timeoutCts.Token);
    
    try
    {
        await ProcessDataAsync(linkedCts.Token);
    }
    catch (OperationCanceledException)
    {
        if (timeoutCts.Token.IsCancellationRequested)
            _logger.LogWarning("操作超時");
        else
            _logger.LogInformation("使用者取消操作");
    }
}
```

#### 取消通知
```csharp
public async Task MonitorCancellationAsync(CancellationToken cancellationToken)
{
    // 註冊取消回呼
    using var registration = cancellationToken.Register(() =>
    {
        _logger.LogInformation("收到取消請求");
    });
    
    try
    {
        await LongRunningOperationAsync(cancellationToken);
    }
    catch (OperationCanceledException)
    {
        _logger.LogInformation("操作已取消");
    }
}
```

#### HTTP 請求取消
```csharp
public async Task<string> FetchDataAsync(string url, CancellationToken cancellationToken)
{
    using var client = new HttpClient();
    
    try
    {
        // HttpClient 支援 CancellationToken
        var response = await client.GetAsync(url, cancellationToken);
        return await response.Content.ReadAsStringAsync();
    }
    catch (OperationCanceledException)
    {
        _logger.LogInformation("HTTP 請求已取消");
        throw;
    }
}
```

---

## 7. 進階主題

### 7.1 ConfigureAwait

#### ConfigureAwait(false)
```csharp
// 程式庫程式碼：不需要回到原始 SynchronizationContext
public async Task<string> LibraryMethodAsync()
{
    var data = await GetDataAsync().ConfigureAwait(false);
    // 這之後的程式碼可能在不同執行緒上執行
    return ProcessData(data);
}

// 應用程式程式碼：需要回到原始 context（如 UI 執行緒）
public async Task UpdateUIAsync()
{
    var data = await GetDataAsync(); // 預設 ConfigureAwait(true)
    // 這之後的程式碼在原始 SynchronizationContext 執行
    textBox.Text = data; // 可以安全地更新 UI
}
```

#### 使用建議
```csharp
// ✅ 類別庫：使用 ConfigureAwait(false) 提高效能
public class DataService
{
    public async Task<Data> GetDataAsync()
    {
        return await _client.GetAsync().ConfigureAwait(false);
    }
}

// ✅ UI 應用程式：不使用 ConfigureAwait（或使用 true）
public class ViewModel
{
    public async Task LoadDataAsync()
    {
        var data = await _service.GetDataAsync();
        this.Data = data; // 需要在 UI 執行緒上
    }
}

// ✅ ASP.NET Core：通常不需要 ConfigureAwait
// ASP.NET Core 沒有 SynchronizationContext
public class Controller : ControllerBase
{
    public async Task<IActionResult> GetAsync()
    {
        var data = await _service.GetDataAsync();
        return Ok(data);
    }
}
```

### 7.2 IAsyncEnumerable<T>

#### 基本用法（C# 8.0+）
```csharp
public async IAsyncEnumerable<int> GenerateNumbersAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    for (int i = 0; i < 100; i++)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        await Task.Delay(100, cancellationToken); // 模擬非同步操作
        
        yield return i;
    }
}

// 使用
public async Task ConsumeNumbersAsync()
{
    await foreach (var number in GenerateNumbersAsync())
    {
        Console.WriteLine(number);
    }
}
```

#### 實際應用：資料庫分頁查詢
```csharp
public async IAsyncEnumerable<User> GetUsersAsync(
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    int page = 0;
    const int pageSize = 100;
    
    while (true)
    {
        var users = await _db.Users
            .Skip(page * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        if (users.Count == 0)
            break;
        
        foreach (var user in users)
        {
            yield return user;
        }
        
        page++;
    }
}

// 使用：逐筆處理大量資料，避免記憶體溢出
public async Task ProcessAllUsersAsync()
{
    await foreach (var user in GetUsersAsync())
    {
        await ProcessUserAsync(user);
        // 不需要一次載入所有使用者到記憶體
    }
}
```

### 7.3 Task.WhenAll 與 Task.WhenAny

#### Task.WhenAll - 等待所有 Task 完成
```csharp
public async Task<(User user, List<Order> orders, Settings settings)> 
    LoadAllDataAsync()
{
    // 同時發起三個請求
    var userTask = _userService.GetUserAsync();
    var ordersTask = _orderService.GetOrdersAsync();
    var settingsTask = _settingsService.GetSettingsAsync();
    
    // 等待所有請求完成
    await Task.WhenAll(userTask, ordersTask, settingsTask);
    
    // 取得結果
    return (await userTask, await ordersTask, await settingsTask);
}
```

#### Task.WhenAny - 等待任一 Task 完成
```csharp
public async Task<string> GetDataWithTimeoutAsync()
{
    var dataTask = GetDataAsync();
    var timeoutTask = Task.Delay(5000);
    
    // 等待任一 Task 完成
    var completedTask = await Task.WhenAny(dataTask, timeoutTask);
    
    if (completedTask == dataTask)
    {
        return await dataTask; // 資料請求完成
    }
    else
    {
        throw new TimeoutException("請求超時");
    }
}
```

#### 實際應用：首個成功回應
```csharp
public async Task<string> GetFromMultipleServersAsync(List<string> serverUrls)
{
    var tasks = serverUrls.Select(url => FetchFromServerAsync(url)).ToList();
    
    while (tasks.Count > 0)
    {
        var completedTask = await Task.WhenAny(tasks);
        tasks.Remove(completedTask);
        
        if (completedTask.IsCompletedSuccessfully)
        {
            return await completedTask; // 返回第一個成功的結果
        }
        
        _logger.LogWarning($"伺服器請求失敗，嘗試下一個");
    }
    
    throw new Exception("所有伺服器都無法回應");
}
```

### 7.4 Parallel.ForEachAsync（.NET 6+）

```csharp
public async Task ProcessItemsInParallelAsync(List<int> items)
{
    var options = new ParallelOptions
    {
        MaxDegreeOfParallelism = 10 // 最多同時執行 10 個
    };
    
    await Parallel.ForEachAsync(items, options, async (item, cancellationToken) =>
    {
        await ProcessItemAsync(item, cancellationToken);
    });
}
```

---

## 8. 最佳實踐與常見陷阱

### 8.1 最佳實踐

#### ✅ 1. 使用 Async 命名後綴
```csharp
// ✅ 好
public async Task<User> GetUserAsync(int id)
{
    return await _database.Users.FindAsync(id);
}

// ❌ 不好
public async Task<User> GetUser(int id)
{
    return await _database.Users.FindAsync(id);
}
```

#### ✅ 2. 避免 async void
```csharp
// ❌ 避免
public async void ProcessDataAsync()
{
    await DoWorkAsync();
}

// ✅ 好
public async Task ProcessDataAsync()
{
    await DoWorkAsync();
}

// ✅ 例外：事件處理器
private async void Button_Click(object sender, EventArgs e)
{
    try
    {
        await ProcessDataAsync();
    }
    catch (Exception ex)
    {
        // 必須處理例外
        ShowError(ex);
    }
}
```

#### ✅ 3. 使用 CancellationToken
```csharp
// ✅ 好：支援取消
public async Task<Data> FetchDataAsync(CancellationToken cancellationToken)
{
    return await _client.GetAsync(cancellationToken);
}

// ❌ 不好：無法取消
public async Task<Data> FetchDataAsync()
{
    return await _client.GetAsync();
}
```

#### ✅ 4. 不要阻塞 async 程式碼
```csharp
// ❌ 錯誤：可能死鎖
public void BadMethod()
{
    var result = GetDataAsync().Result;
    GetDataAsync().Wait();
}

// ✅ 正確：保持非同步
public async Task GoodMethodAsync()
{
    var result = await GetDataAsync();
}
```

#### ✅ 5. 盡可能使用 async 一路到底
```csharp
// ❌ 不好：無意義的 async
public async Task<string> GetDataAsync()
{
    return await _service.GetStringAsync(); // 直接返回即可
}

// ✅ 好：直接返回 Task
public Task<string> GetDataAsync()
{
    return _service.GetStringAsync();
}

// ✅ 有額外邏輯時才使用 async
public async Task<string> GetDataAsync()
{
    _logger.LogInformation("開始取得資料");
    var result = await _service.GetStringAsync();
    _logger.LogInformation("資料取得完成");
    return result;
}
```

### 8.2 常見陷阱

#### ❌ 陷阱 1: 過度並行
```csharp
// ❌ 可能導致資源耗盡
public async Task ProcessAllAsync(List<int> ids)
{
    var tasks = ids.Select(id => ProcessAsync(id));
    await Task.WhenAll(tasks); // 如果有 10000 個 id，會同時發起 10000 個請求
}

// ✅ 使用 SemaphoreSlim 限制並行數
public async Task ProcessAllWithLimitAsync(List<int> ids)
{
    var semaphore = new SemaphoreSlim(10); // 最多同時 10 個
    
    var tasks = ids.Select(async id =>
    {
        await semaphore.WaitAsync();
        try
        {
            await ProcessAsync(id);
        }
        finally
        {
            semaphore.Release();
        }
    });
    
    await Task.WhenAll(tasks);
}
```

#### ❌ 陷阱 2: 在迴圈中 await
```csharp
// ❌ 效能不佳：循序執行
public async Task ProcessItemsAsync(List<int> items)
{
    foreach (var item in items)
    {
        await ProcessItemAsync(item); // 一次處理一個
    }
}

// ✅ 並行處理
public async Task ProcessItemsAsync(List<int> items)
{
    var tasks = items.Select(item => ProcessItemAsync(item));
    await Task.WhenAll(tasks);
}

// ✅ 或使用 Parallel.ForEachAsync（.NET 6+）
public async Task ProcessItemsAsync(List<int> items)
{
    await Parallel.ForEachAsync(items, async (item, ct) =>
    {
        await ProcessItemAsync(item);
    });
}
```

#### ❌ 陷阱 3: 捕捉但不處理 Task 的例外
```csharp
// ❌ 例外被忽略
public async Task BadAsync()
{
    var task = ProcessAsync(); // 沒有 await
    // task 的例外會被忽略
}

// ✅ 正確處理
public async Task GoodAsync()
{
    try
    {
        await ProcessAsync();
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "處理失敗");
    }
}
```

#### ❌ 陷阱 4: 修改共享狀態
```csharp
// ❌ 可能有競爭條件
private int _counter = 0;

public async Task IncrementAsync()
{
    await Task.Delay(100);
    _counter++; // 非執行緒安全
}

// ✅ 使用鎖或 Interlocked
private int _counter = 0;
private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

public async Task IncrementAsync()
{
    await Task.Delay(100);
    
    await _lock.WaitAsync();
    try
    {
        _counter++;
    }
    finally
    {
        _lock.Release();
    }
}

// 或使用 Interlocked
public async Task IncrementAsync()
{
    await Task.Delay(100);
    Interlocked.Increment(ref _counter);
}
```

---

## 9. 實戰範例

### 9.1 Web API 資料載入

```csharp
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IReviewService _reviewService;
    private readonly IInventoryService _inventoryService;

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDetailDto>> GetProductAsync(
        int id, 
        CancellationToken cancellationToken)
    {
        try
        {
            // 並行載入相關資料
            var productTask = _productService.GetProductAsync(id, cancellationToken);
            var reviewsTask = _reviewService.GetReviewsAsync(id, cancellationToken);
            var inventoryTask = _inventoryService.GetInventoryAsync(id, cancellationToken);

            // 等待所有請求完成
            await Task.WhenAll(productTask, reviewsTask, inventoryTask);

            // 組合結果
            return new ProductDetailDto
            {
                Product = await productTask,
                Reviews = await reviewsTask,
                Inventory = await inventoryTask
            };
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (OperationCanceledException)
        {
            return StatusCode(499); // Client Closed Request
        }
    }
}
```

### 9.2 檔案批次處理

```csharp
public class FileProcessor
{
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(5); // 限制同時處理 5 個檔案

    public async Task ProcessFilesAsync(
        List<string> filePaths, 
        CancellationToken cancellationToken)
    {
        var tasks = filePaths.Select(path => 
            ProcessFileWithSemaphoreAsync(path, cancellationToken));

        await Task.WhenAll(tasks);
    }

    private async Task ProcessFileWithSemaphoreAsync(
        string filePath, 
        CancellationToken cancellationToken)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            await ProcessSingleFileAsync(filePath, cancellationToken);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task ProcessSingleFileAsync(
        string filePath, 
        CancellationToken cancellationToken)
    {
        var content = await File.ReadAllTextAsync(filePath, cancellationToken);
        var processed = ProcessContent(content);
        await File.WriteAllTextAsync(
            filePath + ".processed", 
            processed, 
            cancellationToken);
    }

    private string ProcessContent(string content)
    {
        // 資料處理邏輯
        return content.ToUpper();
    }
}
```

### 9.3 資料庫批次查詢與更新

```csharp
public class OrderService
{
    private readonly AppDbContext _context;

    public async Task ProcessPendingOrdersAsync(CancellationToken cancellationToken)
    {
        // 使用 IAsyncEnumerable 避免一次載入所有訂單
        await foreach (var order in GetPendingOrdersAsync(cancellationToken))
        {
            try
            {
                await ProcessOrderAsync(order, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "處理訂單 {OrderId} 失敗", order.Id);
                // 繼續處理下一筆
            }
        }
    }

    private async IAsyncEnumerable<Order> GetPendingOrdersAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        int page = 0;
        const int pageSize = 100;

        while (true)
        {
            var orders = await _context.Orders
                .Where(o => o.Status == OrderStatus.Pending)
                .OrderBy(o => o.CreatedAt)
                .Skip(page * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            if (orders.Count == 0)
                break;

            foreach (var order in orders)
            {
                yield return order;
            }

            page++;
        }
    }

    private async Task ProcessOrderAsync(Order order, CancellationToken cancellationToken)
    {
        // 並行檢查庫存和付款狀態
        var inventoryTask = CheckInventoryAsync(order, cancellationToken);
        var paymentTask = VerifyPaymentAsync(order, cancellationToken);

        await Task.WhenAll(inventoryTask, paymentTask);

        var hasInventory = await inventoryTask;
        var paymentVerified = await paymentTask;

        if (hasInventory && paymentVerified)
        {
            order.Status = OrderStatus.Confirmed;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<bool> CheckInventoryAsync(
        Order order, 
        CancellationToken cancellationToken)
    {
        // 模擬庫存檢查
        await Task.Delay(100, cancellationToken);
        return true;
    }

    private async Task<bool> VerifyPaymentAsync(
        Order order, 
        CancellationToken cancellationToken)
    {
        // 模擬付款驗證
        await Task.Delay(100, cancellationToken);
        return true;
    }
}
```

### 9.4 重試邏輯

```csharp
public class ResilientHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;

    public async Task<string> GetWithRetryAsync(
        string url,
        int maxRetries = 3,
        CancellationToken cancellationToken = default)
    {
        int attempt = 0;
        Exception lastException = null;

        while (attempt < maxRetries)
        {
            try
            {
                attempt++;
                _logger.LogInformation("嘗試 {Attempt}/{MaxRetries}: {Url}", 
                    attempt, maxRetries, url);

                var response = await _httpClient.GetAsync(url, cancellationToken);
                response.EnsureSuccessStatusCode();
                
                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                lastException = ex;
                _logger.LogWarning(ex, "請求失敗，嘗試 {Attempt}/{MaxRetries}", 
                    attempt, maxRetries);

                if (attempt < maxRetries)
                {
                    // 指數退避
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt));
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        throw new Exception($"在 {maxRetries} 次嘗試後仍然失敗", lastException);
    }
}
```

### 9.5 快取模式

```csharp
public class CachedDataService
{
    private readonly IMemoryCache _cache;
    private readonly IDataService _dataService;
    private readonly SemaphoreSlim _cacheLock = new SemaphoreSlim(1, 1);

    public async Task<Data> GetDataAsync(string key, CancellationToken cancellationToken)
    {
        // 先檢查快取
        if (_cache.TryGetValue(key, out Data cachedData))
        {
            return cachedData;
        }

        // 避免多個請求同時載入相同資料（Cache Stampede）
        await _cacheLock.WaitAsync(cancellationToken);
        try
        {
            // 再次檢查快取（double-check）
            if (_cache.TryGetValue(key, out cachedData))
            {
                return cachedData;
            }

            // 從資料源載入
            var data = await _dataService.LoadDataAsync(key, cancellationToken);

            // 存入快取
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };
            _cache.Set(key, data, cacheOptions);

            return data;
        }
        finally
        {
            _cacheLock.Release();
        }
    }
}
```

---

## 10. 練習題

### 練習 1: 基礎非同步操作
**題目：** 建立一個方法，從多個 URL 下載資料並計算總大小。

```csharp
public async Task<long> CalculateTotalSizeAsync(List<string> urls)
{
    // TODO: 實作
    // 提示：使用 Task.WhenAll 並行下載
}
```

<details>
<summary>點擊查看解答</summary>

```csharp
public async Task<long> CalculateTotalSizeAsync(List<string> urls)
{
    using var client = new HttpClient();
    
    var downloadTasks = urls.Select(async url =>
    {
        var response = await client.GetAsync(url);
        var content = await response.Content.ReadAsByteArrayAsync();
        return content.Length;
    });
    
    var sizes = await Task.WhenAll(downloadTasks);
    return sizes.Sum();
}
```
</details>

### 練習 2: 錯誤處理
**題目：** 修改上面的方法，使其能夠處理個別 URL 的失敗，並記錄錯誤。

<details>
<summary>點擊查看解答</summary>

```csharp
public async Task<long> CalculateTotalSizeAsync(
    List<string> urls, 
    ILogger logger)
{
    using var client = new HttpClient();
    long totalSize = 0;
    
    var downloadTasks = urls.Select(async url =>
    {
        try
        {
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsByteArrayAsync();
            return content.Length;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "下載 {Url} 失敗", url);
            return 0;
        }
    });
    
    var sizes = await Task.WhenAll(downloadTasks);
    return sizes.Sum();
}
```
</details>

### 練習 3: 取消支援
**題目：** 為練習 1 的方法添加取消支援，並設定 30 秒超時。

<details>
<summary>點擊查看解答</summary>

```csharp
public async Task<long> CalculateTotalSizeAsync(
    List<string> urls,
    CancellationToken cancellationToken = default)
{
    using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
    using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
        cancellationToken, timeoutCts.Token);
    
    using var client = new HttpClient();
    
    var downloadTasks = urls.Select(async url =>
    {
        var response = await client.GetAsync(url, linkedCts.Token);
        var content = await response.Content.ReadAsByteArrayAsync(linkedCts.Token);
        return content.Length;
    });
    
    var sizes = await Task.WhenAll(downloadTasks);
    return sizes.Sum();
}
```
</details>

### 練習 4: IAsyncEnumerable
**題目：** 建立一個方法，逐行讀取大型檔案並返回每行的長度。

<details>
<summary>點擊查看解答</summary>

```csharp
public async IAsyncEnumerable<int> GetLineLengthsAsync(
    string filePath,
    [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    using var reader = new StreamReader(filePath);
    
    while (!reader.EndOfStream)
    {
        cancellationToken.ThrowIfCancellationRequested();
        
        var line = await reader.ReadLineAsync();
        if (line != null)
        {
            yield return line.Length;
        }
    }
}

// 使用
await foreach (var length in GetLineLengthsAsync("large-file.txt"))
{
    Console.WriteLine($"行長度: {length}");
}
```
</details>

---

## 11. 速查表

### 常用模式

```csharp
// ✅ 定義非同步方法
public async Task<T> MethodAsync()
{
    var result = await SomeAsyncOperation();
    return result;
}

// ✅ 並行執行多個 Task
var task1 = Operation1Async();
var task2 = Operation2Async();
await Task.WhenAll(task1, task2);

// ✅ 等待任一 Task 完成
var completedTask = await Task.WhenAny(task1, task2);

// ✅ 取消支援
public async Task MethodAsync(CancellationToken cancellationToken)
{
    cancellationToken.ThrowIfCancellationRequested();
    await SomeAsyncOperation(cancellationToken);
}

// ✅ 錯誤處理
try
{
    await SomeAsyncOperation();
}
catch (Exception ex)
{
    _logger.LogError(ex, "操作失敗");
    throw;
}

// ✅ ConfigureAwait (類別庫使用)
await SomeAsyncOperation().ConfigureAwait(false);

// ✅ IAsyncEnumerable
await foreach (var item in GetItemsAsync())
{
    Process(item);
}

// ✅ 限制並行數
var semaphore = new SemaphoreSlim(10);
await semaphore.WaitAsync();
try
{
    await ProcessAsync();
}
finally
{
    semaphore.Release();
}
```

### 應避免的模式

```csharp
// ❌ 避免 async void (除了事件處理器)
public async void MethodAsync() { }

// ❌ 避免 .Result 或 .Wait()
var result = SomeAsyncMethod().Result;
SomeAsyncMethod().Wait();

// ❌ 避免在迴圈中逐個 await（除非需要循序執行）
foreach (var item in items)
{
    await ProcessAsync(item); // 考慮並行處理
}

// ❌ 避免忘記 await
SomeAsyncMethod(); // Task 被忽略

// ❌ 避免捕捉但不處理 Task 的例外
var task = SomeAsyncMethod(); // 例外會被忽略
```

### 效能提示

1. **使用 `ValueTask<T>`** 當結果經常同步完成時
2. **使用 `ConfigureAwait(false)`** 在類別庫中提高效能
3. **限制並行數** 使用 `SemaphoreSlim` 避免資源耗盡
4. **使用 `IAsyncEnumerable<T>`** 處理大型集合
5. **避免過度分配** 重用 `HttpClient`、`DbContext` 等物件

### 除錯技巧

1. 使用 **Visual Studio 的 Async 視窗** 查看 Task 狀態
2. 在 **Task 上設定中斷點** 查看執行順序
3. 啟用 **"Just My Code"** 選項以簡化堆疊追蹤
4. 使用 **診斷工具** 分析非同步效能

---

## 📖 延伸學習資源

### 官方文件
- [Asynchronous programming with async and await (Microsoft Docs)](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/)
- [Task-based asynchronous pattern (TAP)](https://docs.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)

### 推薦書籍
- **Concurrency in C# Cookbook** by Stephen Cleary
- **C# in Depth** by Jon Skeet (第 15 章)

### 進階主題
- **異步流** (IAsyncEnumerable)
- **通道** (System.Threading.Channels)
- **資料流** (System.Threading.Tasks.Dataflow)
- **反應式擴展** (Reactive Extensions - Rx.NET)

---

## 🎓 總結

### 關鍵要點
1. ✅ 非同步程式設計提高應用程式回應性和擴展性
2. ✅ `async/await` 是 C# 中處理非同步操作的現代方式
3. ✅ 始終使用 `Task` 或 `Task<T>` 作為返回類型（避免 `async void`）
4. ✅ 使用 `CancellationToken` 支援操作取消
5. ✅ 注意死鎖、過度並行等常見陷阱
6. ✅ 在類別庫中使用 `ConfigureAwait(false)`
7. ✅ 使用適當的錯誤處理和日誌記錄

### 下一步
- 實踐本文中的範例程式碼
- 完成練習題
- 在實際專案中應用非同步程式設計
- 探索進階主題（Channels、Dataflow 等）

---

**祝你學習愉快！** 🚀
