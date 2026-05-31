# Day 2：資料庫整合與進階功能 - 完整學習文件

## 📚 學習目標
- 熟悉 Entity Framework Core 的安裝與設定
- 能夠使用 DbContext 與模型進行 CRUD（同步與非同步）
- 了解資料遷移（Migrations）與資料庫初始化流程
- 學會為 API 產生與自訂 Swagger 文件
- 能夠實作 JWT 驗證與授權
- 實作檔案上傳/下載與單元測試（xUnit）

---

## 🔧 事前準備
- .NET 6 或更新版本
- Visual Studio 2022 / VS Code
- SQL Server / SQLite 或其他支援的 DB
- 安裝下列 NuGet 套件（示範使用 SQL Server）：
  - Microsoft.EntityFrameworkCore
  - Microsoft.EntityFrameworkCore.SqlServer
  - Microsoft.EntityFrameworkCore.Tools
  - Microsoft.EntityFrameworkCore.InMemory（測試用）
  - Swashbuckle.AspNetCore（Swagger）
  - Microsoft.AspNetCore.Authentication.JwtBearer
  - xunit / Moq（測試）

---

## 1️⃣ Entity Framework Core 基礎（90分鐘）

### 1.1 安裝套件

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 1.2 建立模型（Entity）

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
}
```

### 1.3 建立 DbContext

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasKey(s => s.Id);
        base.OnModelCreating(modelBuilder);
    }
}
```

### 1.4 註冊 DbContext（Program.cs）

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
);
```

### 1.5 資料遷移（Migrations）

```bash
# 新增 migration
dotnet ef migrations add InitialCreate

# 更新資料庫
dotnet ef database update
```

> 提示：若使用 SQLite 或 InMemory，調整 `UseSqlServer` 為 `UseSqlite` 或 `UseInMemoryDatabase`。

---

## 2️⃣ CRUD 與非同步操作（60分鐘）

### 2.1 非同步服務層範例

```csharp
public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(int id);
}

public class StudentService : IStudentService
{
    private readonly AppDbContext _db;
    public StudentService(AppDbContext db) { _db = db; }

    public async Task<List<Student>> GetAllAsync() =>
        await _db.Students.AsNoTracking().ToListAsync();

    public async Task<Student> GetByIdAsync(int id) =>
        await _db.Students.FindAsync(id);

    public async Task<Student> CreateAsync(Student student)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return student;
    }

    public async Task UpdateAsync(Student student)
    {
        _db.Students.Update(student);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _db.Students.FindAsync(id);
        if (entity == null) return;
        _db.Students.Remove(entity);
        await _db.SaveChangesAsync();
    }
}
```

### 2.2 Controller 範例

```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) { _service = service; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await _service.GetByIdAsync(id);
        if (s == null) return NotFound();
        return Ok(s);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Student student)
    {
        var created = await _service.CreateAsync(student);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Student student)
    {
        if (id != student.Id) return BadRequest();
        await _service.UpdateAsync(student);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
```

---

## 3️⃣ 查詢、分頁、排序與過濾（60分鐘）

### 3.1 分頁範例

```csharp
public async Task<PaginatedResult<T>> GetPagedAsync<T>(IQueryable<T> query, int page, int pageSize)
{
    var total = await query.CountAsync();
    var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    return new PaginatedResult<T> { Total = total, Items = items };
}
```

### 3.2 搜尋與排序（例子）

```csharp
var query = _db.Students.AsQueryable();
if (!string.IsNullOrEmpty(name)) query = query.Where(s => s.Name.Contains(name));
query = sortBy == "age" ? query.OrderBy(s => s.Age) : query.OrderBy(s => s.Name);
```

---

## 4️⃣ 交易（Transactions）與並發控制（Concurrency）

### 4.1 使用 TransactionScope（或 DbContext Transaction）

```csharp
using var transaction = await _db.Database.BeginTransactionAsync();
try
{
    // 多個資料庫操作
    await _db.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### 4.2 樂觀並發控制（RowVersion）

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; }
}

// 更新時處理 DbUpdateConcurrencyException
```

---

## 5️⃣ 效能調校要點
- 使用 `AsNoTracking()` 查詢只讀資料
- 使用合適的 Index（資料庫層）
- 批次更新/插入以減少往返次數
- 避免 N+1 問題，使用 `Include()` 或投影
- 使用資料庫連線池（由 Provider 處理）

---

## 6️⃣ API 文件（Swagger）（90分鐘）

### 6.1 安裝與啟用

```bash
dotnet add package Swashbuckle.AspNetCore
```

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    // 若使用 JWT，加入 SecurityDefinition
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "輸入 'Bearer {token}'",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            new string[] { }
        }
    });
});

app.UseSwagger();
app.UseSwaggerUI();
```

---

## 7️⃣ JWT 身分驗證（90分鐘）

### 7.1 安裝套件

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

### 7.2 Program.cs 設定

```csharp
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

app.UseAuthentication();
app.UseAuthorization();
```

### 7.3 產生 Token 範例

```csharp
var claims = new[] { new Claim(ClaimTypes.Name, user.UserName), new Claim(ClaimTypes.Role, "Admin") };
var token = new JwtSecurityToken(
    issuer: _config["Jwt:Issuer"],
    audience: _config["Jwt:Audience"],
    claims: claims,
    expires: DateTime.UtcNow.AddHours(2),
    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
);
var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
```

---

## 8️⃣ 檔案上傳與下載（60分鐘）

### 8.1 上傳檔案（IFormFile）

```csharp
[HttpPost("upload")]
public async Task<IActionResult> Upload(IFormFile file)
{
    if (file == null || file.Length == 0) return BadRequest("無檔案");

    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

    var filePath = Path.Combine(uploads, file.FileName);
    using var stream = new FileStream(filePath, FileMode.Create);
    await file.CopyToAsync(stream);

    return Ok(new { file.FileName, file.Length });
}
```

### 8.2 下載檔案

```csharp
[HttpGet("download/{fileName}")]
public IActionResult Download(string fileName)
{
    var uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
    var filePath = Path.Combine(uploads, fileName);
    if (!System.IO.File.Exists(filePath)) return NotFound();
    var contentType = "application/octet-stream";
    return PhysicalFile(filePath, contentType, fileName);
}
```

---

## 9️⃣ 單元測試（90分鐘）

### 9.1 使用 EF Core InMemory 測試 Service

```csharp
public class StudentServiceTests
{
    private AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_AddsEntity()
    {
        using var db = CreateInMemoryDb();
        var service = new StudentService(db);
        var student = new Student { Name = "Test", Age = 20 };

        var created = await service.CreateAsync(student);

        Assert.NotNull(created);
        Assert.True(created.Id > 0);
    }
}
```

### 9.2 測試 Controller（Mock Service）

```csharp
[Fact]
public async Task GetAll_ReturnsOk()
{
    var mockService = new Mock<IStudentService>();
    mockService.Setup(s => s.GetAllAsync()).ReturnsAsync(new List<Student>());
    var controller = new StudentsController(mockService.Object);

    var result = await controller.GetAll();

    Assert.IsType<OkObjectResult>(result);
}
```

### 9.3 整合測試（TestServer）
- 使用 `Microsoft.AspNetCore.Mvc.Testing` 建立 WebApplicationFactory
- 可在真實管線中測試端點與中介軟體

---

## 🔁 實作練習

1. 使用 EF Core 建立一個 `Course` 與 `Student` 關聯模型，並實作 CRUD API。
2. 為 `Course` API 實作分頁、搜尋與排序功能。
3. 實作註冊/登入 API（含 JWT），並保護 `Course` 的新增/修改/刪除端點需有授權。
4. 建立上傳封面圖的功能，並在 `Course` 返回封面檔案的下載連結。
5. 為 Service 撰寫單元測試（至少 5 個測試案例）。

---

## ✅ 檢核清單
- [ ] 能夠建立並註冊 `DbContext`
- [ ] 執行 `dotnet ef migrations` 並更新資料庫
- [ ] 實作非同步 CRUD 並使用 `AsNoTracking()` 優化查詢
- [ ] 實作分頁、排序與搜尋
- [ ] 使用 Transaction 進行原子性操作
- [ ] 配置並啟用 Swagger（包含 JWT Security）
- [ ] 實作 JWT 身分驗證並保護 API
- [ ] 實作檔案上傳/下載
- [ ] 撰寫單元測試（Service + Controller）

---

## 🔗 延伸資源
- EF Core docs: https://docs.microsoft.com/ef/core
- EF Core Migrations: https://docs.microsoft.com/ef/core/managing-schemas/migrations
- ASP.NET Core 官方文件: https://docs.microsoft.com/aspnet/core
- JWT in ASP.NET Core: https://docs.microsoft.com/aspnet/core/security/authentication/jwt
- Swashbuckle / Swagger: https://github.com/domaindrivendev/Swashbuckle.AspNetCore

---

**完成 Day 2：資料庫整合與進階功能的學習文件，若要我把檔案加入 Day9_ASPNET_Core README、或生成範例專案範本，請告訴我。**
