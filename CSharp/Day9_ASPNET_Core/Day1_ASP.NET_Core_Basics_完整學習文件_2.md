# Day 1：ASP.NET Core 基礎 - 完整學習文件

## 📚 學習目標
- 理解 ASP.NET Core 的核心概念與架構
- 學會建立第一個 ASP.NET Core Web API 專案
- 掌握 Controller 與路由的使用
- 理解 Middleware 的概念與應用
- 學會配置應用程式設定
- 實作錯誤處理與安全性基礎

---

## 🌅 上午課程

### 1️⃣ ASP.NET Core 簡介（60分鐘）

#### 1.1 什麼是 ASP.NET Core

ASP.NET Core 是一個跨平台、高效能的框架，用於建立現代化的雲端應用程式、Web 應用程式和 API。

**核心特性：**
- ✅ **跨平台**：可在 Windows、macOS、Linux 上運行
- ✅ **高效能**：相比傳統 ASP.NET 提升 10 倍以上
- ✅ **開源**：完全開源，社群活躍
- ✅ **模組化**：輕量級、可依需求載入功能
- ✅ **現代化**：支援最新的 C# 特性

#### 1.2 ASP.NET Core 與 .NET Framework 的差異

| 特性 | ASP.NET Core | ASP.NET Framework |
|------|--------------|-------------------|
| 平台支援 | 跨平台（Windows、macOS、Linux） | 僅 Windows |
| 效能 | 高效能、輕量級 | 較重量級 |
| 部署 | 可自包含部署 | 依賴系統安裝 |
| 開源 | 完全開源 | 部分開源 |
| 依賴注入 | 內建支援 | 需第三方套件 |

#### 1.3 Middleware 與請求處理管線

在 ASP.NET Core 中，每個 HTTP 請求都會經過一系列的 Middleware（中介軟體）處理。

**請求處理流程：**
```
瀏覽器 → Middleware 1 → Middleware 2 → Middleware 3 → 應用程式邏輯
         ↑                                                    ↓
         ←─────────────────── Response ──────────────────────┘
```

**常見的內建 Middleware：**
- `UseRouting()` - 路由處理
- `UseAuthentication()` - 身分驗證
- `UseAuthorization()` - 授權檢查
- `UseStaticFiles()` - 靜態檔案服務
- `UseExceptionHandler()` - 例外處理

---

### 2️⃣ 建立第一個 ASP.NET Core 專案（60分鐘）

#### 2.1 使用命令列建立專案

```bash
# 建立新的 Web API 專案
dotnet new webapi -n MyFirstApi

# 進入專案目錄
cd MyFirstApi

# 執行專案
dotnet run
```

#### 2.2 專案結構介紹

```
MyFirstApi/
├── Controllers/           # 控制器目錄
│   └── WeatherForecastController.cs
├── Properties/
│   └── launchSettings.json  # 啟動設定
├── appsettings.json      # 應用程式配置
├── appsettings.Development.json  # 開發環境配置
├── Program.cs            # 程式進入點
├── MyFirstApi.csproj     # 專案檔
└── WeatherForecast.cs    # 模型類別
```

#### 2.3 Program.cs 詳解

```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 步驟 1: 添加服務到容器（Dependency Injection Container）
builder.Services.AddControllers();  // 添加 Controller 支援
builder.Services.AddEndpointsApiExplorer();  // API 端點探索
builder.Services.AddSwaggerGen();  // Swagger 文件生成

var app = builder.Build();

// 步驟 2: 配置 HTTP 請求管線（Middleware Pipeline）
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();      // 啟用 Swagger
    app.UseSwaggerUI();    // 啟用 Swagger UI
}

app.UseHttpsRedirection();  // HTTPS 重定向
app.UseAuthorization();     // 授權中介軟體
app.MapControllers();       // 映射 Controller 路由

app.Run();  // 執行應用程式
```

**重要概念：**
- `builder.Services`：用於註冊服務（依賴注入）
- `app.Use*`：用於配置 Middleware
- `app.MapControllers()`：將 HTTP 請求映射到對應的 Controller

#### 2.4 第一個 Controller

```csharp
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
    [ApiController]  // 標記為 API Controller
    [Route("api/[controller]")]  // 路由模板
    public class HelloController : ControllerBase
    {
        // GET: api/hello
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { Message = "Hello, ASP.NET Core!" });
        }

        // GET: api/hello/{name}
        [HttpGet("{name}")]
        public IActionResult Get(string name)
        {
            return Ok(new { Message = $"Hello, {name}!" });
        }
    }
}
```

**測試 API：**
```bash
# 測試方式 1
https://localhost:5001/api/hello

# 測試方式 2
https://localhost:5001/api/hello/John
```

---

### 3️⃣ 建立 RESTful API（90分鐘）

#### 3.1 RESTful API 設計原則

**HTTP 動詞對應 CRUD 操作：**
| HTTP 方法 | 操作 | 說明 | 範例 |
|----------|------|------|------|
| GET | Read（讀取） | 取得資源 | GET /api/students |
| POST | Create（建立） | 建立新資源 | POST /api/students |
| PUT | Update（更新） | 完整更新資源 | PUT /api/students/1 |
| PATCH | Update（部分更新） | 部分更新資源 | PATCH /api/students/1 |
| DELETE | Delete（刪除） | 刪除資源 | DELETE /api/students/1 |

#### 3.2 建立學生管理 API

**步驟 1：建立學生模型**

```csharp
namespace MyFirstApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }
}
```

**步驟 2：建立 StudentsController**

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // 模擬資料庫（實際應使用資料庫）
        private static List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "張三", Age = 20, Email = "zhang@example.com" },
            new Student { Id = 2, Name = "李四", Age = 22, Email = "li@example.com" }
        };

        // GET: api/students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAll()
        {
            return Ok(_students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public ActionResult<Student> GetById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound(new { Message = "找不到該學生" });
            }
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> Create([FromBody] Student student)
        {
            student.Id = _students.Max(s => s.Id) + 1;
            _students.Add(student);
            
            // 返回 201 Created 並包含 Location Header
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Student student)
        {
            var existingStudent = _students.FirstOrDefault(s => s.Id == id);
            if (existingStudent == null)
            {
                return NotFound(new { Message = "找不到該學生" });
            }

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Email = student.Email;

            return NoContent();  // 204 No Content
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound(new { Message = "找不到該學生" });
            }

            _students.Remove(student);
            return NoContent();
        }
    }
}
```

#### 3.3 路由配置詳解

**1. 屬性路由（Attribute Routing）**

```csharp
[Route("api/[controller]")]  // [controller] 會被替換為 "Students"
public class StudentsController : ControllerBase
{
    [HttpGet]  // 對應 GET api/students
    public IActionResult GetAll() { }

    [HttpGet("{id}")]  // 對應 GET api/students/1
    public IActionResult GetById(int id) { }

    [HttpGet("search")]  // 對應 GET api/students/search
    public IActionResult Search() { }
}
```

**2. 路由約束**

```csharp
[HttpGet("{id:int}")]  // 只接受整數
public IActionResult GetById(int id) { }

[HttpGet("{name:alpha}")]  // 只接受字母
public IActionResult GetByName(string name) { }

[HttpGet("{id:min(1)}")]  // 最小值為 1
public IActionResult GetById(int id) { }
```

#### 3.4 模型驗證（Model Validation）

**使用 Data Annotations：**

```csharp
using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "姓名為必填")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "姓名長度必須在 2-50 字元之間")]
        public string Name { get; set; }

        [Range(1, 150, ErrorMessage = "年齡必須在 1-150 之間")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Email 為必填")]
        [EmailAddress(ErrorMessage = "Email 格式不正確")]
        public string Email { get; set; }
    }
}
```

**在 Controller 中驗證：**

```csharp
[HttpPost]
public ActionResult<Student> Create([FromBody] Student student)
{
    // ModelState.IsValid 會自動驗證 Data Annotations
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);  // 返回 400 及驗證錯誤訊息
    }

    student.Id = _students.Max(s => s.Id) + 1;
    _students.Add(student);
    return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
}
```

**自訂驗證屬性：**

```csharp
using System.ComponentModel.DataAnnotations;

public class AdultAgeAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is int age && age >= 18)
        {
            return ValidationResult.Success;
        }
        return new ValidationResult("年齡必須大於或等於 18 歲");
    }
}

// 使用自訂驗證
public class Student
{
    [AdultAge]
    public int Age { get; set; }
}
```

---

### 4️⃣ 中介軟體（Middleware）（90分鐘）

#### 4.1 Middleware 的概念

Middleware 是組成應用程式請求處理管線的元件。每個元件：
- 選擇是否將請求傳遞給管線中的下一個元件
- 可以在管線中的下一個元件之前或之後執行工作

```csharp
app.Use(async (context, next) =>
{
    // 請求處理前的邏輯
    Console.WriteLine("Before next middleware");
    
    await next();  // 呼叫下一個 Middleware
    
    // 請求處理後的邏輯
    Console.WriteLine("After next middleware");
});
```

#### 4.2 Middleware 執行順序

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

var app = builder.Build();

// 執行順序很重要！
app.UseExceptionHandler("/error");  // 1. 例外處理（最外層）
app.UseHttpsRedirection();          // 2. HTTPS 重定向
app.UseStaticFiles();               // 3. 靜態檔案
app.UseRouting();                   // 4. 路由
app.UseAuthentication();            // 5. 身分驗證
app.UseAuthorization();             // 6. 授權
app.MapControllers();               // 7. 端點映射

app.Run();
```

**重要原則：**
- ⚠️ 例外處理應在最外層
- ⚠️ 身分驗證必須在授權之前
- ⚠️ 路由必須在端點映射之前

#### 4.3 使用內建 Middleware

**1. 日誌記錄 Middleware**

```csharp
// Program.cs
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});
```

**2. 靜態檔案 Middleware**

```csharp
app.UseStaticFiles();  // 提供 wwwroot 目錄下的靜態檔案
```

**3. CORS Middleware**

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

#### 4.4 自訂 Middleware

**方法 1：使用內聯 Middleware**

```csharp
app.Use(async (context, next) =>
{
    var startTime = DateTime.UtcNow;
    
    await next();
    
    var elapsed = DateTime.UtcNow - startTime;
    Console.WriteLine($"Request took {elapsed.TotalMilliseconds}ms");
});
```

**方法 2：建立 Middleware 類別**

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
        var startTime = DateTime.UtcNow;
        var requestPath = context.Request.Path;
        var requestMethod = context.Request.Method;

        _logger.LogInformation($"開始處理請求: {requestMethod} {requestPath}");

        await _next(context);  // 呼叫下一個 Middleware

        var elapsed = DateTime.UtcNow - startTime;
        _logger.LogInformation($"完成請求: {requestMethod} {requestPath} - 耗時 {elapsed.TotalMilliseconds}ms");
    }
}

// 擴展方法讓使用更方便
public static class RequestLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
}
```

**在 Program.cs 中使用：**

```csharp
app.UseRequestLogging();  // 使用自訂 Middleware
```

**實作練習：建立 API Key 驗證 Middleware**

```csharp
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string API_KEY_HEADER = "X-API-Key";
    private const string VALID_API_KEY = "my-secret-api-key-12345";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 檢查是否包含 API Key Header
        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var apiKey))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API Key is missing");
            return;
        }

        // 驗證 API Key
        if (!VALID_API_KEY.Equals(apiKey))
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Invalid API Key");
            return;
        }

        // API Key 有效，繼續處理請求
        await _next(context);
    }
}

// 使用
app.UseMiddleware<ApiKeyMiddleware>();
```

---

## 🌆 下午課程

### 5️⃣ 配置與設定（90分鐘）

#### 5.1 appsettings.json 配置檔案

**appsettings.json：**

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
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MyDb;Trusted_Connection=true"
  },
  "AppSettings": {
    "ApiKey": "your-api-key",
    "MaxItemsPerPage": 50,
    "EnableCache": true
  }
}
```

#### 5.2 讀取配置設定

**方法 1：使用 IConfiguration**

```csharp
[ApiController]
[Route("api/[controller]")]
public class ConfigController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public ConfigController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        var apiKey = _configuration["AppSettings:ApiKey"];
        var maxItems = _configuration.GetValue<int>("AppSettings:MaxItemsPerPage");
        var enableCache = _configuration.GetValue<bool>("AppSettings:EnableCache");

        return Ok(new
        {
            ApiKey = apiKey,
            MaxItems = maxItems,
            EnableCache = enableCache
        });
    }
}
```

**方法 2：使用 Options Pattern（強型別配置）**

```csharp
// 配置類別
public class AppSettings
{
    public string ApiKey { get; set; }
    public int MaxItemsPerPage { get; set; }
    public bool EnableCache { get; set; }
}

// Program.cs 中註冊
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// Controller 中使用
public class ConfigController : ControllerBase
{
    private readonly AppSettings _appSettings;

    public ConfigController(IOptions<AppSettings> options)
    {
        _appSettings = options.Value;
    }

    [HttpGet("settings")]
    public IActionResult GetSettings()
    {
        return Ok(_appSettings);
    }
}
```

#### 5.3 多環境配置

ASP.NET Core 支援多個環境的配置檔案：
- `appsettings.json` - 基礎配置
- `appsettings.Development.json` - 開發環境
- `appsettings.Production.json` - 正式環境
- `appsettings.Staging.json` - 測試環境

**appsettings.Development.json：**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  },
  "AppSettings": {
    "ApiKey": "dev-api-key",
    "EnableCache": false
  }
}
```

**使用環境變數：**

```csharp
public class HomeController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public HomeController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet("env")]
    public IActionResult GetEnvironment()
    {
        return Ok(new
        {
            EnvironmentName = _env.EnvironmentName,
            IsDevelopment = _env.IsDevelopment(),
            IsProduction = _env.IsProduction(),
            IsStaging = _env.IsStaging()
        });
    }
}
```

#### 5.4 日誌記錄（Logging）

**基本使用：**

```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        _logger.LogInformation("取得所有學生列表");
        
        try
        {
            var students = GetStudentsFromDatabase();
            _logger.LogInformation("成功取得 {Count} 筆學生資料", students.Count);
            return Ok(students);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "取得學生列表時發生錯誤");
            return StatusCode(500, "伺服器錯誤");
        }
    }
}
```

**日誌等級：**
- `LogTrace` - 最詳細的訊息，僅用於開發
- `LogDebug` - 除錯資訊
- `LogInformation` - 一般資訊
- `LogWarning` - 警告訊息
- `LogError` - 錯誤訊息
- `LogCritical` - 嚴重錯誤

**配置日誌提供者（appsettings.json）：**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    },
    "Console": {
      "IncludeScopes": true,
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

---

### 6️⃣ 錯誤處理與例外處理（60分鐘）

#### 6.1 全域例外處理

**方法 1：使用 UseExceptionHandler**

```csharp
// Program.cs
app.UseExceptionHandler("/error");

app.MapGet("/error", (HttpContext context) =>
{
    var error = context.Features.Get<IExceptionHandlerFeature>();
    var exception = error?.Error;

    return Results.Problem(
        title: "發生錯誤",
        detail: exception?.Message,
        statusCode: 500
    );
});
```

**方法 2：自訂例外處理 Middleware**

```csharp
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception switch
        {
            ArgumentNullException => 400,
            KeyNotFoundException => 404,
            UnauthorizedAccessException => 401,
            _ => 500
        };

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = exception.Message,
            Detailed = exception.ToString()  // 僅開發環境使用
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}

// Program.cs
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
```

#### 6.2 自訂例外類別

```csharp
// 自訂業務邏輯例外
public class BusinessException : Exception
{
    public int StatusCode { get; set; }

    public BusinessException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}

// 使用範例
public class StudentsController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
        {
            throw new BusinessException("學生 ID 必須大於 0", 400);
        }

        var student = _students.FirstOrDefault(s => s.Id == id);
        if (student == null)
        {
            throw new BusinessException("找不到該學生", 404);
        }

        return Ok(student);
    }
}
```

#### 6.3 模型驗證錯誤處理

```csharp
// Program.cs - 配置自動回應模型驗證錯誤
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
                    Messages = e.Value.Errors.Select(x => x.ErrorMessage).ToArray()
                });

            return new BadRequestObjectResult(new
            {
                Message = "驗證失敗",
                Errors = errors
            });
        };
    });
```

---

### 7️⃣ 安全性基礎（90分鐘）

#### 7.1 CORS（跨來源資源共享）

**配置 CORS 策略：**

```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    // 策略 1：允許所有來源（僅開發使用）
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });

    // 策略 2：限制特定來源
    options.AddPolicy("AllowSpecific", policy =>
    {
        policy.WithOrigins("https://example.com", "https://app.example.com")
              .WithMethods("GET", "POST")
              .WithHeaders("Content-Type", "Authorization");
    });

    // 策略 3：允許憑證
    options.AddPolicy("AllowCredentials", policy =>
    {
        policy.WithOrigins("https://example.com")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();  // 允許 Cookie
    });
});

// 套用 CORS 策略
app.UseCors("AllowAll");  // 全域套用

// 或在 Controller 層級套用
[EnableCors("AllowSpecific")]
public class StudentsController : ControllerBase { }
```

#### 7.2 HTTPS 強制使用

```csharp
// Program.cs
app.UseHttpsRedirection();  // 將 HTTP 請求重定向到 HTTPS

// 配置 HSTS（HTTP Strict Transport Security）
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();  // 告訴瀏覽器只能透過 HTTPS 訪問
}
```

#### 7.3 基本身分驗證與授權

**使用 [Authorize] 屬性：**

```csharp
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
[Authorize]  // 需要身分驗證才能訪問
public class SecureController : ControllerBase
{
    [HttpGet("public")]
    [AllowAnonymous]  // 允許匿名訪問
    public IActionResult PublicEndpoint()
    {
        return Ok("這是公開端點");
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]  // 需要 Admin 角色
    public IActionResult AdminEndpoint()
    {
        return Ok("這是管理員端點");
    }

    [HttpGet("policy")]
    [Authorize(Policy = "MinimumAge18")]  // 使用策略
    public IActionResult PolicyEndpoint()
    {
        return Ok("需要滿足策略要求");
    }
}
```

**配置授權策略：**

```csharp
// Program.cs
builder.Services.AddAuthorization(options =>
{
    // 基於角色的策略
    options.AddPolicy("AdminOnly", policy => 
        policy.RequireRole("Admin"));

    // 基於聲明的策略
    options.AddPolicy("MinimumAge18", policy =>
        policy.RequireClaim("Age", "18", "19", "20"));  // 或使用自訂需求

    // 組合多個要求
    options.AddPolicy("EmployeeOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("EmployeeNumber");
        policy.RequireRole("Employee");
    });
});
```

#### 7.4 防止常見安全威脅

**1. SQL Injection（使用參數化查詢）**
```csharp
// ❌ 錯誤：容易受到 SQL Injection 攻擊
var query = $"SELECT * FROM Students WHERE Name = '{name}'";

// ✅ 正確：使用參數化查詢（EF Core 會自動處理）
var student = context.Students.FirstOrDefault(s => s.Name == name);
```

**2. XSS（跨網站腳本攻擊）**
```csharp
// ASP.NET Core 預設會編碼輸出，防止 XSS
// 在 Razor 中：@Model.Name 會自動編碼
// 在 API 中：返回 JSON 也會自動編碼
```

**3. CSRF（跨網站請求偽造）**
```csharp
// API 通常使用 JWT Token，不需要 CSRF 保護
// 如果使用 Cookie 驗證，需要啟用 CSRF 保護
builder.Services.AddAntiforgery();
```

---

## 🎯 實作練習

### 練習 1：建立完整的 CRUD API

建立一個書籍管理 API，包含以下功能：

**要求：**
1. 建立 `Book` 模型（包含：Id, Title, Author, ISBN, PublishDate）
2. 實作完整的 CRUD 操作
3. 使用模型驗證
4. 實作搜尋功能（依書名或作者）
5. 加入自訂 Middleware 記錄每個請求

**提示程式碼：**

```csharp
public class Book
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; }
    
    [Required]
    public string Author { get; set; }
    
    [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN 必須是 13 位數字")]
    public string ISBN { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime PublishDate { get; set; }
}
```

### 練習 2：實作全域錯誤處理

建立一個完整的錯誤處理機制：
1. 建立自訂例外處理 Middleware
2. 根據不同例外類型返回適當的 HTTP 狀態碼
3. 在開發環境顯示詳細錯誤，正式環境顯示簡化訊息
4. 將所有錯誤記錄到日誌

### 練習 3：配置多環境設定

1. 建立開發、測試、正式三個環境的配置檔
2. 配置不同的資料庫連線字串
3. 建立一個 API 端點顯示目前環境資訊
4. 實作根據環境切換不同的 CORS 策略

---

## 📝 課後測驗

### 選擇題

**1. ASP.NET Core 與傳統 ASP.NET Framework 的主要差異是？**
- A. 只能在 Windows 上運行
- B. 跨平台支援
- C. 不支援 MVC 模式
- D. 效能較差

**2. 下列哪個 HTTP 方法用於更新資源？**
- A. GET
- B. POST
- C. PUT
- D. DELETE

**3. Middleware 的執行順序重要嗎？**
- A. 不重要，可以隨意排列
- B. 重要，必須按照特定順序
- C. 只有前三個重要
- D. 只影響效能不影響功能

**4. [ApiController] 屬性的作用是？**
- A. 標記類別為 API Controller
- B. 自動模型驗證
- C. 自動推斷參數來源
- D. 以上皆是

**5. 如何在 Controller 中注入服務？**
- A. 使用 new 關鍵字
- B. 使用建構函式注入
- C. 使用靜態屬性
- D. 直接呼叫服務

### 實作題

**1. 建立一個產品管理 API**
- 包含 CRUD 操作
- 實作分頁功能
- 加入搜尋與排序

**2. 實作請求限流 Middleware**
- 限制每個 IP 每分鐘最多 60 次請求
- 超過限制返回 429 狀態碼

**3. 配置日誌系統**
- 配置不同等級的日誌
- 將錯誤記錄到檔案
- 在開發環境顯示詳細日誌

---

## 🔑 重點整理

### 今日學習重點

1. **ASP.NET Core 基礎**
   - ✅ 跨平台、高效能、開源
   - ✅ Middleware 管線概念
   - ✅ 依賴注入內建支援

2. **RESTful API 開發**
   - ✅ HTTP 動詞對應 CRUD
   - ✅ 路由配置（屬性路由）
   - ✅ 模型驗證與錯誤處理

3. **Middleware**
   - ✅ 理解 Middleware 執行流程
   - ✅ 使用內建 Middleware
   - ✅ 建立自訂 Middleware

4. **配置與日誌**
   - ✅ 使用 appsettings.json
   - ✅ 多環境配置
   - ✅ Options Pattern
   - ✅ 日誌記錄

5. **安全性**
   - ✅ CORS 配置
   - ✅ HTTPS 強制使用
   - ✅ 身分驗證與授權基礎

### 常見問題

**Q1: 何時使用 IActionResult vs ActionResult<T>？**
- `IActionResult`：不指定返回類型
- `ActionResult<T>`：指定返回類型，支援隱式轉換，提供更好的 Swagger 文件

**Q2: [FromBody] 和 [FromQuery] 的差異？**
- `[FromBody]`：從請求主體（Body）讀取，用於 POST/PUT
- `[FromQuery]`：從 URL 查詢字串讀取，用於 GET

**Q3: 如何決定 Middleware 的順序？**
- 例外處理最外層
- 身分驗證在授權之前
- 路由在端點映射之前

---

## 📚 延伸學習資源

### 官方文件
- [ASP.NET Core 官方文件](https://docs.microsoft.com/aspnet/core)
- [Middleware 深入探討](https://docs.microsoft.com/aspnet/core/fundamentals/middleware)
- [依賴注入](https://docs.microsoft.com/aspnet/core/fundamentals/dependency-injection)

### 推薦閱讀
- 《ASP.NET Core in Action》
- 《Building Web APIs with ASP.NET Core》

### 實用工具
- Postman - API 測試
- Swagger - API 文件
- Visual Studio / VS Code - 開發環境

---

## ✅ 學習檢核清單

完成以下檢核項目，確保掌握 Day 1 的內容：

- [ ] 能夠建立新的 ASP.NET Core Web API 專案
- [ ] 理解 Program.cs 的結構與配置
- [ ] 能夠建立 Controller 並實作 CRUD 操作
- [ ] 了解不同 HTTP 動詞的使用時機
- [ ] 能夠使用 Data Annotations 進行模型驗證
- [ ] 理解 Middleware 的概念與執行順序
- [ ] 能夠建立自訂 Middleware
- [ ] 會使用 IConfiguration 讀取配置
- [ ] 能夠配置不同環境的設定檔
- [ ] 理解日誌記錄的使用方式
- [ ] 能夠實作全域例外處理
- [ ] 了解 CORS 的配置方法
- [ ] 能夠使用 [Authorize] 進行基本授權

**完成度：___ / 13**

---

## 🎯 明日預告：Day 2 - 資料庫整合與進階功能

明天我們將學習：
- 📊 Entity Framework Core 整合
- ⚡ 非同步操作（async/await）
- 📖 Swagger API 文件生成
- 🔐 JWT 身分驗證
- 📁 檔案上傳與下載
- 🧪 單元測試

**準備工作：**
- 安裝 SQL Server 或 SQLite
- 安裝 Postman 測試工具
- 複習今天的內容

---

**祝學習順利！有任何問題歡迎隨時提問。** 💪🚀
