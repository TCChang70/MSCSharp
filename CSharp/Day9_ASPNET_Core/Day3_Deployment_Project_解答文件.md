# Day 3：部署與實戰專案解答文件
此文件提供 Day 3 練習題與專案的參考解答、設定範例與驗證方法，協助講師講解與學員自我檢查。

---

## 1️⃣ 發佈與部署練習解答

### 1.1 CLI 發佈指令與產物
```bash
# 以 Release 組態產生自包含發行包（含 Windows x64 Runtime）
dotnet publish src/CourseApi/CourseApi.csproj \
    -c Release \
    -r win-x64 \
    --self-contained true \
    /p:PublishSingleFile=true \
    /p:IncludeAllContentForSelfExtract=true \
    -o ./publish/win-x64
```
檢查點：
- `/publish/win-x64` 內包含 `CourseApi.exe`、`appsettings.*`、`web.config`
- `appsettings.Production.json` 已設定真實 DB 連線字串
- 若使用 EF Core，需在部署機執行 `dotnet ef database update --environment Production`

### 1.2 IIS 部署檢核結果
| 項目 | 期望結果 | 驗證方式 |
|------|----------|---------|
| Application Pool | .NET CLR = No Managed Code | IIS Manager → Application Pools |
| 目錄權限 | `IIS_IUSRS` 擁有讀取/執行 | 資料夾屬性 → Security |
| URL Rewrite（選項） | HTTP → HTTPS 重導 | 瀏覽器輸入 `http://site` → 自動轉 `https://` |
| 常見錯誤 | 500.19：web.config 設定錯誤 | 檢視 Event Viewer → Windows Logs → Application |

### 1.3 Docker 部署結果
```bash
# 建置與執行
$ docker build -t course-api:1.0 .
$ docker run -d -p 8080:8080 --name course-api course-api:1.0
$ curl http://localhost:8080/healthz
{"status":"Healthy"}
```
**容器驗證腳本：**
```bash
# 進入容器檢查
$ docker exec -it course-api /bin/bash
root@container:/app# ls
CourseApi.dll  appsettings.json  ...
root@container:/app# env | grep ASPNETCORE
ASPNETCORE_URLS=http://+:8080
```

### 1.4 Docker Compose 與資料庫
```yaml
services:
  api:
    image: course-api:1.0
    depends_on:
      db:
        condition: service_healthy
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/healthz"]
      interval: 30s
      timeout: 5s
      retries: 3
  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    healthcheck:
      test: ["CMD", "/opt/mssql-tools/bin/sqlcmd", "-S", "localhost", "-U", "sa", "-P", "Pass@word1", "-Q", "SELECT 1"]
      interval: 10s
      timeout: 5s
      retries: 10
```

---

## 2️⃣ 效能與安全性練習解答

### 2.1 Response Caching 驗證
1. 啟用後使用 `curl` 測試：
   ```bash
   curl -I https://localhost:5001/api/courses
   # 觀察 Response Headers：Cache-Control、Age
   ```
2. 使用瀏覽器或 Postman 連續請求，第二次應以快取回應，`Age` 會遞增。

### 2.2 Response Compression 驗證
```bash
curl -H "Accept-Encoding: gzip" -I https://localhost:5001/api/courses
# 預期 Response Header 出現：Content-Encoding: gzip
```

### 2.3 CSP 與 HTTP Header 測試
- 可用瀏覽器 DevTools → Network → Headers 檢查 CSP、X-Content-Type-Options、X-Frame-Options 是否存在
- 若 CSP 設定錯誤，瀏覽器 Console 會出現拒絕訊息，可作為教學案例

### 2.4 Rate Limiting 驗證腳本
```bash
for i in {1..120}
do
  curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5000/api/ping
done
```
- 前 100 次應回 200，之後回 429（Too Many Requests）

---

## 3️⃣ 綜合實戰專案參考解答

### 3.1 專案資料庫 Migration
```bash
dotnet ef migrations add InitialCreate -s CourseApi -p CourseApi.Infrastructure
dotnet ef database update -s CourseApi -p CourseApi.Infrastructure
```

### 3.2 核心資料模型（簡化）
```csharp
public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Credits { get; set; }
    public int Capacity { get; set; }
    public int InstructorId { get; set; }
    public Instructor Instructor { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; }
}

public class Enrollment
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int StudentId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public EnrollmentStatus Status { get; set; }
}
```

### 3.3 範例 API 實作
```csharp
[Authorize(Roles = "Admin,Instructor")]
[HttpPost]
public async Task<IActionResult> CreateCourse(CreateCourseDto dto)
{
    if (await _context.Courses.AnyAsync(c => c.Title == dto.Title))
    {
        return Conflict(new { message = "課程名稱重複" });
    }

    var course = _mapper.Map<Course>(dto);
    course.CreatedBy = User.GetUserId();

    _context.Courses.Add(course);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
}
```

### 3.4 CSV 報表輸出
```csharp
[HttpGet("courses/export")]
public async Task<IActionResult> ExportCourses()
{
    var courses = await _context.Courses
        .Include(c => c.Instructor)
        .ToListAsync();

    var csv = new StringBuilder();
    csv.AppendLine("CourseId,Title,Instructor,Credits,EnrollmentCount");

    foreach (var course in courses)
    {
        csv.AppendLine($"{course.Id},{course.Title},{course.Instructor.Name},{course.Credits},{course.Enrollments.Count}");
    }

    var bytes = Encoding.UTF8.GetBytes(csv.ToString());
    return File(bytes, "text/csv", "courses.csv");
}
```

### 3.5 Docker 部署組合（API + Worker）
```yaml
services:
  api:
    image: course-api:1.0
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=db;Database=CourseDb;User=sa;Password=Pass@word1;
    depends_on:
      - db
  worker:
    image: course-api:1.0
    command: ["dotnet", "CourseApi.Worker.dll"]
    depends_on:
      - db
  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
```

### 3.6 單元測試範例
```csharp
[Fact]
public async Task EnrollCourse_Throws_WhenCourseFull()
{
    // Arrange
    var course = new Course { Capacity = 1 };
    course.Enrollments.Add(new Enrollment { StudentId = 99 });

    var context = DbContextFactory.Create();
    context.Courses.Add(course);
    await context.SaveChangesAsync();

    var service = new EnrollmentService(context);

    // Act
    Func<Task> act = () => service.EnrollAsync(course.Id, studentId: 1);

    // Assert
    await act.Should().ThrowAsync<InvalidOperationException>()
        .WithMessage("課程人數已滿");
}
```

### 3.7 專案驗收清單（範例答案）
| 項目 | 狀態 | 備註 |
|------|------|------|
| Swagger 文件 | ✅ | `/swagger/index.html` 可用 |
| JWT 授權 | ✅ | `Authorization: Bearer <token>` |
| 單元測試 | ✅ | `dotnet test` 全數通過 |
| Docker Compose | ✅ | `docker compose up` 啟動 API+DB |
| 效能設定 | ⚠️ | Cache 已設，但尚未加入 CDN |
| 安全性設定 | ✅ | CSP、HTTPS、Rate Limiting 已生效 |

---

## 4️⃣ Q&A 參考答案
1. **為何 IIS Application Pool 要選 No Managed Code？**
   - 因為 ASP.NET Core 應用程式在 Kestrel 上執行，IIS 只負責反向代理，不需 .NET CLR。
2. **Docker 與 IIS 部署差異？**
   - Docker 使用容器隔離、可跨平台；IIS 需要 Windows 伺服器但整合 AD、憑證較方便。
3. **如何處理機密設定？**
   - 本地使用 `dotnet user-secrets`，雲端使用 Key Vault/Secrets Manager，避免硬編碼。
4. **效能最佳化最先著手的點？**
   - 快取（Response/Memory）、資料庫索引、壓縮；搭配 Application Insights 監控。
5. **如何驗證 CSP 是否正確？**
   - 使用瀏覽器 DevTools 的 Security 面板，若 CSP 違規會有錯誤提示。

---

## 5️⃣ Troubleshooting 快速指南
| 問題 | 可能原因 | 解法 |
|------|----------|------|
| IIS 顯示 500.30 | Hosting Bundle 未安裝或權限不足 | 安裝最新版 Hosting Bundle，檢查檔案權限 |
| Docker 容器立即退出 | 環境變數或連線字串錯誤 | 查看 `docker logs <container>`，確認 `ASPNETCORE_ENVIRONMENT`、DB 設定 |
| Response Caching 無效 | 未設定 `Cache-Control` 或有 Authorization Header | 確保 Controller 無 `Authorize` 或使用 VaryByHeader |
| JWT 無法驗證 | 系統時間不一致 | 同步伺服器時間，確認時區設定 |
| 匯出 CSV 亂碼 | 缺少 UTF-8 BOM | `Encoding.UTF8.GetPreamble().Concat(bytes)` 產生 BOM |

---

## 6️⃣ 建議延伸作業參考答案
1. **報表改為 PDF**：使用 QuestPDF 或 iText7；建立 `PdfReportService` 注入控制器。
2. **背景工作**：以 Hangfire 或 Quartz.NET 執行每日報表、資料同步。
3. **雲端儲存**：將檔案上傳改為 Azure Blob Storage，使用 `BlobContainerClient`。
4. **CI/CD**：
   ```yaml
   # GitHub Actions 簡化示例
   jobs:
     build-and-deploy:
       runs-on: ubuntu-latest
       steps:
         - uses: actions/checkout@v4
         - uses: actions/setup-dotnet@v4
           with:
             dotnet-version: 8.0.x
         - run: dotnet test
         - run: dotnet publish -c Release -o publish
         - uses: azure/webapps-deploy@v3
           with:
             app-name: MyCourseApi
             package: publish
   ```

---

## 7️⃣ 參考命令總覽
| 任務 | 指令 |
|------|------|
| 建立 Migration | `dotnet ef migrations add <Name>` |
| 更新資料庫 | `dotnet ef database update` |
| 建置 Docker 映像 | `docker build -t course-api:1.0 .` |
| 啟動 Compose | `docker compose up -d` |
| 查看容器日誌 | `docker logs -f course-api` |
| 啟用 HTTPS 憑證（開發） | `dotnet dev-certs https --trust` |

---

此解答文件可搭配教學講義同步使用，協助快速對照成果與定位問題。如需延伸功能（CI/CD、雲端管線、監控），可將本日成果進一步整合 Azure DevOps 或 GitHub Actions。祝專案順利！
