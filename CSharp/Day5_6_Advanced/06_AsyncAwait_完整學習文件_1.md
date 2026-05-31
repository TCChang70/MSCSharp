# C# Async/Await 完整學習文件

## 🎯 學習目標
- 理解非同步程式設計的核心概念與優勢
- 熟悉 `Task` 與 `ValueTask` 的使用情境
- 了解 `async/await` 的語法與執行流程
- 掌握常見的非同步設計模式與錯誤處理技巧
- 能在實務專案中正確運用非同步與同步程式碼

---

## 1️⃣ 為什麼需要非同步？

### 阻塞 vs 非阻塞
- 同步程式碼會在等待 I/O（磁碟、網路、資料庫）時阻塞執行緒
- ASP.NET Core 採用非同步可提升吞吐量，減少 Thread Pool 請求

### 常見應用場景
- API 呼叫（HTTP、gRPC）
- 資料庫存取（EF Core、Dapper）
- 檔案讀寫、訊息佇列
- 延遲運算（計時、排程）

---

## 2️⃣ `Task` 與 `ValueTask`

### Task
```csharp
Task DelayExample() => Task.Delay(1000);
Task<int> GetValueAsync() => Task.FromResult(42);
```
- 表示非同步作業，可能尚未完成
- `Task<T>` 回傳結果，可搭配 `await`

### ValueTask
- 避免建立額外 Task 物件
- 適合回傳結果很可能已知的場景
```csharp
ValueTask<int> TryGetCachedValueAsync()
{
    if (_cache.TryGetValue("key", out var value))
        return new ValueTask<int>(value); // 同步結果

    return new ValueTask<int>(FetchRemoteValueAsync()); // 非同步
}
```
- 注意：避免多次 `await` 同一個 ValueTask；必要時使用 `AsTask()`

---

## 3️⃣ `async` / `await` 語法基礎

### 定義 `async` 方法
```csharp
public async Task<string> DownloadAsync()
{
    using var http = new HttpClient();
    var response = await http.GetStringAsync("https://example.com");
    return response;
}
```
- `async` 關鍵字標記方法可使用 `await`
- `await` 讓出執行緒，待作業完成後回到原來的同步內容（SynchronizationContext or ThreadPool）
- `async void` 只用於事件處理，否則無法捕捉例外

### `await` 的實際流程
1. 呼叫 async 方法 → 立即回傳 Task（尚未完成）
2. 遇到 `await` → 保存方法狀態、讓出執行緒
3. 非同步作業完成 → 回到 `await` 之後繼續執行

---

## 4️⃣ 非同步模式與範例

### 4.1 串聯非同步（Sequential）
```csharp
var user = await userService.GetUserAsync(id);
var orders = await orderService.GetOrdersAsync(user.Id);
```

### 4.2 平行非同步（Parallel）
```csharp
var userTask = userService.GetUserAsync(id);
var ordersTask = orderService.GetOrdersAsync(id);
await Task.WhenAll(userTask, ordersTask);
var user = await userTask;
var orders = await ordersTask;
```

### 4.3 組合非同步
```csharp
public async Task<OrderSummary> GetSummaryAsync(Guid userId)
{
    var orders = await _orderRepo.GetRecentOrdersAsync(userId);
    var total = orders.Sum(o => o.Amount);
    return new OrderSummary { Orders = orders, Total = total };
}
```

### 4.4 背景工作（Fire-and-forget）
```csharp
_ = Task.Run(async () =>
{
    try
    {
        await _emailSender.SendAsync(message);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Email failed");
    }
});
```
- 一定要處理例外，避免應用程式崩潰

---

## 5️⃣ 常見陷阱與最佳實務

### 5.1 避免同步阻塞
```csharp
// ❌ 錯誤：同步等待會造成死鎖或 Thread Pool 枯竭
var result = client.GetStringAsync(url).Result;

// ✅ 正確
var result = await client.GetStringAsync(url);
```

### 5.2 ConfigureAwait
- ASP.NET Core 預設無 SynchronizationContext，可不寫
- 在函式庫中建議使用 `ConfigureAwait(false)`
```csharp
await Task.Delay(100).ConfigureAwait(false);
```

### 5.3 Task.Run 使用時機
- 只用於 CPU 密集工作，以免阻塞請求執行緒
```csharp
var result = await Task.Run(() => HeavyCalculation(data));
```

### 5.4 取消權杖（CancellationToken）
```csharp
public async Task ProcessAsync(CancellationToken token)
{
    while (!token.IsCancellationRequested)
    {
        await DoWorkAsync(token);
    }
}
```
- EF Core、HttpClient 等 API 多數支援 `CancellationToken`

### 5.5 超時控制
```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
await httpClient.GetAsync(url, cts.Token);
```

### 5.6 重試機制
```csharp
public async Task<T> RetryAsync<T>(Func<Task<T>> action, int retries = 3)
{
    for (var attempt = 1; attempt <= retries; attempt++)
    {
        try { return await action(); }
        catch when (attempt < retries) { await Task.Delay(200 * attempt); }
    }
    throw new InvalidOperationException("重試失敗");
}
```
- 可搭配 Polly 套件管理重試策略

---

## 6️⃣ 非同步與 ASP.NET Core

### 控制器範例
```csharp
[HttpGet]
public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
{
    var orders = await _orderService.GetUserOrdersAsync(UserId, cancellationToken);
    return Ok(orders);
}
```

### Middleware 支援
```csharp
public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    public LoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("Handling {Path}", context.Request.Path);
        await _next(context); // 可 await
    }
}
```

### 背景工作（IHostedService）
```csharp
public class ReportWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await GenerateReportAsync();
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
```

---

## 7️⃣ Debug 與分析技巧
- 使用 `ConfigureAwait(false)` 調試跨執行緒問題
- 設定 `Parallel Stacks` 視窗檢視 Task 狀態（Visual Studio）
- `dotnet-trace`、`dotnet-counters` 監控 Thread Pool/async 狀態
- 實作 `Activity`（System.Diagnostics）進行分散式追蹤（OpenTelemetry）

---

## 8️⃣ 練習題

1. **API 非同步化**：將同步 Controller 改寫為 async，並測試在高併發下的效能差異。
2. **檔案上傳處理**：實作非同步檔案儲存，支援取消權杖。
3. **整合外部 API**：同時呼叫兩個第三方 API（Task.WhenAll），整合結果。
4. **背景排程**：使用 `PeriodicTimer` 建立每 10 分鐘執行一次的工作。
5. **單元測試**：使用 `Fact` + `async Task` 撰寫非同步測試案例，測試取消與超時情境。

---

## ✅ 檢核清單
- [ ] 能解釋 `async/await` 的執行流程
- [ ] 使用 `Task` 與 `ValueTask` 於正確情境
- [ ] 可以將同步 API 改寫為非同步版本
- [ ] 知道何時使用 `Task.WhenAll`、`Task.Run`
- [ ] 可處理非同步例外、取消、超時
- [ ] 熟悉 ASP.NET Core 中的非同步實作

---

## 📚 延伸資源
- 官方文件：https://learn.microsoft.com/dotnet/csharp/programming-guide/concepts/async
- Stephen Cleary 部落格：https://blog.stephencleary.com
- Polly（韌性策略）：https://github.com/App-vNext/Polly
- 《Concurrency in C# Cookbook》

---

若需要此文件的 PDF/投影片版或搭配示範專案，請告訴我，我可以協助生成。💡
