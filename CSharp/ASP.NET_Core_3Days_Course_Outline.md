# ASP.NET Core 三天課程學習大綱

## 📚 課程概述
本課程專注於 ASP.NET Core 的基礎與進階應用，從建立 Web API 到整合資料庫與部署，幫助學員掌握現代化 Web 應用程式開發技能。

### 🎯 學習目標
- 理解 ASP.NET Core 的核心概念與架構
- 學會建立 RESTful API
- 掌握資料庫整合與效能優化
- 能夠部署 ASP.NET Core 應用程式

### 📋 適合對象
- 已學習 C# 基礎語法（變數、控制流程、OOP）
- 對 Web 開發有基本認識
- 想學習現代化 Web 應用程式開發

### 💻 開發環境
- Visual Studio 2022 或 VS Code
- .NET 6.0 或更新版本
- SQL Server 或 SQLite
- Postman 或其他 API 測試工具

---

## 📅 Day 1：ASP.NET Core 基礎

### 🌅 上午課程（4小時）

#### 1. ASP.NET Core 簡介（60分鐘）
- **1.1 ASP.NET Core 架構**
  - 什麼是 ASP.NET Core
  - ASP.NET Core 與 .NET Framework 的差異
  - Middleware 與請求處理管線

- **1.2 建立第一個 ASP.NET Core 專案**
  ```bash
  dotnet new webapi -n MyFirstApi
  ```
  - 專案結構介紹
  - 啟動應用程式並測試

- **1.3 Startup 與 Program.cs**
  - 配置服務與中介軟體
  - 依賴注入（Dependency Injection）

#### 2. 建立 RESTful API（90分鐘）
- **2.1 Controller 與路由**
  - 建立 Controller
  - 屬性路由與約定路由

- **2.2 HTTP 動詞與操作**
  ```csharp
  [HttpGet]
  public IActionResult GetAll() { ... }

  [HttpPost]
  public IActionResult Create([FromBody] Model model) { ... }
  ```

- **2.3 模型驗證**
  - Data Annotations
  - 自訂驗證屬性

- **實作練習**：建立簡單的 CRUD API

#### 3. 中介軟體（Middleware）（90分鐘）
- **3.1 Middleware 概念**
  - Middleware 的執行順序
  - 使用內建 Middleware（如 Logging、Authentication）

- **3.2 自訂 Middleware**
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
          // 處理邏輯
          await _next(context);
      }
  }
  ```

- **實作練習**：建立自訂 Middleware

---

### 🌆 下午課程（4小時）

#### 4. 配置與設定（90分鐘）
- **4.1 appsettings.json**
  - 配置檔案結構
  - 使用 IConfiguration 讀取設定

- **4.2 環境變數與多環境配置**
  - 開發、測試、正式環境的配置
  - 使用 `IWebHostEnvironment`

- **4.3 日誌記錄（Logging）**
  - 使用內建 Logging API
  - 配置不同的日誌提供者

- **實作練習**：配置多環境設定與日誌

#### 5. 錯誤處理與例外處理（60分鐘）
- **5.1 錯誤處理 Middleware**
  - 使用 `UseExceptionHandler`
  - 自訂錯誤頁面

- **5.2 全域例外處理**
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

- **實作練習**：實作全域例外處理

#### 6. 安全性基礎（90分鐘）
- **6.1 身分驗證與授權**
  - 使用 `Authorize` 屬性
  - 基本驗證與角色管理

- **6.2 CORS（跨來源資源共享）**
  - 配置 CORS 政策
  - 使用 `AddCors` 與 `UseCors`

- **實作練習**：配置 API 的安全性

---

## 📅 Day 2：資料庫整合與進階功能

### 🌅 上午課程（4小時）

#### 1. 資料庫整合（90分鐘）
- **1.1 使用 Entity Framework Core**
  - 安裝 EF Core 套件
  - 配置 DbContext 與連線字串

- **1.2 基本 CRUD 操作**
  ```csharp
  var student = new Student { Name = "John" };
  context.Students.Add(student);
  context.SaveChanges();
  ```

- **1.3 資料遷移（Migration）**
  ```bash
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```

- **實作練習**：整合資料庫並實作 CRUD

#### 2. 非同步操作（60分鐘）
- **2.1 async/await 基礎**
  - 非同步方法的優勢
  - 使用 `Task` 與 `ValueTask`

- **2.2 非同步資料庫操作**
  ```csharp
  var students = await context.Students.ToListAsync();
  ```

- **實作練習**：改寫 API 為非同步版本

#### 3. API 文件生成（90分鐘）
- **3.1 使用 Swagger**
  - 安裝 Swashbuckle 套件
  - 配置 Swagger UI

- **3.2 自訂 API 文件**
  - 添加註解與描述
  - 配置安全性設定

- **實作練習**：生成並自訂 API 文件

---

### 🌆 下午課程（4小時）

#### 4. 身分驗證與授權（90分鐘）
- **4.1 JWT 驗證**
  - 安裝 JWT 套件
  - 配置 Token 驗證

- **4.2 授權策略**
  - 使用 Policy-Based 授權
  - 自訂授權處理邏輯

- **實作練習**：實作 JWT 驗證與授權

#### 5. 檔案上傳與下載（60分鐘）
- **5.1 上傳檔案**
  ```csharp
  [HttpPost("upload")]
  public async Task<IActionResult> Upload(IFormFile file)
  {
      var filePath = Path.Combine("uploads", file.FileName);
      using (var stream = new FileStream(filePath, FileMode.Create))
      {
          await file.CopyToAsync(stream);
      }
      return Ok();
  }
  ```

- **5.2 下載檔案**
  ```csharp
  [HttpGet("download/{fileName}")]
  public IActionResult Download(string fileName)
  {
      var filePath = Path.Combine("uploads", fileName);
      return PhysicalFile(filePath, "application/octet-stream");
  }
  ```

- **實作練習**：實作檔案上傳與下載功能

#### 6. 單元測試（90分鐘）
- **6.1 測試框架介紹**
  - 使用 xUnit 或 NUnit
  - 配置測試專案

- **6.2 測試 Controller 與 Service**
  ```csharp
  [Fact]
  public async Task GetAll_ReturnsOk()
  {
      var result = await _controller.GetAll();
      Assert.IsType<OkObjectResult>(result);
  }
  ```

- **實作練習**：為 API 撰寫單元測試

---

## 📅 Day 3：部署與實戰專案

### 🌅 上午課程（4小時）

#### 1. 部署 ASP.NET Core 應用程式（90分鐘）
- **1.1 部署到 IIS**
  - 配置 IIS 與應用程式池
  - 發佈專案並部署

- **1.2 部署到 Docker**
  - 建立 Dockerfile
  - 使用 Docker Compose

- **實作練習**：將應用程式部署到 IIS 或 Docker

#### 2. 效能與安全性優化（90分鐘）
- **2.1 效能優化**
  - 使用 Response Caching
  - 啟用壓縮（Compression）

- **2.2 安全性優化**
  - 使用 HTTPS
  - 配置 Content Security Policy（CSP）

- **實作練習**：優化應用程式效能與安全性

---

### 🌆 下午課程（4小時）

#### 3. 綜合實戰專案（180分鐘）
**專案：線上課程管理系統**

專案需求：
1. **課程管理**
   - 新增、修改、刪除課程
   - 查詢課程列表

2. **學生管理**
   - 註冊、登入
   - 查詢個人課程

3. **選課功能**
   - 學生選課
   - 查詢課程選修人數

4. **報表功能**
   - 匯出課程報表（CSV 或 Excel）

技術要求：
- 使用 ASP.NET Core 建立 RESTful API
- 整合 EF Core 與資料庫
- 使用 JWT 實作身分驗證
- 部署到 Docker 或 IIS

#### 4. 課程總結與 Q&A（60分鐘）
- **4.1 知識檢核**
  - 能否建立 RESTful API？
  - 是否掌握資料庫整合？
  - 是否能部署應用程式？

- **4.2 問答與反饋**
  - 解答學員問題
  - 收集課程反饋

---

## 🎓 課程認證
完成以下項目可獲得課程完成證明：
- ✅ 完成所有實作練習
- ✅ 通過每日測驗（80分以上）
- ✅ 完成最終專案
- ✅ 程式碼符合最佳實踐

祝學習順利！💪