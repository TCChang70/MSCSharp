# C# Async/Await 語法 - 完整學習文件

## 📚 學習目標
- 理解非同步程式設計的概念與重要性
- 掌握 async/await 語法的使用方法
- 熟悉 Task 與 Task<T> 的應用
- 學會處理非同步操作的錯誤
- 能夠在實際專案中應用非同步程式設計

---

## 🌟 為什麼需要非同步程式設計？

### 同步程式設計的問題
```csharp
// 同步方式：會阻塞當前執行緒
public void DownloadFile(string url)
{
    using var client = new HttpClient();
    var content = client.GetStringAsync(url).Result; // 阻塞等待
    Console.WriteLine(content);
}
```

**問題：**
- ❌ 阻塞執行緒，無法處理其他工作
- ❌ UI 應用程式會凍結
- ❌ 資源利用率低

### 非同步程式設計的優勢
```csharp
// 非同步方式：不阻塞執行緒
public async Task DownloadFileAsync(string url)
{
    using var client = new HttpClient();
    var content = await client.GetStringAsync(url); // 不阻塞
    Console.WriteLine(content);
}
```

**優勢：**
- ✅ 釋放執行緒處理其他工作
- ✅ UI 應用程式保持回應
- ✅ 更好的資源利用率
- ✅ 支援高並發

---

## 🔧 Task 與 Task<T> 基礎

### Task 類別
```csharp
// Task 代表一個非同步操作（無返回值）
Task task = DoSomethingAsync();

// Task<T> 代表一個非同步操作（有返回值）
Task<string> taskWithResult = GetStringAsync();
```

### Task 的狀態
```csharp
Task task = SomeAsyncOperation();

Console.WriteLine($"狀態: {task.Status}");
// 可能狀態：
// - WaitingForActivation: 等待開始
// - Running: 執行中
// - RanToCompletion: 成功完成
// - Faulted: 發生例外
// - Canceled: 被取消
```

---

## 📝 Async/Await 語法詳解

### 基本語法
```csharp
// async 方法宣告
public async Task<string> GetDataAsync()
{
    // await 運算子
    string result = await SomeAsyncOperation();
    return result;
}

// 呼叫 async 方法
public async Task ProcessDataAsync()
{
    string data = await GetDataAsync();
    Console.WriteLine(data);
}
```

### 關鍵規則
1. **async 關鍵字**：標記方法為非同步方法
2. **await 關鍵字**：等待非同步操作完成
3. **Task 返回類型**：async 方法必須返回 Task 或 Task<T>
4. **Main 方法例外**：C# 7.1+ 的 Main 可以是 async Task

---

## 🎯 常見使用模式

### 1. 連續 await
```csharp
public async Task ProcessMultipleStepsAsync()
{
    Console.WriteLine("步驟 1 開始");
    await Step1Async();
    
    Console.WriteLine("步驟 2 開始");
    await Step2Async();
    
    Console.WriteLine("步驟 3 開始");
    await Step3Async();
}
```

### 2. 並行執行（Parallel Execution）
```csharp
public async Task ProcessInParallelAsync()
{
    // 同時開始兩個任務
    Task task1 = Step1Async();
    Task task2 = Step2Async();
    
    // 等待兩個任務都完成
    await Task.WhenAll(task1, task2);
    
    Console.WriteLine("兩個步驟都完成了");
}
```

### 3. 任一完成（Any Complete）
```csharp
public async Task ProcessFirstCompletedAsync()
{
    Task<string> task1 = SlowOperation1Async();
    Task<string> task2 = FastOperation2Async();
    
    // 等待任一任務完成
    Task<string> completedTask = await Task.WhenAny(task1, task2);
    string result = await completedTask;
    
    Console.WriteLine($"第一個完成的結果: {result}");
}
```

### 4. 取消操作（Cancellation）
```csharp
public async Task ProcessWithCancellationAsync(CancellationToken token)
{
    try
    {
        await LongRunningOperationAsync(token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("操作被取消");
    }
}

public async Task LongRunningOperationAsync(CancellationToken token)
{
    for (int i = 0; i < 100; i++)
    {
        token.ThrowIfCancellationRequested();
        await Task.Delay(100); // 模擬工作
    }
}
```

---

## ⚠️ 錯誤處理

### try-catch 在 async 方法中
```csharp
public async Task ProcessWithErrorHandlingAsync()
{
    try
    {
        string result = await RiskyOperationAsync();
        Console.WriteLine($"成功: {result}");
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"網路錯誤: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"其他錯誤: {ex.Message}");
    }
}
```

### AggregateException 處理
```csharp
public async Task HandleMultipleExceptionsAsync()
{
    Task task1 = Task1Async();
    Task task2 = Task2Async();
    
    try
    {
        await Task.WhenAll(task1, task2);
    }
    catch (AggregateException ex)
    {
        foreach (var innerEx in ex.InnerExceptions)
        {
            Console.WriteLine($"錯誤: {innerEx.Message}");
        }
    }
}
```

---

## 🔄 Async Void vs Async Task

### Async Void（避免使用）
```csharp
// ❌ 不建議：無法追蹤完成或錯誤
public async void FireAndForgetAsync()
{
    await Task.Delay(1000);
    Console.WriteLine("完成");
}
```

### Async Task（推薦）
```csharp
// ✅ 正確：可以追蹤狀態
public async Task FireAndForgetAsync()
{
    await Task.Delay(1000);
    Console.WriteLine("完成");
}
```

**Async Void 唯一合理使用場景：**
- 事件處理器（Event Handlers）
```csharp
private async void Button_Click(object sender, EventArgs e)
{
    await ProcessClickAsync();
}
```

---

## 📊 效能考量

### ConfigureAwait(false)
```csharp
public async Task<string> GetDataAsync()
{
    // 在程式庫程式碼中使用 ConfigureAwait(false)
    var data = await GetDataFromNetworkAsync().ConfigureAwait(false);
    return ProcessData(data);
}
```

**何時使用 ConfigureAwait(false)：**
- 在程式庫程式碼中
- 不在乎恢復到原始同步上下文時

### Task.Run 與執行緒池
```csharp
public async Task<int> ComputeAsync(int input)
{
    // 將 CPU 密集工作移到執行緒池
    return await Task.Run(() => HeavyComputation(input));
}
```

---

## 🛠️ 實作練習

### 練習 1：基本 Async/Await
```csharp
// 建立一個非同步方法，模擬下載資料
public async Task<string> DownloadDataAsync(string url)
{
    using var client = new HttpClient();
    return await client.GetStringAsync(url);
}

// 使用這個方法
public async Task ProcessDownloadAsync()
{
    string data = await DownloadDataAsync("https://api.example.com/data");
    Console.WriteLine(data);
}
```

### 練習 2：並行處理
```csharp
// 下載多個檔案並行處理
public async Task DownloadMultipleFilesAsync(List<string> urls)
{
    var tasks = urls.Select(url => DownloadDataAsync(url)).ToList();
    var results = await Task.WhenAll(tasks);
    
    for (int i = 0; i < results.Length; i++)
    {
        Console.WriteLine($"檔案 {i + 1}: {results[i].Substring(0, 50)}...");
    }
}
```

### 練習 3：取消與逾時
```csharp
public async Task<string> DownloadWithTimeoutAsync(string url, int timeoutMs)
{
    using var cts = new CancellationTokenSource(timeoutMs);
    using var client = new HttpClient();
    
    try
    {
        return await client.GetStringAsync(url, cts.Token);
    }
    catch (OperationCanceledException)
    {
        return "下載逾時";
    }
}
```

### 練習 4：重試邏輯
```csharp
public async Task<string> DownloadWithRetryAsync(string url, int maxRetries)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            return await DownloadDataAsync(url);
        }
        catch (Exception ex)
        {
            if (i == maxRetries - 1) throw;
            Console.WriteLine($"嘗試 {i + 1} 失敗: {ex.Message}");
            await Task.Delay(1000 * (i + 1)); // 指數退避
        }
    }
    return null;
}
```

---

## 🔍 常見問題與陷阱

### Q1: Async 方法一定要用 await 呼叫嗎？
```csharp
// 可以，但會失去非同步優勢
Task task = SomeAsyncMethod(); // 編譯警告
task.Wait(); // 阻塞當前執行緒

// 正確方式
await SomeAsyncMethod(); // 或
_ = SomeAsyncMethod(); // 明確忽略結果
```

### Q2: Async 方法中可以混用同步程式碼嗎？
```csharp
public async Task MixSyncAsyncAsync()
{
    // 同步程式碼
    int result = SynchronousMethod();
    
    // 非同步程式碼
    string data = await AsyncMethod();
    
    // 繼續同步程式碼
    ProcessResult(result, data);
}
```

### Q3: 如何避免 async/await 的效能陷阱？
- 避免在迴圈中多次 await
- 使用 Task.WhenAll 進行並行處理
- 考慮使用 ValueTask<T> 進行快取
- 在程式庫中使用 ConfigureAwait(false)

---

## 📈 進階主題

### ValueTask<T>
```csharp
public async ValueTask<string> GetCachedDataAsync(string key)
{
    if (_cache.TryGetValue(key, out string data))
    {
        return data; // 同步返回
    }
    
    data = await FetchFromDatabaseAsync(key);
    _cache[key] = data;
    return data;
}
```

### IAsyncEnumerable（C# 8.0+）
```csharp
public async IAsyncEnumerable<int> GenerateNumbersAsync(int count)
{
    for (int i = 0; i < count; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}

// 使用
await foreach (var number in GenerateNumbersAsync(10))
{
    Console.WriteLine(number);
}
```

### 自訂 Awaitable 類型
```csharp
public class CustomAwaitable
{
    public CustomAwaiter GetAwaiter() => new CustomAwaiter();
}

public class CustomAwaiter : INotifyCompletion
{
    public bool IsCompleted => false;
    public void OnCompleted(Action continuation) => continuation();
    public string GetResult() => "自訂結果";
}
```

---

## ✅ 學習檢核清單

完成以下項目，確保掌握 async/await：

- [ ] 理解同步 vs 非同步程式設計的差異
- [ ] 能夠宣告和呼叫 async 方法
- [ ] 熟悉 Task 和 Task<T> 的使用
- [ ] 掌握 await 運算子的使用時機
- [ ] 能夠使用 Task.WhenAll 和 Task.WhenAny
- [ ] 實作取消操作（CancellationToken）
- [ ] 在 async 方法中正確處理例外
- [ ] 了解 ConfigureAwait 的用途
- [ ] 避免常見的 async/await 陷阱
- [ ] 能夠在實際專案中應用非同步程式設計

**完成度：___ / 10**

---

## 📚 延伸學習資源

### 官方文件
- [非同步程式設計文件](https://docs.microsoft.com/dotnet/csharp/async)
- [Task 類別參考](https://docs.microsoft.com/dotnet/api/system.threading.tasks.task)
- [最佳實踐指南](https://docs.microsoft.com/dotnet/csharp/async-best-practices)

### 推薦書籍
- 《Concurrency in C# Cookbook》
- 《C# in a Nutshell》- 非同步章節

### 實用工具
- Visual Studio 的 Concurrency Visualizer
- .NET Performance Counters

### 線上資源
- Stephen Cleary 的部落格
- Stack Overflow 非同步標籤

---

## 🎯 實戰應用場景

### Web API 開發
```csharp
[HttpGet("data")]
public async Task<IActionResult> GetData()
{
    var data = await _service.GetDataAsync();
    return Ok(data);
}
```

### 檔案 I/O 操作
```csharp
public async Task SaveFileAsync(string path, string content)
{
    await File.WriteAllTextAsync(path, content);
}
```

### 資料庫操作
```csharp
public async Task<List<User>> GetUsersAsync()
{
    return await _context.Users.ToListAsync();
}
```

### 網路請求
```csharp
public async Task<string> GetWebContentAsync(string url)
{
    using var client = new HttpClient();
    return await client.GetStringAsync(url);
}
```

---

**恭喜完成 C# Async/Await 語法的學習！非同步程式設計是現代 C# 開發的核心技能，熟練掌握它將讓你的程式更加高效和響應迅速。** 🚀💪