# Day 2：資料庫整合與進階功能 - 學習文件

## 📚 課程概述
本文件將引導您學習如何在 ASP.NET Core 中整合資料庫，並實現進階功能，包括非同步操作、API 文件生成、身分驗證與授權，以及檔案上傳與下載。

---

## 📖 目錄
1. [資料庫整合](#1-資料庫整合)
2. [非同步操作](#2-非同步操作)
3. [API 文件生成](#3-api-文件生成)
4. [身分驗證與授權](#4-身分驗證與授權)
5. [檔案上傳與下載](#5-檔案上傳與下載)
6. [單元測試](#6-單元測試)
7. [重點整理](#-重點整理)
8. [練習題](#-練習題)

---

## 1. 資料庫整合

### 📝 說明
Entity Framework Core 是一個物件關聯映射（ORM）框架，用於簡化資料庫操作。

### 💻 配置 DbContext 與連線字串

```csharp
public class SchoolContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=SchoolDB;Trusted_Connection=True;");
    }
}
```

- **安裝 EF Core 套件**：
  ```bash
  dotnet add package Microsoft.EntityFrameworkCore.SqlServer
  dotnet add package Microsoft.EntityFrameworkCore.Tools
  ```

### 💻 基本 CRUD 操作

```csharp
// 新增資料
var student = new Student { Name = "John" };
context.Students.Add(student);
context.SaveChanges();

// 查詢資料
var students = context.Students.ToList();

// 更新資料
var student = context.Students.Find(1);
if (student != null)
{
    student.Name = "Jane";
    context.SaveChanges();
}

// 刪除資料
var student = context.Students.Find(1);
if (student != null)
{
    context.Students.Remove(student);
    context.SaveChanges();
}
```

### 💻 資料遷移（Migration）

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

- **Migration 流程**：
  1. 定義實體類別。
  2. 使用 `dotnet ef migrations add` 生成遷移檔案。
  3. 使用 `dotnet ef database update` 更新資料庫。

---

## 2. 非同步操作

### 📝 說明
非同步操作可以提升應用程式的效能，避免阻塞主執行緒。

### 💻 使用 async/await

```csharp
public async Task<List<Student>> GetStudentsAsync()
{
    using (var context = new SchoolContext())
    {
        return await context.Students.ToListAsync();
    }
}
```

- **優勢**：
  - 提升效能。
  - 改善使用者體驗。

### 💻 非同步資料庫操作

```csharp
var students = await context.Students.ToListAsync();
var student = await context.Students.FindAsync(1);
await context.Students.AddAsync(new Student { Name = "John" });
await context.SaveChangesAsync();
```

---

## 3. API 文件生成

### 📝 說明
使用 Swagger 可以自動生成 API 文件，方便測試與維護。

### 💻 配置 Swagger

- **安裝 Swashbuckle 套件**：
  ```bash
  dotnet add package Swashbuckle.AspNetCore
  ```

- **啟用 Swagger**：
  ```csharp
  builder.Services.AddSwaggerGen();
  app.UseSwagger();
  app.UseSwaggerUI();
  ```

- **自訂 API 文件**：
  ```csharp
  [ApiController]
  [Route("api/[controller]")]
  public class StudentsController : ControllerBase
  {
      /// <summary>
      /// 取得所有學生資料。
      /// </summary>
      [HttpGet]
      public IActionResult GetAll()
      {
          return Ok(new[] { "John", "Jane" });
      }
  }
  ```

---

## 4. 身分驗證與授權

### 📝 說明
JWT（JSON Web Token）是一種常見的身分驗證方式。

### 💻 配置 JWT 驗證

- **安裝 JWT 套件**：
  ```bash
  dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
  ```

- **配置 JWT**：
  ```csharp
  builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
          options.TokenValidationParameters = new TokenValidationParameters
          {
              ValidateIssuer = true,
              ValidateAudience = true,
              ValidateLifetime = true,
              ValidateIssuerSigningKey = true,
              ValidIssuer = "your-issuer",
              ValidAudience = "your-audience",
              IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-secret-key"))
          };
      });
  ```

- **使用授權**：
  ```csharp
  [Authorize]
  [HttpGet("secure-data")]
  public IActionResult GetSecureData()
  {
      return Ok("This is secure data.");
  }
  ```

---

## 5. 檔案上傳與下載

### 📝 說明
ASP.NET Core 提供簡單的方式處理檔案上傳與下載。

### 💻 上傳檔案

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

### 💻 下載檔案

```csharp
[HttpGet("download/{fileName}")]
public IActionResult Download(string fileName)
{
    var filePath = Path.Combine("uploads", fileName);
    return PhysicalFile(filePath, "application/octet-stream");
}
```

---

## 6. 單元測試

### 📝 說明
單元測試用於驗證應用程式的功能是否正確。

### 💻 使用 xUnit 測試 Controller

```csharp
[Fact]
public async Task GetAll_ReturnsOk()
{
    var result = await _controller.GetAll();
    Assert.IsType<OkObjectResult>(result);
}
```

- **配置測試專案**：
  ```bash
  dotnet new xunit -n MyApi.Tests
  ```

- **測試範圍**：
  - Controller 方法。
  - Service 邏輯。

---

## 📋 重點整理

### ✅ 核心概念
1. **資料庫整合**：使用 EF Core 簡化資料操作。
2. **非同步操作**：提升效能，避免阻塞主執行緒。
3. **API 文件生成**：使用 Swagger 自動生成文件。
4. **身分驗證**：使用 JWT 實現安全性。
5. **檔案操作**：實現檔案上傳與下載功能。

### ❌ 常見錯誤
- 忘記執行資料遷移，導致資料庫結構不正確。
- 未正確配置 JWT，導致驗證失敗。
- 忽略檔案大小限制，導致伺服器資源耗盡。

---

## 🎯 練習題

### 📝 練習 1：整合資料庫
建立一個學生管理系統，實現以下功能：
1. 新增學生。
2. 查詢所有學生。
3. 更新學生資料。
4. 刪除學生。

### 📝 練習 2：非同步操作
將 Day 1 的 API 改寫為非同步版本，並測試效能差異。

### 📝 練習 3：配置 JWT 驗證
為學生管理系統新增身分驗證功能，僅允許授權用戶訪問 API。

### 📝 練習 4：檔案操作
新增檔案上傳與下載功能，並測試其正確性。

---

## 📚 延伸學習

### 推薦資源
- [Entity Framework Core 官方文件](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core 身分驗證](https://docs.microsoft.com/aspnet/core/security/authentication/)
- [Swagger 官方文件](https://swagger.io/docs/)

### 下一步學習方向
1. **效能優化**：學習 Response Caching 與壓縮技術。
2. **部署**：將應用程式部署到 Docker 或雲端。
3. **進階測試**：學習整合測試與性能測試。

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 整合資料庫並實現 CRUD 功能。
- ✅ 使用非同步操作提升效能。
- ✅ 配置 API 文件生成。
- ✅ 實現身分驗證與授權。
- ✅ 處理檔案上傳與下載。

繼續加油！💪