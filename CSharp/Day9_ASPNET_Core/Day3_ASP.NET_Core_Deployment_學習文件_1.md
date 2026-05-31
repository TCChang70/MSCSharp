# Day 3：部署與實戰專案 - 完整學習文件

## 📋 課程目標
- 學會將 ASP.NET Core 應用程式部署到 IIS
- 掌握使用 Docker 容器化應用程式
- 了解效能優化技巧（快取、壓縮）
- 實作安全性最佳實踐（HTTPS、CSP）
- 完成綜合實戰專案：線上課程管理系統

---

## 🌅 上午課程

## 1. 部署 ASP.NET Core 應用程式

### 1.1 部署到 IIS (Internet Information Services)

IIS 是 Windows Server 上最常用的 Web 伺服器。部署 ASP.NET Core 到 IIS 需要安裝 Hosting Bundle。

#### 前置準備

1. **安裝 .NET Core Hosting Bundle**
   - 下載並安裝對應版本的 Hosting Bundle
   - 安裝後需重啟 IIS：`net stop was /y` 然後 `net start w3svc`

2. **發佈應用程式**

```bash
# 發佈到指定資料夾
dotnet publish -c Release -o ./publish
```

#### IIS 設定步驟

1. 開啟 **IIS 管理員**
2. **新增網站**
   - 站台名稱：`MyFirstApi`
   - 實體路徑：指向 `./publish` 資料夾
   - 連接埠：例如 `8080`
3. **設定應用程式集區 (Application Pool)**
   - 點選「應用程式集區」
   - 找到 `MyFirstApi`
   - 點選「基本設定」
   - **.NET CLR 版本**：選擇「**沒有 Managed 程式碼**」（因為 .NET Core 執行在獨立的處理序中）
   - **管線模式**：整合式

#### web.config 配置

發佈時會自動生成 `web.config`，用於配置 ASP.NET Core Module (ANCM)。

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" arguments=".\MyFirstApi.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" hostingModel="inprocess" />
    </system.webServer>
  </location>
</configuration>
```

---

### 1.2 部署到 Docker

Docker 讓應用程式可以在任何支援容器的環境中執行，解決了「在我機器上可以跑」的問題。

#### 建立 Dockerfile

在專案根目錄建立 `Dockerfile`（無副檔名）：

```dockerfile
# 1. 建置階段 (Build Stage)
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# 複製 csproj 並還原依賴
COPY ["MyFirstApi/MyFirstApi.csproj", "MyFirstApi/"]
RUN dotnet restore "MyFirstApi/MyFirstApi.csproj"

# 複製其餘程式碼
COPY . .
WORKDIR "/src/MyFirstApi"

# 建置與發佈
RUN dotnet build "MyFirstApi.csproj" -c Release -o /app/build
RUN dotnet publish "MyFirstApi.csproj" -c Release -o /app/publish

# 2. 執行階段 (Runtime Stage)
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# 從建置階段複製發佈檔案
COPY --from=build /app/publish .

# 設定進入點
ENTRYPOINT ["dotnet", "MyFirstApi.dll"]
```

#### 建立 .dockerignore

```text
bin/
obj/
.git/
.vscode/
*.user
```

#### 建置與執行容器

```bash
# 建置映像檔
docker build -t myfirstapi .

# 執行容器
# -d: 背景執行
# -p: 對應連接埠 (主機:容器)
# --name: 容器名稱
docker run -d -p 5000:80 --name myapi myfirstapi
```

測試：瀏覽 `http://localhost:5000/swagger` (需確保 Swagger 在 Production 環境也有開啟，或設定環境變數)

#### 使用 Docker Compose

建立 `docker-compose.yml` 同時啟動 API 和資料庫：

```yaml
version: '3.4'

services:
  myfirstapi:
    image: myfirstapi
    build:
      context: .
      dockerfile: MyFirstApi/Dockerfile
    ports:
      - "5000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=db;Database=MyFirstApiDb;User=sa;Password=Your_Password123;
    depends_on:
      - db

  db:
    image: mcr.microsoft.com/mssql/server:2019-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=Your_Password123
    ports:
      - "1433:1433"
```

啟動服務：
```bash
docker-compose up -d
```

---

## 2. 效能與安全性優化

### 2.1 效能優化

#### Response Caching (回應快取)

減少伺服器處理請求的次數。

```csharp
// Program.cs
builder.Services.AddResponseCaching();

var app = builder.Build();

app.UseResponseCaching();

// Controller
[HttpGet]
[ResponseCache(Duration = 60)] // 快取 60 秒
public IActionResult GetAll()
{
    return Ok(_repository.GetAll());
}

// 禁止快取
[HttpGet("live")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult GetLive()
{
    return Ok(DateTime.Now);
}
```

#### Response Compression (回應壓縮)

減少傳輸資料量，提升載入速度。

```csharp
// Program.cs
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();

app.UseResponseCompression();
```

---

### 2.2 安全性優化

#### HTTPS 強制導向 (HSTS)

```csharp
// Program.cs
if (!app.Environment.IsDevelopment())
{
    // HTTP Strict Transport Security
    // 告訴瀏覽器在指定時間內只能透過 HTTPS 訪問
    app.UseHsts();
}

app.UseHttpsRedirection();
```

#### Content Security Policy (CSP)

防止 XSS 攻擊，限制資源載入來源。

```csharp
// 透過 Middleware 加入 Header
app.Use(async (context, next) =>
{
    context.Response.Headers.Add(
        "Content-Security-Policy",
        "default-src 'self'; img-src 'self' https://images.example.com; script-src 'self' 'unsafe-inline'"
    );
    await next();
});
```

#### 移除伺服器標頭

避免洩露伺服器資訊。

```csharp
// Program.cs (Kestrel 設定)
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AddServerHeader = false;
});
```

---

## 🌆 下午課程

## 3. 綜合實戰專案：線上課程管理系統

### 3.1 專案架構設計

採用分層架構 (Layered Architecture)：

```
CourseManagementSystem/
├── Controllers/          # API 入口
├── Models/              # 資料模型 (Entities)
├── DTOs/                # 資料傳輸物件
├── Data/                # DbContext
├── Services/            # 業務邏輯
└── Repositories/        # 資料存取 (可選)
```

### 3.2 資料庫模型 (Entities)

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; } // "Admin", "Student"
    public ICollection<Enrollment> Enrollments { get; set; }
}

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Capacity { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; }
}

public class Enrollment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; }
    public DateTime EnrolledAt { get; set; }
}
```

### 3.3 核心功能實作指引

#### 1. 課程管理 (Admin Only)

- **GET /api/courses**: 列出所有課程
- **POST /api/courses**: 新增課程 (需 Admin 權限)
- **PUT /api/courses/{id}**: 修改課程 (需 Admin 權限)
- **DELETE /api/courses/{id}**: 刪除課程 (需 Admin 權限)

```csharp
[Authorize(Roles = "Admin")]
[HttpPost]
public async Task<IActionResult> CreateCourse(CourseCreateDto dto)
{
    var course = _mapper.Map<Course>(dto);
    _context.Courses.Add(course);
    await _context.SaveChangesAsync();
    return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
}
```

#### 2. 學生選課 (Student Only)

- **POST /api/enrollments/{courseId}**: 選修課程
- **GET /api/enrollments/my**: 查詢我的課表

**選課邏輯 (Service Layer):**
1. 檢查課程是否存在
2. 檢查是否已選修過
3. 檢查課程人數是否已滿
4. 建立選課記錄

```csharp
public async Task<bool> EnrollStudentAsync(int userId, int courseId)
{
    var course = await _context.Courses.Include(c => c.Enrollments)
                               .FirstOrDefaultAsync(c => c.Id == courseId);
    
    if (course == null) throw new NotFoundException("Course not found");
    
    if (course.Enrollments.Any(e => e.UserId == userId))
        throw new BusinessException("Already enrolled");
        
    if (course.Enrollments.Count >= course.Capacity)
        throw new BusinessException("Course is full");

    var enrollment = new Enrollment 
    { 
        UserId = userId, 
        CourseId = courseId, 
        EnrolledAt = DateTime.UtcNow 
    };
    
    _context.Enrollments.Add(enrollment);
    await _context.SaveChangesAsync();
    return true;
}
```

#### 3. 報表功能

- **GET /api/reports/courses**: 匯出課程選修狀況 (CSV)

```csharp
[HttpGet("export")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> ExportReport()
{
    var data = await _context.Courses
        .Select(c => $"{c.Title},{c.Enrollments.Count}/{c.Capacity}")
        .ToListAsync();

    var csv = "Course Name,Enrollment Status\n" + string.Join("\n", data);
    var bytes = Encoding.UTF8.GetBytes(csv);

    return File(bytes, "text/csv", "courses_report.csv");
}
```

### 3.4 部署實戰

1. 建立 `Dockerfile`
2. 建立 `docker-compose.yml` (包含 SQL Server)
3. 執行 `docker-compose up --build`
4. 使用 Postman 進行完整流程測試：
   - 註冊 Admin 帳號
   - 登入取得 Token
   - 新增課程
   - 註冊 Student 帳號
   - 選課
   - 匯出報表

---

## 4. 課程總結與 Q&A

### 4.1 知識檢核清單

- [ ] **基礎架構**: 能建立 Web API 專案，理解 Program.cs 與 DI。
- [ ] **API 設計**: 能設計符合 RESTful 風格的 API，並正確使用 HTTP 動詞與狀態碼。
- [ ] **資料庫**: 能使用 EF Core 進行 Code First 開發、遷移與 CRUD 操作。
- [ ] **非同步**: 理解 async/await 並能應用於資料庫操作。
- [ ] **安全性**: 能實作 JWT 身分驗證與角色授權。
- [ ] **部署**: 能將應用程式容器化並透過 Docker 執行。

### 4.2 常見問題 (Q&A)

**Q: 什麼時候該用 DTO (Data Transfer Object)？**
A: 幾乎總是推薦使用。直接回傳 Entity 會暴露資料庫結構，且可能造成循環參考 (Circular Reference) 問題。DTO 讓你能控制 API 的輸入與輸出契約。

**Q: DbContext 的生命週期為什麼是 Scoped？**
A: 因為 DbContext 不是執行緒安全的 (Thread-safe)。Scoped 確保每個 HTTP 請求有一個獨立的 DbContext 實例，請求結束後自動釋放，符合 Web 應用程式的特性。

**Q: Docker 部署時連線字串怎麼處理？**
A: 使用環境變數 (Environment Variables)。在 `docker-compose.yml` 中設定，或在執行 `docker run` 時透過 `-e` 參數傳入，避免將敏感資訊寫死在程式碼或 Dockerfile 中。

---

## 🎓 結語

恭喜您完成 ASP.NET Core 三天密集課程！您現在已經具備開發、測試到部署現代化 Web API 的核心能力。接下來建議您：
1. 深入研究微服務架構 (Microservices)
2. 學習 gRPC 與 SignalR (即時通訊)
3. 探索雲端原生開發 (Azure/AWS)

祝您的開發之路順利！🚀
