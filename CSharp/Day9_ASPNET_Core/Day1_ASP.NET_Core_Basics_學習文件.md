# Day 1：ASP.NET Core 基礎

## 📚 課程概述
本課程將帶領你從零開始學習 ASP.NET Core，建立第一個 Web API 專案，理解 Middleware 概念，掌握配置管理、錯誤處理與基礎安全性設定。

### 🎯 學習目標
- 理解 ASP.NET Core 的核心架構
- 學會建立和配置 RESTful API
- 掌握 Middleware 的使用與自訂
- 學習配置管理與日誌記錄
- 實作錯誤處理與基礎安全性

---

## 🌅 上午課程

## 1️⃣ ASP.NET Core 簡介（60分鐘）

### 1.1 ASP.NET Core 架構

#### 什麼是 ASP.NET Core？

ASP.NET Core 是一個跨平台、高效能的開源框架，用於建立現代化、雲端優化的網際網路連線應用程式。

**主要特點：**
- 🌐 **跨平台**：可在 Windows、macOS 和 Linux 上運行
- ⚡ **高效能**：比傳統 ASP.NET Framework 更快
- 🔧 **模組化**：透過 NuGet 套件按需引入功能
- ☁️ **雲端就緒**：適合部署到 Azure、AWS 等雲端平台
- 🔄 **開源**：完全開源，社群活躍

#### ASP.NET Core 與 .NET Framework 的差異

| 特性 | ASP.NET Core | ASP.NET Framework |
|------|--------------|-------------------|
| 跨平台 | ✅ 支援 | ❌ 僅 Windows |
| 效能 | 高效能 | 較低 |
| 部署 | 自包含或依賴框架 | 需要安裝 .NET Framework |
| 開源 | 完全開源 | 部分開源 |
| 架構 | 模組化、輕量 | 較重量級 |
| 依賴注入 | 內建支援 | 需第三方套件 |

#### Middleware 與請求處理管線

ASP.NET Core 使用 **Middleware** 來處理 HTTP 請求和回應。每個 Middleware 組件：
- 選擇是否將請求傳遞給管線中的下一個組件
- 可以在下一個組件之前和之後執行工作

```
Request → Middleware 1 → Middleware 2 → Middleware 3 → Response
             ↓              ↓              ↓
          處理邏輯       處理邏輯       處理邏輯
```

### 1.2 建立第一個 ASP.NET Core 專案

#### 使用 .NET CLI 建立專案

```bash
# 建立 Web API 專案
dotnet new webapi -n MyFirstApi

# 進入專案目錄
cd MyFirstApi

# 執行專案
dotnet run
```

#### 專案結構介紹

```
MyFirstApi/
├── Controllers/              # 控制器目錄
│   └── WeatherForecastController.cs
├── Properties/
│   └── launchSettings.json  # 啟動設定
├── appsettings.json         # 應用程式設定
├── appsettings.Development.json
├── Program.cs               # 程式進入點
├── WeatherForecast.cs       # 模型類別
└── MyFirstApi.csproj        # 專案檔
```

#### 啟動應用程式並測試

```bash
# 啟動應用程式
dotnet run

# 應該會看到類似以下輸出：
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:5001
#       Now listening on: http://localhost:5000
```

在瀏覽器中開啟：
- `https://localhost:5001/swagger` - Swagger UI
- `https://localhost:5001/weatherforecast` - API 端點

### 1.3 Program.cs 解析

```csharp
// Program.cs (.NET 6+ 使用最小 API 方式)
var builder = WebApplication.CreateBuilder(args);

// ========== 配置服務（Dependency Injection） ==========
// 加入控制器支援
builder.Services.AddControllers();

// 加入 API 探索功能（供 Swagger 使用）
builder.Services.AddEndpointsApiExplorer();

// 加入 Swagger 產生器
builder.Services.AddSwaggerGen();

// 註冊自訂服務
// builder.Services.AddScoped<IMyService, MyService>();

// ========== 建立應用程式 ==========
var app = builder.Build();

// ========== 配置 HTTP 請求管線（Middleware） ==========
// 開發環境才啟用 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS 重新導向
app.UseHttpsRedirection();

// 授權 Middleware
app.UseAuthorization();

// 將控制器映射到路由
app.MapControllers();

// 啟動應用程式
app.Run();
```

#### 依賴注入（Dependency Injection）

ASP.NET Core 內建 DI 容器，支援三種生命週期：

```csharp
// Transient - 每次請求都建立新實例
builder.Services.AddTransient<IMyService, MyService>();

// Scoped - 每個 HTTP 請求建立一個實例
builder.Services.AddScoped<IMyService, MyService>();

// Singleton - 整個應用程式生命週期只有一個實例
builder.Services.AddSingleton<IMyService, MyService>();
```

**使用範例：**

```csharp
// Services/IStudentService.cs
public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
}

// Services/StudentService.cs
public class StudentService : IStudentService
{
    public async Task<List<Student>> GetAllAsync()
    {
        // 實作邏輯
        return new List<Student>();
    }
}

// Program.cs - 註冊服務
builder.Services.AddScoped<IStudentService, StudentService>();

// Controllers/StudentsController.cs - 注入服務
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    // 透過建構函式注入
    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _studentService.GetAllAsync();
        return Ok(students);
    }
}
```

---

## 2️⃣ 建立 RESTful API（90分鐘）

### 2.1 Controller 與路由

#### 建立 Controller

```csharp
// Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;

[ApiController]  // 標記為 API 控制器
[Route("api/[controller]")]  // 路由模板
public class ProductsController : ControllerBase
{
    // GET: api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        var products = new[]
        {
            new { Id = 1, Name = "產品 A", Price = 100 },
            new { Id = 2, Name = "產品 B", Price = 200 }
        };
        return Ok(products);
    }

    // GET: api/products/1
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = new { Id = id, Name = "產品 A", Price = 100 };
        return Ok(product);
    }
}
```

#### 屬性路由（Attribute Routing）

```csharp
[ApiController]
public class ProductsController : ControllerBase
{
    // 明確指定完整路由
    [HttpGet("api/products")]
    public IActionResult GetAll() { }

    // 使用路由參數
    [HttpGet("api/products/{id}")]
    public IActionResult GetById(int id) { }

    // 使用多個參數
    [HttpGet("api/products/{id}/reviews/{reviewId}")]
    public IActionResult GetReview(int id, int reviewId) { }

    // 路由約束
    [HttpGet("api/products/{id:int}")]  // id 必須是整數
    public IActionResult GetByIntId(int id) { }

    [HttpGet("api/products/{code:alpha}")]  // code 必須是字母
    public IActionResult GetByCode(string code) { }

    // 可選參數
    [HttpGet("api/products/{id}/details/{detailId?}")]
    public IActionResult GetDetails(int id, int? detailId = null) { }
}
```

#### 約定路由（Convention Routing）

```csharp
// Program.cs
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### 2.2 HTTP 動詞與操作

完整的 CRUD API 範例：

```csharp
// Models/Product.cs
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public int Stock { get; set; }
}

// DTOs/CreateProductDto.cs
public class CreateProductDto
{
    [Required(ErrorMessage = "產品名稱為必填")]
    [MaxLength(100)]
    public string Name { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "價格必須大於 0")]
    public decimal Price { get; set; }

    public string Description { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

// DTOs/UpdateProductDto.cs
public class UpdateProductDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public string Description { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}

// Controllers/ProductsController.cs
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "筆記型電腦", Price = 30000, Stock = 10 },
        new Product { Id = 2, Name = "滑鼠", Price = 500, Stock = 50 }
    };

    // GET: api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_products);
    }

    // GET: api/products/1
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound(new { message = "找不到該產品" });
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public IActionResult Create([FromBody] CreateProductDto dto)
    {
        var product = new Product
        {
            Id = _products.Max(p => p.Id) + 1,
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            Stock = dto.Stock
        };

        _products.Add(product);

        // 返回 201 Created，並提供新資源的 URI
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT: api/products/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] UpdateProductDto dto)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound();
        }

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Description = dto.Description;
        product.Stock = dto.Stock;

        return NoContent(); // 204 No Content
    }

    // PATCH: api/products/1/stock
    [HttpPatch("{id}/stock")]
    public IActionResult UpdateStock(int id, [FromBody] int stock)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound();
        }

        product.Stock = stock;
        return NoContent();
    }

    // DELETE: api/products/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            return NotFound();
        }

        _products.Remove(product);
        return NoContent();
    }

    // GET: api/products/search?keyword=筆記
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string keyword)
    {
        var results = _products
            .Where(p => p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(results);
    }
}
```

#### 模型繫結來源

```csharp
[HttpPost]
public IActionResult Create(
    [FromBody] CreateProductDto dto,      // 從請求本文
    [FromQuery] string category,          // 從查詢字串
    [FromRoute] int id,                   // 從路由
    [FromHeader] string userAgent,        // 從標頭
    [FromForm] IFormFile file)            // 從表單
{
    // ...
}
```

### 2.3 模型驗證

#### Data Annotations

```csharp
public class RegisterDto
{
    [Required(ErrorMessage = "使用者名稱為必填")]
    [MinLength(3, ErrorMessage = "使用者名稱至少 3 個字元")]
    [MaxLength(50, ErrorMessage = "使用者名稱最多 50 個字元")]
    public string Username { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "請輸入有效的電子郵件")]
    public string Email { get; set; }

    [Required]
    [MinLength(6, ErrorMessage = "密碼至少 6 個字元")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", 
        ErrorMessage = "密碼必須包含大小寫字母和數字")]
    public string Password { get; set; }

    [Compare("Password", ErrorMessage = "密碼確認不符")]
    public string ConfirmPassword { get; set; }

    [Range(18, 100, ErrorMessage = "年齡必須在 18-100 之間")]
    public int Age { get; set; }

    [Phone(ErrorMessage = "請輸入有效的電話號碼")]
    public string PhoneNumber { get; set; }

    [Url(ErrorMessage = "請輸入有效的 URL")]
    public string Website { get; set; }

    [CreditCard]
    public string CreditCardNumber { get; set; }
}
```

#### 自訂驗證屬性

```csharp
// Validation/FutureDateAttribute.cs
public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime date)
        {
            if (date <= DateTime.Now)
            {
                return new ValidationResult("日期必須是未來日期");
            }
        }

        return ValidationResult.Success;
    }
}

// 使用自訂驗證
public class EventDto
{
    [Required]
    public string Name { get; set; }

    [FutureDate]
    public DateTime EventDate { get; set; }
}
```

#### 類別層級驗證

```csharp
public class ComparePasswordsAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var model = (RegisterDto)validationContext.ObjectInstance;

        if (model.Password != model.ConfirmPassword)
        {
            return new ValidationResult("密碼確認不符");
        }

        return ValidationResult.Success;
    }
}

[ComparePasswords]
public class RegisterDto
{
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}
```

#### 手動驗證

```csharp
[HttpPost]
public IActionResult Create([FromBody] ProductDto dto)
{
    // 檢查模型狀態
    if (!ModelState.IsValid)
    {
        // 返回驗證錯誤
        return BadRequest(ModelState);
    }

    // 額外的業務邏輯驗證
    if (dto.Price < 0)
    {
        ModelState.AddModelError("Price", "價格不能為負數");
        return BadRequest(ModelState);
    }

    // 處理邏輯...
    return Ok();
}
```

#### 自訂錯誤回應格式

```csharp
// Program.cs
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .Select(e => new
                {
                    Field = e.Key,
                    Errors = e.Value.Errors.Select(x => x.ErrorMessage).ToArray()
                })
                .ToArray();

            return new BadRequestObjectResult(new
            {
                Message = "驗證失敗",
                Errors = errors
            });
        };
    });
```

---

## 3️⃣ 中介軟體（Middleware）（90分鐘）

### 3.1 Middleware 概念

#### Middleware 的執行順序

```csharp
// Program.cs
var app = builder.Build();

// Middleware 執行順序很重要！
app.UseHttpsRedirection();    // 1. HTTPS 重新導向
app.UseStaticFiles();         // 2. 靜態檔案
app.UseRouting();             // 3. 路由
app.UseAuthentication();      // 4. 身分驗證（必須在授權之前）
app.UseAuthorization();       // 5. 授權
app.UseEndpoints(endpoints => // 6. 端點
{
    endpoints.MapControllers();
});

app.Run();
```

**常見 Middleware：**

```csharp
// 開發者例外頁面
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// 例外處理
app.UseExceptionHandler("/error");

// HSTS（HTTP Strict Transport Security）
app.UseHsts();

// HTTPS 重新導向
app.UseHttpsRedirection();

// 靜態檔案
app.UseStaticFiles();

// Cookie 政策
app.UseCookiePolicy();

// 路由
app.UseRouting();

// CORS
app.UseCors("MyPolicy");

// 身分驗證
app.UseAuthentication();

// 授權
app.UseAuthorization();

// 回應快取
app.UseResponseCaching();

// 回應壓縮
app.UseResponseCompression();
```

### 3.2 自訂 Middleware

#### 方法 1：使用委派（簡單場景）

```csharp
// Program.cs
app.Use(async (context, next) =>
{
    // 在下一個 Middleware 之前執行
    Console.WriteLine($"Request: {context.Request.Path}");
    
    // 呼叫下一個 Middleware
    await next.Invoke();
    
    // 在下一個 Middleware 之後執行
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});
```

#### 方法 2：建立 Middleware 類別（推薦）

```csharp
// Middleware/RequestLoggingMiddleware.cs
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 記錄請求資訊
        _logger.LogInformation($"處理請求: {context.Request.Method} {context.Request.Path}");

        // 記錄開始時間
        var startTime = DateTime.UtcNow;

        // 呼叫下一個 Middleware
        await _next(context);

        // 計算處理時間
        var duration = DateTime.UtcNow - startTime;
        _logger.LogInformation($"請求完成: {context.Response.StatusCode} ({duration.TotalMilliseconds}ms)");
    }
}

// 擴充方法
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}

// Program.cs - 使用 Middleware
app.UseRequestLogging();
```

#### 實用的自訂 Middleware 範例

**1. API 金鑰驗證 Middleware**

```csharp
// Middleware/ApiKeyMiddleware.cs
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string API_KEY_HEADER = "X-API-Key";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        // 允許某些路徑跳過驗證
        if (context.Request.Path.StartsWithSegments("/api/public"))
        {
            await _next(context);
            return;
        }

        // 檢查 API Key
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key 缺失");
            return;
        }

        var apiKey = configuration.GetValue<string>("ApiKey");
        if (!apiKey.Equals(extractedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("無效的 API Key");
            return;
        }

        await _next(context);
    }
}
```

**2. 請求限流 Middleware**

```csharp
// Middleware/RateLimitingMiddleware.cs
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly Dictionary<string, Queue<DateTime>> _requests = new();
    private static readonly object _lock = new object();
    private const int MAX_REQUESTS = 10;
    private static readonly TimeSpan TIME_WINDOW = TimeSpan.FromMinutes(1);

    public RateLimitingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        lock (_lock)
        {
            if (!_requests.ContainsKey(clientId))
            {
                _requests[clientId] = new Queue<DateTime>();
            }

            var queue = _requests[clientId];
            var now = DateTime.UtcNow;

            // 移除過期的請求
            while (queue.Count > 0 && now - queue.Peek() > TIME_WINDOW)
            {
                queue.Dequeue();
            }

            // 檢查是否超過限制
            if (queue.Count >= MAX_REQUESTS)
            {
                context.Response.StatusCode = 429; // Too Many Requests
                context.Response.Headers.Add("Retry-After", "60");
                await context.Response.WriteAsync("請求過於頻繁，請稍後再試");
                return;
            }

            queue.Enqueue(now);
        }

        await _next(context);
    }
}
```

**3. 效能監控 Middleware**

```csharp
// Middleware/PerformanceMiddleware.cs
public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;

    public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;

            if (elapsed > 1000) // 超過 1 秒警告
            {
                _logger.LogWarning(
                    "慢速請求: {Method} {Path} 耗時 {Duration}ms",
                    context.Request.Method,
                    context.Request.Path,
                    elapsed);
            }
        }
    }
}
```

**4. 全域錯誤處理 Middleware**

```csharp
// Middleware/ErrorHandlingMiddleware.cs
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "發生未處理的例外");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "請求參數無效"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "未授權"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "資源不存在"),
            _ => (StatusCodes.Status500InternalServerError, "伺服器內部錯誤")
        };

        context.Response.StatusCode = response.Item1;

        return context.Response.WriteAsJsonAsync(new
        {
            statusCode = response.Item1,
            message = response.Item2,
            details = exception.Message
        });
    }
}
```

---

## 🌆 下午課程

## 4️⃣ 配置與設定（90分鐘）

### 4.1 appsettings.json

#### 配置檔案結構

```json
// appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MyDb;Trusted_Connection=True;"
  },
  "AppSettings": {
    "ApplicationName": "我的 API",
    "Version": "1.0.0",
    "MaxUploadSize": 10485760,
    "Features": {
      "EnableCache": true,
      "EnableLogging": true
    }
  },
  "Email": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-password",
    "FromAddress": "noreply@example.com"
  },
  "ApiKeys": {
    "Google": "your-google-api-key",
    "Azure": "your-azure-api-key"
  }
}
```

#### 使用 IConfiguration 讀取設定

```csharp
// 方法 1：直接注入 IConfiguration
public class ProductsController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ProductsController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("config")]
    public IActionResult GetConfig()
    {
        // 讀取單一值
        var appName = _configuration["AppSettings:ApplicationName"];
        var version = _configuration["AppSettings:Version"];

        // 讀取巢狀值
        var enableCache = _configuration.GetValue<bool>("AppSettings:Features:EnableCache");

        // 讀取連線字串
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        return Ok(new { appName, version, enableCache, connectionString });
    }
}
```

#### 方法 2：使用 Options Pattern（推薦）

```csharp
// Models/AppSettings.cs
public class AppSettings
{
    public string ApplicationName { get; set; }
    public string Version { get; set; }
    public int MaxUploadSize { get; set; }
    public FeatureSettings Features { get; set; }
}

public class FeatureSettings
{
    public bool EnableCache { get; set; }
    public bool EnableLogging { get; set; }
}

// Models/EmailSettings.cs
public class EmailSettings
{
    public string Host { get; set; }
    public int Port { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string FromAddress { get; set; }
}

// Program.cs - 註冊配置
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));

// Controllers/ConfigController.cs - 使用配置
public class ConfigController : ControllerBase
{
    private readonly AppSettings _appSettings;
    private readonly EmailSettings _emailSettings;

    public ConfigController(
        IOptions<AppSettings> appSettings,
        IOptions<EmailSettings> emailSettings)
    {
        _appSettings = appSettings.Value;
        _emailSettings = emailSettings.Value;
    }

    [HttpGet("app-info")]
    public IActionResult GetAppInfo()
    {
        return Ok(new
        {
            Name = _appSettings.ApplicationName,
            Version = _appSettings.Version,
            CacheEnabled = _appSettings.Features.EnableCache
        });
    }
}
```

### 4.2 環境變數與多環境配置

#### 環境設定檔

```json
// appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDb_Dev;Trusted_Connection=True;"
  },
  "AppSettings": {
    "ApplicationName": "我的 API (開發環境)"
  }
}

// appsettings.Production.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=MyDb_Prod;User Id=sa;Password=xxx;"
  },
  "AppSettings": {
    "ApplicationName": "我的 API (正式環境)"
  }
}
```

#### 使用 IWebHostEnvironment

```csharp
public class EnvironmentController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    public EnvironmentController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet("env-info")]
    public IActionResult GetEnvironmentInfo()
    {
        return Ok(new
        {
            EnvironmentName = _environment.EnvironmentName,
            IsDevelopment = _environment.IsDevelopment(),
            IsStaging = _environment.IsStaging(),
            IsProduction = _environment.IsProduction(),
            ContentRootPath = _environment.ContentRootPath,
            WebRootPath = _environment.WebRootPath
        });
    }
}

// Program.cs - 根據環境執行不同邏輯
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
```

#### 設定環境變數

```bash
# Windows (PowerShell)
$env:ASPNETCORE_ENVIRONMENT="Production"

# macOS/Linux
export ASPNETCORE_ENVIRONMENT=Production

# 執行應用程式
dotnet run
```

**launchSettings.json：**

```json
{
  "profiles": {
    "Development": {
      "commandName": "Project",
      "launchBrowser": true,
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      },
      "applicationUrl": "https://localhost:5001;http://localhost:5000"
    },
    "Staging": {
      "commandName": "Project",
      "launchBrowser": true,
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Staging"
      },
      "applicationUrl": "https://localhost:5001;http://localhost:5000"
    }
  }
}
```

### 4.3 日誌記錄（Logging）

#### 使用內建 Logging API

```csharp
// Controllers/LoggingController.cs
public class LoggingController : ControllerBase
{
    private readonly ILogger<LoggingController> _logger;

    public LoggingController(ILogger<LoggingController> logger)
    {
        _logger = logger;
    }

    [HttpGet("test-logging")]
    public IActionResult TestLogging()
    {
        // 不同的日誌等級
        _logger.LogTrace("這是 Trace 日誌");
        _logger.LogDebug("這是 Debug 日誌");
        _logger.LogInformation("這是 Information 日誌");
        _logger.LogWarning("這是 Warning 日誌");
        _logger.LogError("這是 Error 日誌");
        _logger.LogCritical("這是 Critical 日誌");

        // 帶參數的日誌
        var userId = 123;
        var userName = "張三";
        _logger.LogInformation("使用者 {UserId} ({UserName}) 已登入", userId, userName);

        // 記錄例外
        try
        {
            throw new Exception("測試例外");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "發生錯誤，使用者ID: {UserId}", userId);
        }

        return Ok("日誌已記錄");
    }
}
```

#### 配置日誌提供者

```json
// appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "MyApp.Controllers": "Debug"
    },
    "Console": {
      "IncludeScopes": true,
      "LogLevel": {
        "Default": "Information"
      }
    },
    "File": {
      "Path": "logs/app.log",
      "LogLevel": {
        "Default": "Warning"
      }
    }
  }
}
```

#### 使用第三方日誌框架（Serilog）

```bash
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
```

```csharp
// Program.cs
using Serilog;

// 配置 Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("應用程式啟動中...");

    var builder = WebApplication.CreateBuilder(args);

    // 使用 Serilog
    builder.Host.UseSerilog();

    builder.Services.AddControllers();

    var app = builder.Build();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "應用程式啟動失敗");
}
finally
{
    Log.CloseAndFlush();
}
```

---

## 5️⃣ 錯誤處理與例外處理（60分鐘）

### 5.1 錯誤處理 Middleware

#### 使用 UseExceptionHandler

```csharp
// Program.cs
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // 開發環境顯示詳細錯誤
}
else
{
    app.UseExceptionHandler("/error"); // 正式環境使用自訂錯誤頁面
    app.UseHsts();
}

// Controllers/ErrorController.cs
[ApiController]
public class ErrorController : ControllerBase
{
    [Route("/error")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult HandleError()
    {
        var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
        var exception = context?.Error;

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "發生錯誤",
            Detail = exception?.Message
        };

        return StatusCode(StatusCodes.Status500InternalServerError, problemDetails);
    }

    [Route("/error-dev")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult HandleErrorDevelopment([FromServices] IWebHostEnvironment env)
    {
        if (!env.IsDevelopment())
        {
            return NotFound();
        }

        var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
        var exception = context?.Error;

        return Problem(
            detail: exception?.StackTrace,
            title: exception?.Message);
    }
}
```

### 5.2 全域例外處理

#### 方法 1：使用 Middleware

```csharp
// Middleware/GlobalExceptionHandlerMiddleware.cs
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "發生未處理的例外");

        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            ArgumentNullException => (StatusCodes.Status400BadRequest, "參數不能為空"),
            ArgumentException => (StatusCodes.Status400BadRequest, "參數無效"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "未授權的存取"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "找不到資源"),
            InvalidOperationException => (StatusCodes.Status409Conflict, "操作衝突"),
            NotImplementedException => (StatusCodes.Status501NotImplemented, "功能尚未實作"),
            _ => (StatusCodes.Status500InternalServerError, "伺服器內部錯誤")
        };

        context.Response.StatusCode = statusCode;

        var errorResponse = new
        {
            StatusCode = statusCode,
            Message = message,
            Details = exception.Message,
            Timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(errorResponse);
    }
}

// Program.cs
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
```

#### 方法 2：使用 Exception Filter

```csharp
// Filters/GlobalExceptionFilter.cs
public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "發生未處理的例外");

        var statusCode = context.Exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Result = new ObjectResult(new
        {
            error = context.Exception.Message,
            statusCode
        })
        {
            StatusCode = statusCode
        };

        context.ExceptionHandled = true;
    }
}

// Program.cs - 註冊 Filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
});
```

#### 自訂例外類別

```csharp
// Exceptions/CustomExceptions.cs
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

// 在 Controller 中使用
[HttpGet("{id}")]
public IActionResult GetProduct(int id)
{
    var product = _products.FirstOrDefault(p => p.Id == id);
    
    if (product == null)
    {
        throw new NotFoundException($"找不到 ID 為 {id} 的產品");
    }

    return Ok(product);
}
```

---

## 6️⃣ 安全性基礎（90分鐘）

### 6.1 身分驗證與授權

#### 基本概念

- **Authentication（身分驗證）**：確認「你是誰」
- **Authorization（授權）**：確認「你能做什麼」

#### 使用 Authorize 屬性

```csharp
// Controllers/SecureController.cs
[ApiController]
[Route("api/[controller]")]
public class SecureController : ControllerBase
{
    // 所有人都可以存取
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok("這是公開端點");
    }

    // 需要登入
    [Authorize]
    [HttpGet("protected")]
    public IActionResult Protected()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Ok($"你已登入，使用者 ID: {userId}");
    }

    // 需要特定角色
    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnly()
    {
        return Ok("這是管理員專用端點");
    }

    // 需要多個角色之一
    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("admin-or-manager")]
    public IActionResult AdminOrManager()
    {
        return Ok("管理員或經理可存取");
    }

    // 使用策略
    [Authorize(Policy = "RequireAge18")]
    [HttpGet("adults-only")]
    public IActionResult AdultsOnly()
    {
        return Ok("需要年滿 18 歲");
    }
}
```

#### 角色管理

```csharp
// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public List<string> Roles { get; set; } = new();
}

// 檢查使用者角色
if (User.IsInRole("Admin"))
{
    // 管理員邏輯
}
```

### 6.2 CORS（跨來源資源共享）

#### 配置 CORS 政策

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// 方法 1：允許所有來源（僅供開發使用）
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 方法 2：指定特定來源（推薦）
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("https://example.com", "https://app.example.com")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // 允許憑證（Cookie）
    });
});

// 方法 3：詳細配置
builder.Services.AddCors(options =>
{
    options.AddPolicy("DetailedPolicy", policy =>
    {
        policy.WithOrigins("https://example.com")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .WithHeaders("Content-Type", "Authorization")
              .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
    });
});

var app = builder.Build();

// 啟用 CORS（必須在 UseRouting 之後，UseAuthorization 之前）
app.UseCors("AllowSpecificOrigin");

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

#### 針對特定 Controller 或 Action 套用 CORS

```csharp
// 套用到整個 Controller
[EnableCors("AllowSpecificOrigin")]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // ...
}

// 套用到特定 Action
[HttpGet]
[EnableCors("AllowAll")]
public IActionResult GetAll()
{
    // ...
}

// 停用 CORS
[HttpPost]
[DisableCors]
public IActionResult Create([FromBody] Product product)
{
    // ...
}
```

#### HTTPS 強制

```csharp
// Program.cs
var app = builder.Build();

// 強制使用 HTTPS
app.UseHttpsRedirection();

// 啟用 HSTS（HTTP Strict Transport Security）
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
```

---

## 📝 實作練習

### 練習 1：建立待辦事項 API
建立一個完整的 CRUD API：
- 模型：TodoItem（Id, Title, Description, IsCompleted, DueDate）
- 實作所有 CRUD 操作
- 加入模型驗證
- 使用 Swagger 測試

### 練習 2：自訂 Middleware
建立以下 Middleware：
- 請求計時器（記錄每個請求的處理時間）
- IP 白名單（只允許特定 IP 存取）
- 請求追蹤（為每個請求分配唯一 ID）

### 練習 3：配置管理
- 建立多環境配置檔（Development, Staging, Production）
- 使用 Options Pattern 管理設定
- 實作環境切換

### 練習 4：錯誤處理
- 實作全域例外處理 Middleware
- 建立自訂例外類別
- 返回標準化的錯誤回應

---

## 🎯 學習檢核

完成本課程後，你應該能夠：

- ✅ 理解 ASP.NET Core 的架構與運作原理
- ✅ 建立 RESTful API 並實作 CRUD 操作
- ✅ 使用屬性路由和模型驗證
- ✅ 建立和使用自訂 Middleware
- ✅ 管理應用程式配置和日誌
- ✅ 實作錯誤處理機制
- ✅ 配置 CORS 和基本安全性

---

## 📚 延伸閱讀

1. [ASP.NET Core 官方文件](https://docs.microsoft.com/aspnet/core/)
2. [Middleware 深入探討](https://docs.microsoft.com/aspnet/core/fundamentals/middleware/)
3. [依賴注入最佳實踐](https://docs.microsoft.com/aspnet/core/fundamentals/dependency-injection)
4. [配置管理](https://docs.microsoft.com/aspnet/core/fundamentals/configuration/)
5. [日誌記錄](https://docs.microsoft.com/aspnet/core/fundamentals/logging/)

祝學習順利！🚀
