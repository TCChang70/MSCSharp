# Day 3：部署與實戰專案教學文件

## 📚 課程概述
Day 3 聚焦在將 ASP.NET Core 應用程式推向實務：部署到不同環境、最佳化效能與安全性、並整合前兩日的知識完成完整專案。本文件作為授課講義，涵蓋操作步驟、指令、設定與檢核表。

### 🎯 學習目標
- 建立可部署的 ASP.NET Core 發行版本
- 將應用程式部署至 IIS 與 Docker 容器
- 了解效能與安全性最佳化技巧
- 完成線上課程管理系統實戰專案

---

## 🌅 上午課程（4 小時）

### 1️⃣ 部署 ASP.NET Core 應用程式（90 分鐘）

#### 1.1 發佈與部署到 IIS

1. **準備環境**
   - 安裝 IIS、.NET Hosting Bundle（含 ASP.NET Core Module）
   - 啟用必須的 Windows 功能：`Web Server (IIS)`, `IIS Management Console`, `ASP.NET`, `WebSockets`
2. **建立 IIS 網站**
   - 建立資料夾：`C:\inetpub\MyCourseApi`
   - 在 IIS Manager 中新增網站，設定：
     - Site name：`MyCourseApi`
     - Physical path：`C:\inetpub\MyCourseApi`
     - Binding：`http`, IP `All Unassigned`, Port `8080`
3. **產出發行檔**
   ```bash
   dotnet publish src/CourseApi/CourseApi.csproj -c Release -o ./publish
   ```
4. **部署步驟**
   - 將 `./publish` 內容複製到 `C:\inetpub\MyCourseApi`
   - 設定 Application Pool：
     - .NET CLR：`No Managed Code`
     - Managed pipeline：`Integrated`
     - Identity：`ApplicationPoolIdentity`
   - 確認 `web.config` 自動生成，並包含 `aspNetCore` 節點
5. **驗證**
   - 在瀏覽器輸入 `http://localhost:8080/swagger`
   - 使用 `appsettings.Production.json` 控制實際連線字串與設定

#### 1.2 部署到 Docker

1. **建立 Dockerfile**
   ```dockerfile
   FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
   WORKDIR /app
   EXPOSE 8080
   ENV ASPNETCORE_URLS=http://+:8080

   FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
   WORKDIR /src
   COPY ["CourseApi/CourseApi.csproj", "CourseApi/"]
   RUN dotnet restore "CourseApi/CourseApi.csproj"
   COPY . .
   WORKDIR "/src/CourseApi"
   RUN dotnet publish "CourseApi.csproj" -c Release -o /app/publish

   FROM base AS final
   WORKDIR /app
   COPY --from=build /app/publish .
   ENTRYPOINT ["dotnet", "CourseApi.dll"]
   ```

2. **建置與執行**
   ```bash
   docker build -t course-api:1.0 .
   docker run -d -p 8080:8080 --name course-api course-api:1.0
   ```

3. **Docker Compose（含資料庫）**
   ```yaml
   version: "3.9"
   services:
     api:
       image: course-api:1.0
       build:
         context: .
         dockerfile: CourseApi/Dockerfile
       ports:
         - "8080:8080"
       depends_on:
         - db
       environment:
         - ASPNETCORE_ENVIRONMENT=Production
         - ConnectionStrings__DefaultConnection=Server=db;Database=CourseDb;User=sa;Password=Pass@word1;
     db:
       image: mcr.microsoft.com/mssql/server:2022-latest
       environment:
         - ACCEPT_EULA=Y
         - SA_PASSWORD=Pass@word1
       ports:
         - "1433:1433"
   ```

4. **容器最佳實踐**
   - 使用 `ASPNETCORE_URLS` 指定連接埠
   - 將機密使用 Docker Secret 或環境變數管理
   - 使用健康檢查（`HEALTHCHECK` 指令或 Compose `healthcheck`）

#### 1.3 部署檢核清單
- [ ] 是否使用 Release 組態
- [ ] 是否設置正確的連線字串
- [ ] 是否啟用 HTTPS（IIS 以憑證設定 / Docker 以反向代理）
- [ ] 是否設定 `ASPNETCORE_ENVIRONMENT=Production`
- [ ] 是否完成 `dotnet ef database update`
- [ ] 是否清除測試資料與假資料

---

### 2️⃣ 效能與安全性優化（90 分鐘）

#### 2.1 效能優化

1. **Response Caching**
   ```csharp
   builder.Services.AddResponseCaching();

   app.UseResponseCaching();

   [HttpGet]
   [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
   public IActionResult GetCourses()
   {
       return Ok(_courseService.GetAll());
   }
   ```

2. **Response Compression**
   ```csharp
   builder.Services.AddResponseCompression(options =>
   {
       options.EnableForHttps = true;
       options.Providers.Add<GzipCompressionProvider>();
   });
   builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);

   app.UseResponseCompression();
   ```

3. **資料庫最佳化**
   - 使用 `.AsNoTracking()` 在只讀查詢
   - 加入必要索引 (`modelBuilder.Entity<Course>().HasIndex(c => c.Name);`)
   - 使用分頁 `Skip/Take`

4. **記憶體快取**
   ```csharp
   builder.Services.AddMemoryCache();

   public class CourseService
   {
       private readonly IMemoryCache _cache;
       public Task<IEnumerable<Course>> GetCachedCourses()
       {
           return _cache.GetOrCreateAsync("courses", entry =>
           {
               entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
               return _context.Courses.ToListAsync();
           });
       }
   }
   ```

#### 2.2 安全性優化

1. **強制 HTTPS**
   ```csharp
   app.UseHsts();
   app.UseHttpsRedirection();
   ```

2. **Content Security Policy（CSP）**
   ```csharp
   app.Use(async (context, next) =>
   {
       context.Response.Headers.Add("Content-Security-Policy",
           "default-src 'self'; img-src 'self' data:; script-src 'self'; style-src 'self'");
       await next();
   });
   ```

3. **HTTP Headers 加固**
   ```csharp
   app.Use(async (context, next) =>
   {
       context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
       context.Response.Headers.Add("X-Frame-Options", "DENY");
       context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
       await next();
   });
   ```

4. **Rate Limiting（.NET 7+）**
   ```csharp
   builder.Services.AddRateLimiter(options =>
   {
       options.AddFixedWindowLimiter("fixed", limiterOptions =>
       {
           limiterOptions.PermitLimit = 100;
           limiterOptions.Window = TimeSpan.FromMinutes(1);
           limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
           limiterOptions.QueueLimit = 20;
       });
   });

   app.UseRateLimiter();
   ```

5. **機密管理**
   - 使用 Azure Key Vault 或 AWS Secrets Manager
   - 開發階段使用 `dotnet user-secrets`
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=..."
   ```

---

## 🌆 下午課程（4 小時）

### 3️⃣ 綜合實戰專案：線上課程管理系統（180 分鐘）

#### 3.1 專案場景
- 使用者角色：學生（Student）、講師（Instructor）、管理員（Admin）
- 功能模組：課程管理、學生管理、選課、報表匯出

#### 3.2 系統架構
```
Client (React/Vue) → REST API (ASP.NET Core)
                           ↓
                 EF Core + SQL Server
                           ↓
                       File Storage (Azure Blob 或本地)
```

#### 3.3 推薦資料表
| Table | 主要欄位 |
|-------|---------|
| Students | Id, Name, Email, PasswordHash, Role |
| Courses | Id, Title, Description, Credits, InstructorId |
| Enrollments | Id, StudentId, CourseId, EnrolledAt, Status |
| CourseMaterials | Id, CourseId, FileName, FileUrl |

#### 3.4 核心 API 列表
| 模組 | API | 說明 |
|------|-----|------|
| 課程 | `GET /api/courses` | 查課程列表（分頁、搜尋） |
| 課程 | `POST /api/courses` | 建立課程（限 Admin/Instructor） |
| 選課 | `POST /api/enrollments` | 學生選課 |
| 報表 | `GET /api/reports/courses/export` | 匯出 CSV/Excel |
| 授權 | `POST /api/auth/login` | JWT 登入 |
| 檔案 | `POST /api/courses/{id}/materials` | 檔案上傳 |

#### 3.5 實作任務
1. **課程模組**
   - 建立 `CoursesController`
   - 支援查詢、建立、更新、刪除、分頁、條件搜尋
2. **選課模組**
   - 學生可選課、退選
   - 驗證重複選課、課程人數上限
3. **報表模組**
   - 匯出課程列表為 CSV
   - 匯出學生選課統計為 Excel（EPPlus）
4. **部署**
   - 使用 Docker Compose 部署 API + SQL Server
   - 推送映像檔至 Azure Container Registry（選修）

#### 3.6 實作檢核
- [ ] API 擁有 Swagger 文件與測試例子
- [ ] 所有 CRUD 皆有輸入驗證與例外處理
- [ ] JWT 驗證與角色授權已實作
- [ ] 具備單元測試（至少 5 個案例）
- [ ] 完成 Docker 映像檔建置與啟動
- [ ] 完成效能與安全性基本設定

---

### 4️⃣ 課程總結與 Q&A（60 分鐘）

1. **知識檢核**
   - 能否使用 CLI 發佈並部署應用程式？
   - 是否可以解釋 ASP.NET Core 在 IIS 與 Docker 中的差異？
   - 是否了解 Cache、Compression、CSP 的設定方式？
   - 是否能獨立完成線上課程管理系統？

2. **學員反饋與延伸**
   - 分享部署遇到的問題
   - 討論實務情境：CI/CD、雲端服務（Azure App Service、AKS）
   - 布置延伸作業：
     - 將報表改為 PDF
     - 加入背景工作（Hangfire）
     - 使用 Azure Storage 儲存檔案

---

## 🧪 實作練習總結
| 練習 | 目標 |
|------|------|
| 發佈與部署 | 完成 IIS 與 Docker 雙重部署 |
| 效能優化 | 實際套用 Response Caching 與 Compression |
| 安全性加固 | 加上 CSP、Header、防爆力測試設定 |
| 實戰專案 | 完成需求、測試與部署流程 |

---

## 🎓 收穫檢核清單
- ✅ 知道如何產出 Release 發行包
- ✅ 能部署到 IIS、Docker
- ✅ 能套用常見效能、安全性最佳實踐
- ✅ 完成線上課程管理系統全流程

---

## 📚 延伸資源
1. [Host ASP.NET Core on Windows with IIS](https://learn.microsoft.com/aspnet/core/host-and-deploy/iis/)
2. [Dockerizing .NET Applications](https://learn.microsoft.com/dotnet/core/docker/)
3. [ASP.NET Core Performance Best Practices](https://learn.microsoft.com/aspnet/core/performance/)
4. [Security and Identity in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/)
5. [Implementing CI/CD with GitHub Actions and Azure](https://learn.microsoft.com/azure/devops/pipelines/ecosystems/dotnet-core)

祝部署順利，專案成功！🚀