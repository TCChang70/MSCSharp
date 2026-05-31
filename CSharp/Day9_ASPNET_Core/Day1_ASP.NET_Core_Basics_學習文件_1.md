# Day 1：ASP.NET Core 基礎 - 完整學習文件

## 📋 課程目標
- 理解 ASP.NET Core 的架構與核心概念
- 學會建立基本的 RESTful API
- 掌握 Middleware 的使用與自訂
- 了解配置管理與錯誤處理
- 學習 API 安全性基礎

---

## 🌅 上午課程

## 1. ASP.NET Core 簡介

### 1.1 什麼是 ASP.NET Core

**ASP.NET Core** 是一個跨平台、高效能的開源框架，用於建立現代化、雲端化的網路應用程式。

#### 主要特性
- ✅ **跨平台**：支援 Windows、Linux、macOS
- ✅ **高效能**：相較於傳統 ASP.NET Framework 效能大幅提升
- ✅ **模組化**：使用 NuGet 套件管理依賴
- ✅ **開源**：完全開源，社群活躍
- ✅ **內建依賴注入**：原生支援 DI 模式
- ✅ **統一開發體驗**：MVC、Web API、Razor Pages 統一架構

#### ASP.NET Core 與 .NET Framework 的差異

| 特性 | ASP.NET Core | ASP.NET Framework |
|------|--------------|-------------------|
| 平台支援 | Windows, Linux, macOS | 僅 Windows |
| 效能 | 高效能 | 相對較慢 |
| 部署 | 自包含部署 (Self-contained) | 依賴系統安裝 .NET |
| 開源 | 完全開源 | 部分開源 |
| 配置方式 | Program.cs | Web.config |
| 依賴注入 | 內建支援 | 需額外套件 |

---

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

#### 使用 Visual Studio 建立專案

1. 開啟 Visual Studio 2022
2. 選擇「建立新專案」
3. 搜尋並選擇「ASP.NET Core Web API」
4. 設定專案名稱為 `MyFirstApi`
5. 選擇 .NET 6.0 或更新版本
6. 取消勾選「使用控制器」（若要使用 Minimal API）或保持勾選（使用傳統 Controller）
7. 點擊「建立」

#### 專案結構介紹

```
MyFirstApi/
│
├── Controllers/             # 控制器目錄
│   └── WeatherForecastController.cs
│
├── Properties/
│   └── launchSettings.json  # 啟動設定
│
├── appsettings.json         # 應用程式設定檔
├── appsettings.Development.json  # 開發環境設定
├── Program.cs               # 應用程式入口點
├── WeatherForecast.cs       # 模型類別
└── MyFirstApi.csproj        # 專案檔
```

---

### 1.3 Program.cs 詳解

在 .NET 6+ 中，`Program.cs` 是應用程式的主要入口點，整合了以往的 `Startup.cs` 功能。

#### Program.cs 基本結構

```csharp
// 建立 WebApplicationBuilder
var builder = WebApplication.CreateBuilder(args);

// ========== 配置服務（Services）==========
// 加入控制器服務
builder.Services.AddControllers();

// 加入 API 文件生成工具 (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ========== 建立應用程式 ==========
var app = builder.Build();

// ========== 配置 Middleware（中介軟體）==========
// 開發環境啟用 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS 重新導向
app.UseHttpsRedirection();

// 授權中介軟體
app.UseAuthorization();

// 對應控制器路由
app.MapControllers();

// ========== 執行應用程式 ==========
app.Run();
```

#### 依賴注入（Dependency Injection）

ASP.NET Core 內建依賴注入容器，支援三種生命週期：

```csharp
// ========== 服務生命週期 ==========

// Transient：每次請求都建立新實例
builder.Services.AddTransient<IMyService, MyService>();

// Scoped：每個 HTTP 請求建立一個實例，請求內共用
builder.Services.AddScoped<IMyService, MyService>();

// Singleton：整個應用程式只建立一個實例
builder.Services.AddSingleton<IMyService, MyService>();
```

#### 實用範例：註冊自訂服務

```csharp
// 定義介面
public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
}

// 實作介面
public class EmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        // 發送郵件邏輯
        await Task.Delay(100); // 模擬非同步操作
        Console.WriteLine($"Email sent to {to}");
    }
}

// 在 Program.cs 註冊服務
builder.Services.AddScoped<IEmailService, EmailService>();

// 在 Controller 中使用
[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly IEmailService _emailService;

    // 透過建構式注入
    public NotificationController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendEmail(string email)
    {
        await _emailService.SendEmailAsync(email, "Test", "Hello!");
        return Ok("Email sent");
    }
}
```

---

## 2. 建立 RESTful API

### 2.1 Controller 與路由

#### 建立第一個 Controller

```csharp
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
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
                new { Id = 1, Name = "Laptop", Price = 999.99 },
                new { Id = 2, Name = "Mouse", Price = 29.99 }
            };
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = new { Id = id, Name = "Laptop", Price = 999.99 };
            return Ok(product);
        }
    }
}
```

#### 路由模式

**1. 屬性路由（Attribute Routing）** - 推薦使用

```csharp
[ApiController]
[Route("api/[controller]")]  // [controller] 會被替換為控制器名稱（不含 Controller）
public class ProductsController : ControllerBase
{
    // api/products
    [HttpGet]
    public IActionResult GetAll() { }

    // api/products/5
    [HttpGet("{id}")]
    public IActionResult GetById(int id) { }

    // api/products/5/reviews
    [HttpGet("{id}/reviews")]
    public IActionResult GetReviews(int id) { }

    // api/products/search?name=laptop
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name) { }
}
```

**2. 自訂路由**

```csharp
[Route("api/v1/products")]  // 固定路由
public class ProductsController : ControllerBase
{
    [HttpGet]
    [Route("active")]  // api/v1/products/active
    public IActionResult GetActive() { }

    [HttpGet]
    [Route("category/{categoryId}")]  // api/v1/products/category/5
    public IActionResult GetByCategory(int categoryId) { }
}
```

---

### 2.2 HTTP 動詞與 CRUD 操作

#### 完整的 CRUD Controller

```csharp
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // 模擬資料庫
        private static List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 999.99m, Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Price = 29.99m, Stock = 50 }
        };

        // ========== CREATE（建立）==========
        // POST: api/products
        [HttpPost]
        public IActionResult Create([FromBody] ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = new Product
            {
                Id = _products.Max(p => p.Id) + 1,
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock
            };

            _products.Add(product);

            // 返回 201 Created，並包含新建資源的位置
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // ========== READ（讀取）==========
        // GET: api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound(new { Message = $"Product with ID {id} not found" });
            }

            return Ok(product);
        }

        // ========== UPDATE（更新）==========
        // PUT: api/products/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProductUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            return Ok(product);
        }

        // PATCH: api/products/5
        [HttpPatch("{id}")]
        public IActionResult PartialUpdate(int id, [FromBody] ProductPatchDto dto)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            // 只更新提供的欄位
            if (dto.Name != null) product.Name = dto.Name;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.Stock.HasValue) product.Stock = dto.Stock.Value;

            return Ok(product);
        }

        // ========== DELETE（刪除）==========
        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            _products.Remove(product);

            return NoContent(); // 204 No Content
        }
    }

    // ========== 模型類別 ==========
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class ProductUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class ProductPatchDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
    }
}
```

#### HTTP 狀態碼最佳實踐

| 狀態碼 | 說明 | 使用時機 |
|--------|------|----------|
| 200 OK | 請求成功 | GET, PUT, PATCH 成功 |
| 201 Created | 資源建立成功 | POST 成功 |
| 204 No Content | 請求成功但無內容 | DELETE 成功 |
| 400 Bad Request | 請求格式錯誤 | 驗證失敗 |
| 401 Unauthorized | 未授權 | 未登入 |
| 403 Forbidden | 禁止存取 | 無權限 |
| 404 Not Found | 資源不存在 | 找不到資源 |
| 500 Internal Server Error | 伺服器錯誤 | 系統異常 |

---

### 2.3 模型驗證

#### 使用 Data Annotations

```csharp
using System.ComponentModel.DataAnnotations;

public class ProductCreateDto
{
    [Required(ErrorMessage = "產品名稱為必填")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "產品名稱長度必須介於 2-100 字元")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 999999.99, ErrorMessage = "價格必須介於 0.01 到 999999.99")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "庫存不能為負數")]
    public int Stock { get; set; }

    [EmailAddress(ErrorMessage = "請提供有效的電子郵件地址")]
    public string? ContactEmail { get; set; }

    [Url(ErrorMessage = "請提供有效的 URL")]
    public string? ProductUrl { get; set; }
}
```

#### 常用驗證屬性

```csharp
public class UserRegistrationDto
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MinLength(8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "密碼必須包含大小寫字母和數字")]
    public string Password { get; set; }

    [Compare("Password", ErrorMessage = "密碼不一致")]
    public string ConfirmPassword { get; set; }

    [Range(18, 100)]
    public int Age { get; set; }

    [Phone]
    public string? PhoneNumber { get; set; }

    [CreditCard]
    public string? CreditCardNumber { get; set; }
}
```

#### 自訂驗證屬性

```csharp
using System.ComponentModel.DataAnnotations;

public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is DateTime dateTime)
        {
            if (dateTime <= DateTime.Now)
            {
                return new ValidationResult("日期必須是未來的時間");
            }
        }
        return ValidationResult.Success;
    }
}

// 使用自訂驗證
public class EventDto
{
    public string Name { get; set; }

    [FutureDate]
    public DateTime EventDate { get; set; }
}
```

#### 自訂複雜驗證邏輯

```csharp
public class OrderDto : IValidatableObject
{
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public string PaymentMethod { get; set; }

    // 實作 IValidatableObject
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DiscountAmount > TotalAmount)
        {
            yield return new ValidationResult(
                "折扣金額不能大於總金額",
                new[] { nameof(DiscountAmount) }
            );
        }

        if (TotalAmount > 10000 && PaymentMethod == "Cash")
        {
            yield return new ValidationResult(
                "超過 10000 元不能使用現金支付",
                new[] { nameof(PaymentMethod) }
            );
        }
    }
}
```

#### 在 Controller 中處理驗證

```csharp
[HttpPost]
public IActionResult Create([FromBody] ProductCreateDto dto)
{
    // ASP.NET Core 會自動驗證並填充 ModelState
    if (!ModelState.IsValid)
    {
        // 返回驗證錯誤詳情
        return BadRequest(ModelState);
    }

    // 驗證通過，處理業務邏輯
    // ...
    return Ok();
}

// 自訂錯誤回應格式
[HttpPost("custom-validation")]
public IActionResult CreateWithCustomValidation([FromBody] ProductCreateDto dto)
{
    if (!ModelState.IsValid)
    {
        var errors = ModelState
            .Where(x => x.Value.Errors.Any())
            .Select(x => new
            {
                Field = x.Key,
                Errors = x.Value.Errors.Select(e => e.ErrorMessage)
            });

        return BadRequest(new { Message = "驗證失敗", Errors = errors });
    }

    return Ok();
}
```

---

## 3. 中介軟體（Middleware）

### 3.1 Middleware 概念

Middleware 是組成應用程式請求處理管線的軟體元件，每個元件可以：
- 選擇是否將請求傳遞給下一個元件
- 在管線中下一個元件之前和之後執行工作

#### Middleware 執行順序

```csharp
var app = builder.Build();

// ========== Middleware 執行順序很重要 ==========

// 1. 例外處理（最外層）
app.UseExceptionHandler("/error");

// 2. HTTPS 重新導向
app.UseHttpsRedirection();

// 3. 靜態檔案
app.UseStaticFiles();

// 4. 路由
app.UseRouting();

// 5. CORS（跨來源資源共用）
app.UseCors();

// 6. 驗證
app.UseAuthentication();

// 7. 授權
app.UseAuthorization();

// 8. 端點（最內層）
app.MapControllers();

app.Run();
```

#### Middleware 管線流程

```
Request →  
    [Exception Handler] →  
        [HTTPS Redirect] →  
            [Static Files] →  
                [Routing] →  
                    [CORS] →  
                        [Authentication] →  
                            [Authorization] →  
                                [Endpoint]
                                ↓
                            [Authorization] ←
                        [CORS] ←
                    [Routing] ←
                [Static Files] ←
            [HTTPS Redirect] ←
        [Exception Handler] ←
← Response
```

### 3.2 使用內建 Middleware

#### 靜態檔案 Middleware

```csharp
// 啟用靜態檔案服務（預設從 wwwroot 目錄）
app.UseStaticFiles();

// 自訂靜態檔案目錄
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "MyStaticFiles")),
    RequestPath = "/StaticFiles"
});
```

#### 日誌 Middleware

```csharp
// Program.cs
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// 在 Controller 使用
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("GetAll method called");
        _logger.LogWarning("This is a warning");
        _logger.LogError("This is an error");
        
        return Ok();
    }
}
```

---

### 3.3 自訂 Middleware

#### 方法 1：使用 Lambda 表達式

```csharp
app.Use(async (context, next) =>
{
    // 請求處理前
    Console.WriteLine($"Request: {context.Request.Path}");
    
    // 呼叫下一個 Middleware
    await next();
    
    // 回應處理後
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});
```

#### 方法 2：建立 Middleware 類別（推薦）

```csharp
// RequestLoggingMiddleware.cs
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 記錄請求資訊
        var startTime = DateTime.UtcNow;
        _logger.LogInformation(
            "Request {Method} {Path} started at {Time}",
            context.Request.Method,
            context.Request.Path,
            startTime);

        try
        {
            // 呼叫下一個 Middleware
            await _next(context);
        }
        finally
        {
            // 記錄回應資訊
            var duration = DateTime.UtcNow - startTime;
            _logger.LogInformation(
                "Request {Method} {Path} completed with {StatusCode} in {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                duration.TotalMilliseconds);
        }
    }
}

// 擴充方法讓註冊更簡潔
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}

// Program.cs 中使用
app.UseRequestLogging();
```

#### 實用範例：API Key 驗證 Middleware

```csharp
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
        // 從設定讀取有效的 API Key
        var validApiKey = configuration["ApiKey"];

        // 從請求標頭取得 API Key
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var providedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        // 驗證 API Key
        if (!validApiKey.Equals(providedApiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        // API Key 有效，繼續處理
        await _next(context);
    }
}

// 使用
app.UseMiddleware<ApiKeyMiddleware>();
```

#### 實用範例：請求/回應修改 Middleware

```csharp
public class ResponseHeaderMiddleware
{
    private readonly RequestDelegate _next;

    public ResponseHeaderMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 在所有回應加入自訂標頭
        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Add("X-Custom-Header", "My Custom Value");
            context.Response.Headers.Add("X-Powered-By", "ASP.NET Core");
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
```

#### 實用範例：請求限流 Middleware

```csharp
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly Dictionary<string, RequestInfo> _requests = new();
    private const int MaxRequestsPerMinute = 10;

    public RateLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTime.UtcNow;

        lock (_requests)
        {
            // 清理過期記錄
            var expiredKeys = _requests
                .Where(kvp => (now - kvp.Value.FirstRequestTime).TotalMinutes > 1)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in expiredKeys)
            {
                _requests.Remove(key);
            }

            // 檢查請求數
            if (_requests.TryGetValue(clientIp, out var requestInfo))
            {
                if (requestInfo.Count >= MaxRequestsPerMinute)
                {
                    context.Response.StatusCode = 429; // Too Many Requests
                    await context.Response.WriteAsync("Rate limit exceeded. Try again later.");
                    return;
                }
                requestInfo.Count++;
            }
            else
            {
                _requests[clientIp] = new RequestInfo
                {
                    FirstRequestTime = now,
                    Count = 1
                };
            }
        }

        await _next(context);
    }

    private class RequestInfo
    {
        public DateTime FirstRequestTime { get; set; }
        public int Count { get; set; }
    }
}
```

---

## 🌆 下午課程

## 4. 配置與設定

### 4.1 appsettings.json

#### 基本結構

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDB;User Id=sa;Password=xxx;"
  },
  "AppSettings": {
    "ApplicationName": "My First API",
    "MaxUploadSize": 10485760,
    "EnableFeatureX": true
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "noreply@example.com",
    "SenderName": "My App"
  }
}
```

#### 讀取配置

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// 方法 1：直接使用 IConfiguration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var appName = builder.Configuration["AppSettings:ApplicationName"];
var maxSize = builder.Configuration.GetValue<int>("AppSettings:MaxUploadSize");

// 方法 2：使用強型別配置（推薦）
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));

// Controller 中使用
[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IOptions<EmailSettings> _emailSettings;

    public ConfigController(
        IConfiguration configuration,
        IOptions<EmailSettings> emailSettings)
    {
        _configuration = configuration;
        _emailSettings = emailSettings;
    }

    [HttpGet("app-name")]
    public IActionResult GetAppName()
    {
        var appName = _configuration["AppSettings:ApplicationName"];
        return Ok(new { AppName = appName });
    }

    [HttpGet("email-settings")]
    public IActionResult GetEmailSettings()
    {
        var settings = _emailSettings.Value;
        return Ok(settings);
    }
}

// 強型別配置類別
public class EmailSettings
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
}
```

---

### 4.2 多環境配置

#### 環境檔案

ASP.NET Core 支援多個環境：
- `appsettings.json` - 基礎設定
- `appsettings.Development.json` - 開發環境
- `appsettings.Staging.json` - 測試環境
- `appsettings.Production.json` - 正式環境

#### appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDB_Dev;User Id=dev;Password=dev123;"
  },
  "AppSettings": {
    "EnableDebugMode": true,
    "UseLocalStorage": true
  }
}
```

#### appsettings.Production.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=MyDB_Prod;User Id=prod;Password=xxx;"
  },
  "AppSettings": {
    "EnableDebugMode": false,
    "UseLocalStorage": false
  }
}
```

#### 使用 IWebHostEnvironment

```csharp
[ApiController]
[Route("api/[controller]")]
public class EnvironmentController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;

    public EnvironmentController(
        IWebHostEnvironment env,
        IConfiguration configuration)
    {
        _env = env;
        _configuration = configuration;
    }

    [HttpGet("info")]
    public IActionResult GetEnvironmentInfo()
    {
        return Ok(new
        {
            EnvironmentName = _env.EnvironmentName,
            IsDevelopment = _env.IsDevelopment(),
            IsProduction = _env.IsProduction(),
            IsStaging = _env.IsStaging(),
            ContentRootPath = _env.ContentRootPath,
            WebRootPath = _env.WebRootPath
        });
    }

    [HttpGet("conditional-feature")]
    public IActionResult ConditionalFeature()
    {
        if (_env.IsDevelopment())
        {
            // 開發環境的特殊處理
            return Ok("Development mode - Debug info enabled");
        }
        else
        {
            return Ok("Production mode");
        }
    }
}

// Program.cs 中條件配置
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
```

#### 設定環境變數

**Windows (PowerShell)**
```powershell
$env:ASPNETCORE_ENVIRONMENT="Production"
dotnet run
```

**Linux/macOS**
```bash
export ASPNETCORE_ENVIRONMENT=Production
dotnet run
```

**launchSettings.json**
```json
{
  "profiles": {
    "Development": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "Production": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Production"
      }
    }
  }
}
```

---

### 4.3 日誌記錄（Logging）

#### 基本日誌使用

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        _logger.LogTrace("Trace log - very detailed");
        _logger.LogDebug("Debug log - id: {ProductId}", id);
        _logger.LogInformation("Getting product with ID: {ProductId}", id);
        _logger.LogWarning("Warning - product stock is low");
        _logger.LogError("Error occurred while fetching product");
        _logger.LogCritical("Critical error - database unavailable");

        return Ok();
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        try
        {
            _logger.LogInformation("Creating new product: {ProductName}", product.Name);
            
            // 業務邏輯
            
            _logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product: {ProductName}", product.Name);
            return StatusCode(500, "An error occurred");
        }
    }
}
```

#### 配置日誌等級

```json
// appsettings.json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "MyApp.Controllers": "Debug"
    }
  }
}
```

#### 日誌等級說明

| 等級 | 值 | 說明 | 使用時機 |
|------|-----|------|----------|
| Trace | 0 | 最詳細的訊息 | 追蹤程式執行流程 |
| Debug | 1 | 除錯資訊 | 開發時期除錯 |
| Information | 2 | 一般資訊 | 重要流程記錄 |
| Warning | 3 | 警告訊息 | 潛在問題 |
| Error | 4 | 錯誤訊息 | 可恢復的錯誤 |
| Critical | 5 | 嚴重錯誤 | 系統崩潰 |
| None | 6 | 停用日誌 | 不記錄 |

#### 進階日誌配置

```csharp
// Program.cs
builder.Logging.ClearProviders(); // 清除預設提供者
builder.Logging.AddConsole();     // 加入主控台日誌
builder.Logging.AddDebug();       // 加入偵錯日誌
builder.Logging.AddEventLog();    // 加入 Windows 事件日誌

// 設定最低日誌等級
builder.Logging.SetMinimumLevel(LogLevel.Warning);

// 針對特定類別設定
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("MyApp.Controllers", LogLevel.Debug);
```

---

## 5. 錯誤處理與例外處理

### 5.1 全域例外處理

#### 使用 UseExceptionHandler

```csharp
// Program.cs
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // 開發環境顯示詳細錯誤
}
else
{
    app.UseExceptionHandler("/error"); // 正式環境使用自訂錯誤處理
}

// 錯誤處理端點
app.MapGet("/error", (HttpContext context) =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>();
    var exception = error?.Error;

    return Results.Problem(
        title: "An error occurred",
        detail: exception?.Message,
        statusCode: 500
    );
});
```

#### 自訂例外處理 Middleware

```csharp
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
            _logger.LogError(ex, "An unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var response = exception switch
        {
            NotFoundException => new ErrorResponse
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Resource not found",
                Details = exception.Message
            },
            ValidationException => new ErrorResponse
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Validation error",
                Details = exception.Message
            },
            UnauthorizedException => new ErrorResponse
            {
                StatusCode = StatusCodes.Status401Unauthorized,
                Message = "Unauthorized",
                Details = exception.Message
            },
            _ => new ErrorResponse
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "Internal server error",
                Details = "An unexpected error occurred"
            }
        };

        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}

// 錯誤回應模型
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

// 自訂例外類別
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

// Program.cs 註冊
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
```

#### 在 Controller 中使用自訂例外

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        
        if (product == null)
        {
            throw new NotFoundException($"Product with ID {id} not found");
        }

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create([FromBody] ProductCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Product name is required");
        }

        // 業務邏輯...
        return Ok();
    }
}
```

---

## 6. 安全性基礎

### 6.1 CORS（跨來源資源共用）

#### 基本 CORS 配置

```csharp
// Program.cs

// 定義 CORS 政策
builder.Services.AddCors(options =>
{
    // 政策 1：允許所有來源（僅用於開發）
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });

    // 政策 2：限制特定來源（推薦用於正式環境）
    options.AddPolicy("AllowSpecificOrigin", policy =>
    {
        policy.WithOrigins("https://example.com", "https://app.example.com")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // 允許傳送 Cookie
    });

    // 政策 3：細緻化控制
    options.AddPolicy("RestrictedPolicy", policy =>
    {
        policy.WithOrigins("https://example.com")
              .WithMethods("GET", "POST")
              .WithHeaders("Content-Type", "Authorization")
              .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
    });
});

var app = builder.Build();

// 套用 CORS 政策
app.UseCors("AllowSpecificOrigin");

// 或根據環境套用
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAll");
}
else
{
    app.UseCors("AllowSpecificOrigin");
}
```

#### Controller/Action 層級的 CORS

```csharp
// 整個 Controller 套用
[EnableCors("AllowSpecificOrigin")]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // 所有 Action 都套用政策
}

// 特定 Action 套用
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    [HttpGet]
    [EnableCors("AllowAll")]
    public IActionResult GetAll() { }

    [HttpPost]
    [EnableCors("RestrictedPolicy")]
    public IActionResult Create() { }

    [HttpDelete("{id}")]
    [DisableCors] // 停用 CORS
    public IActionResult Delete(int id) { }
}
```

---

### 6.2 身分驗證與授權基礎

#### 使用 [Authorize] 屬性

```csharp
// Program.cs
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

app.UseAuthentication(); // 必須在 UseAuthorization 之前
app.UseAuthorization();

// Controller
[ApiController]
[Route("api/[controller]")]
public class SecureController : ControllerBase
{
    // 此 Action 需要授權
    [Authorize]
    [HttpGet("protected")]
    public IActionResult GetProtectedData()
    {
        var username = User.Identity?.Name;
        return Ok(new { Message = $"Hello {username}, this is protected data" });
    }

    // 公開 Action
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult GetPublicData()
    {
        return Ok(new { Message = "This is public data" });
    }

    // 需要特定角色
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(new { Message = "Deleted successfully" });
    }

    // 需要多個角色其中之一
    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id}")]
    public IActionResult Update(int id)
    {
        return Ok();
    }
}
```

#### 簡單的 API Key 授權

```csharp
// ApiKeyAuthenticationHandler.cs
public class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private const string API_KEY_HEADER = "X-API-Key";

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock)
        : base(options, logger, encoder, clock)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(API_KEY_HEADER, out var apiKeyHeaderValues))
        {
            return Task.FromResult(AuthenticateResult.Fail("API Key header not found"));
        }

        var providedApiKey = apiKeyHeaderValues.FirstOrDefault();
        var validApiKey = "my-secret-api-key"; // 實際應從配置讀取

        if (string.IsNullOrEmpty(providedApiKey) || !providedApiKey.Equals(validApiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid API Key"));
        }

        var claims = new[] { new Claim(ClaimTypes.Name, "ApiUser") };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

// Program.cs 註冊
builder.Services.AddAuthentication("ApiKey")
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("ApiKey", null);

builder.Services.AddAuthorization();
```

---

## 📝 實作練習

### 練習 1：建立完整的 CRUD API

建立一個 `Books` API，包含以下功能：
- GET /api/books - 取得所有書籍
- GET /api/books/{id} - 取得特定書籍
- POST /api/books - 新增書籍
- PUT /api/books/{id} - 更新書籍
- DELETE /api/books/{id} - 刪除書籍

要求：
- 使用模型驗證
- 實作適當的錯誤處理
- 返回正確的 HTTP 狀態碼

### 練習 2：建立自訂 Middleware

建立一個 Request Timing Middleware，記錄每個請求的處理時間，並在回應標頭加入 `X-Response-Time`。

### 練習 3：多環境配置

- 建立開發、測試、正式三個環境的配置檔
- 每個環境使用不同的資料庫連線字串
- 正式環境停用 Swagger

### 練習 4：全域例外處理

實作完整的全域例外處理機制，處理以下情境：
- 資源找不到（404）
- 驗證錯誤（400）
- 伺服器錯誤（500）
- 未授權存取（401）

---

## 🎯 重點回顧

### ASP.NET Core 基礎
- ✅ ASP.NET Core 是跨平台、高效能的 Web 框架
- ✅ Program.cs 是應用程式入口點，整合服務配置與 Middleware
- ✅ 內建依賴注入容器，支援 Transient、Scoped、Singleton

### RESTful API
- ✅ 使用 Controller 和屬性路由建立 API
- ✅ HTTP 動詞對應 CRUD 操作（GET, POST, PUT, PATCH, DELETE）
- ✅ 使用 Data Annotations 進行模型驗證
- ✅ 返回正確的 HTTP 狀態碼

### Middleware
- ✅ Middleware 組成請求處理管線，執行順序很重要
- ✅ 可使用內建 Middleware 或建立自訂 Middleware
- ✅ Middleware 可在請求前後執行邏輯

### 配置與日誌
- ✅ 使用 appsettings.json 管理配置
- ✅ 支援多環境配置（Development、Staging、Production）
- ✅ 使用 ILogger 記錄日誌，了解不同日誌等級

### 錯誤處理與安全性
- ✅ 實作全域例外處理 Middleware
- ✅ 配置 CORS 政策允許跨來源請求
- ✅ 使用 [Authorize] 屬性保護 API
- ✅ 了解基本的身分驗證與授權概念

---

## 📚 延伸學習資源

- [ASP.NET Core 官方文件](https://docs.microsoft.com/aspnet/core)
- [RESTful API 設計最佳實踐](https://restfulapi.net/)
- [Middleware 深入探討](https://docs.microsoft.com/aspnet/core/fundamentals/middleware)

---

**下一步：Day 2 - 資料庫整合與進階功能**
