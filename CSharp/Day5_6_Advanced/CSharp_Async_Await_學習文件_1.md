# C# Async / await 學習文件

## 目標
- 理解 C# `async` / `await` 基本概念與用法
- 能夠撰寫非同步方法並處理例外與取消
- 了解進階主題：`ConfigureAwait`、`SynchronizationContext`、`ValueTask`、`IAsyncEnumerable`、效能考量
- 提供實作範例、練習題與速查表

---

## 目錄
1. 概念速覽
2. 基本語法與範例
3. 例外處理與堆疊追蹤
4. Cancellation（取消）
5. ConfigureAwait 與 SynchronizationContext
6. Task vs ValueTask
7. IAsyncEnumerable 與非同步列舉
8. 常見陷阱與最佳實務
9. 練習題與解答提示
10. 速查表

---

## 1. 概念速覽
- 非同步程式設計不是多執行緒，但常與多執行緒互動。
- `async` 關鍵字標記方法為非同步，`await` 等待 `Task` 或 `Task<T>` 完成而不阻塞執行緒。
- `await` 會把控制權交回呼叫端，並在被等待的工作完成後恢復方法的後續執行。
- 非同步方法的簽章通常回傳 `Task`、`Task<T>`，同步返回值的話可回傳 `ValueTask<T>`（進階）或 `void`（僅事件處理器）。

---

## 2. 基本語法與範例
### 2.1 最簡單範例
```csharp
public async Task<int> GetNumberAsync()
{
    await Task.Delay(1000); // 模擬非同步等待
    return 42;
}

public async Task UseAsync()
{
    int result = await GetNumberAsync();
    Console.WriteLine(result);
}
```

### 2.2 非同步 IO 範例（HttpClient）
```csharp
private static readonly HttpClient _http = new HttpClient();

public async Task<string> FetchAsync(string url)
{
    var response = await _http.GetAsync(url);
    response.EnsureSuccessStatusCode();
    var content = await response.Content.ReadAsStringAsync();
    return content;
}
```

### 2.3 `async void` 與 `async Task` 的差異
- `async Task`：可 `await`，能向上傳遞例外。
- `async void`：不能 `await`，例外會直接拋到同步上下文（通常導致未捕捉例外）。僅限事件處理器使用。

### 2.4 非同步 Main（C# 7.1+）
```csharp
public static async Task Main(string[] args)
{
    await UseAsync();
}
```

---

## 3. 例外處理與堆疊追蹤
### 3.1 在 async 方法中處理例外
```csharp
public async Task DoWorkAsync()
{
    try
    {
        await SomeOperationAsync();
    }
    catch (Exception ex)
    {
        // 處理或記錄例外
        Console.WriteLine(ex.Message);
        throw; // 若需要向上層傳遞
    }
}
```

- 未處理的例外會包裝在回傳的 `Task` 中，呼叫端 `await` 時會重新拋出原始例外（保留堆疊追蹤中 async 部分）。

### 3.2 常見誤解：例外丟失
- 如果呼叫者沒有 `await` 或檢查 `Task.Exception`，例外可能不會被觀察到。
- 使用 `async void` 導致例外直接拋出到同步上下文，應避免除非是事件。

---

## 4. Cancellation（取消）
### 4.1 使用 `CancellationToken`
```csharp
public async Task DoCancellableWorkAsync(CancellationToken ct)
{
    for (int i = 0; i < 10; i++)
    {
        ct.ThrowIfCancellationRequested();
        await Task.Delay(1000, ct);
    }
}

// 呼叫方式
var cts = new CancellationTokenSource();
var task = DoCancellableWorkAsync(cts.Token);
// 取消
cts.Cancel();
try
{
    await task;
}
catch (OperationCanceledException)
{
}
```

### 4.2 設計建議
- 讓可取消性向上傳遞（API 接受 `CancellationToken`）。
- 對耗時方法傳遞 `CancellationToken`（例如：`HttpClient`、`Task.Delay`、資料庫驅動）。

---

## 5. ConfigureAwait 與 SynchronizationContext
### 5.1 預設行為
- 在有 `SynchronizationContext`（如 WinForms、WPF 或 ASP.NET（舊版））的環境中，`await` 後會回到該上下文。
- 在 ASP.NET Core 中沒有 `SynchronizationContext`，因此 `await` 後通常在任意執行緒繼續。

### 5.2 `ConfigureAwait(false)`
```csharp
await SomeIoBoundOperationAsync().ConfigureAwait(false);
```
- 指示在恢復執行時不需要回到原先的上下文。
- 在類庫或背景工作中使用能避免不必要的上下文切換，提升效能。
- 在 GUI 或需要回到原本上下文的地方不要使用 `ConfigureAwait(false)`。

### 5.3 實務建議
- 在可重複使用的類庫中，對所有 `await` 使用 `ConfigureAwait(false)`（除非需要上下文）。
- 在應用層（UI、Controller）中通常不使用 `ConfigureAwait(false)`，以保證在同一同步上下文繼續執行 UI 更新等。

---

## 6. Task vs ValueTask
### 6.1 `Task`
- 一般非同步方法回傳 `Task` 或 `Task<T>`。

### 6.2 `ValueTask<T>`
- 避免在熱路徑中持續分配 `Task` 的情況，提高效能。
- 使用情境：當方法常常同步完成（例如快取命中），可考慮 `ValueTask<T>`。
- 複雜度：不應廣泛替代 `Task`，使用不當可能導致錯誤（例如多次等待同一 `ValueTask`）。

### 6.3 實務建議
- 預設使用 `Task`，只有在證實存在分配熱點且測試顯示效能瓶頸時才用 `ValueTask`。

---

## 7. IAsyncEnumerable 與非同步列舉（C# 8+）
### 7.1 使用範例
```csharp
public async IAsyncEnumerable<int> ProduceAsync()
{
    for (int i = 0; i < 10; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}

public async Task ConsumeAsync()
{
    await foreach (var item in ProduceAsync())
    {
        Console.WriteLine(item);
    }
}
```
- 適用於逐筆處理大量或延遲產生的資料（例如：從資料庫或網路串流逐筆讀取）。

---

## 8. 常見陷阱與最佳實務
- 避免在 Task.Run 中包裝 IO-bound 操作（會造成不必要的執行緒切換）。
- 對耗時 CPU-bound 工作使用 `Task.Run` 才合適。
- 小心 `async void`：除了事件處理器，勿使用。
- 在類庫中使用 `ConfigureAwait(false)`；在應用層處理 UI 或 HttpContext 的地方不要。
- 永遠讓取消能夠被傳遞（接受 `CancellationToken`）。
- 測試非同步程式時使用 `async` 測試方法與相容測試框架（xUnit 支援 `async Task` 測試）。
- 當在 constructor 需要初始化非同步資源，避免直接在 constructor 使用 `async void`；改用工廠方法或 `InitializeAsync`。

---

## 9. 練習題與解答提示
### 練習 1：建立非同步檔案讀取方法
- 實作 `public async Task<string> ReadFileAsync(string path, CancellationToken ct)`，使用 `FileStream` 與 `StreamReader` 的非同步 API；支援取消。

提示：使用 `using var fs = new FileStream(..., useAsync: true)`，並傳入 `ct` 到 `ReadAsync`。

### 練習 2：設計一個可以被取消的背景處理
- 撰寫一個背景服務（`BackgroundService`）每秒處理批次工作，接收 `CancellationToken` 停止服務。

### 練習 3：IAsyncEnumerable 應用
- 從遠端 API 分頁取得資料，實作 `IAsyncEnumerable<T>` 逐頁回傳並在消費端 `await foreach` 處理。

---

## 10. 速查表（Cheat Sheet）
- 宣告非同步方法：`async Task FooAsync()` / `async Task<T> FooAsync()`
- 等待：`await someTask;` / `var r = await someTask;`
- 避免上下文：`await someTask.ConfigureAwait(false);`
- 取消：接受 `CancellationToken`，使用 `ct.ThrowIfCancellationRequested();`
- 事件：`async void EventHandler(object s, EventArgs e)`（僅事件）
- 非同步列舉：`async IAsyncEnumerable<T>` 與 `await foreach`

---

## 參考與延伸閱讀
- Microsoft docs: Asynchronous programming with async and await (C#)
- Stephen Cleary: "Concurrency in C# Cookbook"
- Eric Lippert / Stephen Toub 的相關文章

---

## 檔案位置
檔案已儲存在：Day5_6_Advanced/CSharp_Async_Await_學習文件.md

---

如需我把此文件轉為 PDF、加入範例專案或產生教案 PPT，我可以接著完成。