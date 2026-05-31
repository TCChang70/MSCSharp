# Day 1：ASP.NET Core 基礎 - 學習文件

## 📚 課程概述
本文件將引導您學習 ASP.NET Core 的基礎知識，從架構介紹到建立第一個 RESTful API，並深入了解中介軟體、配置與安全性基礎。

---

## 📖 目錄
1. [ASP.NET Core 簡介](#1-aspnet-core-簡介)
2. [建立 RESTful API](#2-建立-restful-api)
3. [中介軟體（Middleware）](#3-中介軟體middleware)
4. [配置與設定](#4-配置與設定)
5. [錯誤處理與例外處理](#5-錯誤處理與例外處理)
6. [安全性基礎](#6-安全性基礎)
7. [重點整理](#-重點整理)
8. [練習題](#-練習題)

---

## 1. ASP.NET Core 簡介

### 📝 說明
ASP.NET Core 是一個跨平台的開源框架，用於構建現代化的雲端應用程式。

### 💻 ASP.NET Core 架構
- **跨平台支持**：可在 Windows、Linux 和 macOS 上運行。
- **模組化設計**：基於中介軟體（Middleware）的請求處理管線。
- **高效能**：比 ASP.NET Framework 更快。

### 💻 建立第一個 ASP.NET Core 專案

```bash
dotnet new webapi -n MyFirstApi
```

- **專案結構介紹**：
  - `Controllers/`：存放 API 控制器。
  - `Program.cs`：應用程式的入口點。
  - `appsettings.json`：應用程式配置檔案。

- **啟動應用程式**：
  ```bash
  dotnet run
  ```

- **測試 API**：使用 Postman 或瀏覽器測試預設的 WeatherForecast API。

---

## 2. 建立 RESTful API

### 📝 說明
RESTful API 是基於 HTTP 協議的應用程式介面，遵循 REST 架構風格。

### 💻 建立 Controller 與路由

```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(new[] { "John", "Jane" });
    }

    [HttpPost]
    public IActionResult Create([FromBody] string name)
    {
        return Created("/api/students/1", new { Id = 1, Name = name });
    }
}
```

### 💻 模型驗證

```csharp
public class Student
{
    [Required(ErrorMessage = "姓名為必填")]
    [MaxLength(50)]
    public string Name { get; set; }

    [Range(1, 150, ErrorMessage = "年齡必須在 1-150 之間")]
    public int Age { get; set; }
}
```

- **Data Annotations**：用於定義模型的驗證規則。
- **自訂驗證屬性**：可根據需求擴展驗證邏輯。

---

## 3. 中介軟體（Middleware）

### 📝 說明
中介軟體是 ASP.NET Core 的核心組件，用於處理 HTTP 請求和回應。

### 💻 使用內建 Middleware

- **Logging**：記錄請求和回應。
- **Authentication**：處理身分驗證。

### 💻 自訂 Middleware

```csharp
public class CustomMiddleware
{
    private readonly RequestDelegate _next;

    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("處理請求");
        await _next(context);
        Console.WriteLine("處理回應");
    }
}

// 在 Program.cs 中註冊
app.UseMiddleware<CustomMiddleware>();
```

---

## 4. 配置與設定

### 📝 說明
ASP.NET Core 提供靈活的配置系統，支持多種來源（如 JSON、環境變數）。

### 💻 使用 appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MyDB;Trusted_Connection=True;"
  }
}
```

- **讀取配置**：
  ```csharp
  var connectionString = Configuration["ConnectionStrings:DefaultConnection"];
  ```

### 💻 配置多環境支持

- **使用環境變數**：
  ```bash
  ASPNETCORE_ENVIRONMENT=Development
  ```

- **讀取當前環境**：
  ```csharp
  var env = builder.Environment.EnvironmentName;
  ```

---

## 5. 錯誤處理與例外處理

### 📝 說明
ASP.NET Core 提供多種方式處理應用程式中的錯誤。

### 💻 使用 Exception Handler Middleware

```csharp
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An error occurred.");
    });
});
```

### 💻 自訂錯誤頁面

- **開發環境**：顯示詳細錯誤資訊。
- **正式環境**：顯示友好的錯誤頁面。

---

## 6. 安全性基礎

### 📝 說明
安全性是 Web 應用程式開發中的重要考量。

### 💻 配置身分驗證與授權

- **使用 Authorize 屬性**：
  ```csharp
  [Authorize]
  public IActionResult SecureEndpoint()
  {
      return Ok("Secure Data");
  }
  ```

### 💻 配置 CORS

```csharp
app.UseCors(policy =>
    policy.WithOrigins("https://example.com")
          .AllowAnyMethod()
          .AllowAnyHeader());
```

---

## 📋 重點整理

### ✅ 核心概念
1. **ASP.NET Core 架構**：跨平台、高效能、模組化。
2. **RESTful API**：基於 HTTP 協議的應用程式介面。
3. **中介軟體**：處理請求與回應的核心組件。
4. **配置系統**：支持多種來源與多環境配置。
5. **安全性**：身分驗證、授權與 CORS。

### ❌ 常見錯誤
- 忘記註冊 Middleware。
- 未正確配置路由，導致 API 無法訪問。
- 忽略模型驗證，導致資料不完整。

---

## 🎯 練習題

### 📝 練習 1：建立第一個 API
建立一個簡單的學生管理 API，實現以下功能：
1. 查詢所有學生
2. 新增學生
3. 刪除學生

### 📝 練習 2：自訂 Middleware
建立一個自訂 Middleware，記錄每個請求的處理時間。

### 📝 練習 3：配置多環境
為開發和正式環境配置不同的資料庫連線字串，並在應用程式中讀取。

---

## 📚 延伸學習

### 推薦資源
- [ASP.NET Core 官方文件](https://docs.microsoft.com/aspnet/core/)
- [RESTful API 設計指南](https://restfulapi.net/)

### 下一步學習方向
1. **資料庫整合**：學習使用 Entity Framework Core。
2. **身分驗證**：深入了解 JWT 與 OAuth。
3. **部署**：將應用程式部署到雲端或 Docker。

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 理解 ASP.NET Core 的架構與核心概念。
- ✅ 建立簡單的 RESTful API。
- ✅ 使用中介軟體處理請求與回應。
- ✅ 配置多環境設定。
- ✅ 配置基本的安全性策略。

繼續加油！💪