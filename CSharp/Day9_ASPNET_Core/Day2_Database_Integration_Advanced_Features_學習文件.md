# Day 2：資料庫整合與進階功能

## 📚 課程概述
本課程將深入學習 ASP.NET Core 與資料庫的整合、非同步操作、API 文件生成、身分驗證、檔案處理與單元測試。

### 🎯 學習目標
- 掌握 Entity Framework Core 的使用
- 理解並實作非同步程式設計
- 學會使用 Swagger 生成 API 文件
- 實作 JWT 身分驗證與授權
- 處理檔案上傳與下載
- 撰寫 API 單元測試

---

## 🌅 上午課程

## 1️⃣ 資料庫整合（90分鐘）

### 1.1 使用 Entity Framework Core

#### 安裝 EF Core 套件

```bash
# 安裝 EF Core 套件
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

# 若使用 SQLite
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

#### 建立實體類別（Entity）

```csharp
// Models/Student.cs
public class Student
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
    
    public DateTime EnrollmentDate { get; set; }
    
    public int Age { get; set; }
    
    // 導航屬性
    public ICollection<Enrollment> Enrollments { get; set; }
}

// Models/Course.cs
public class Course
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }
    
    public int Credits { get; set; }
    
    public string Description { get; set; }
    
    // 導航屬性
    public ICollection<Enrollment> Enrollments { get; set; }
}

// Models/Enrollment.cs
public class Enrollment
{
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    public Student Student { get; set; }
    
    public int CourseId { get; set; }
    public Course Course { get; set; }
    
    public DateTime EnrollmentDate { get; set; }
    
    public decimal? Grade { get; set; }
}
```

#### 配置 DbContext

```csharp
// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置實體關聯
        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId);

        // 設定索引
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();

        // 設定預設值
        modelBuilder.Entity<Student>()
            .Property(s => s.EnrollmentDate)
            .HasDefaultValueSql("GETDATE()");

        // 種子資料
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# 程式設計", Credits = 3, Description = "學習 C# 基礎" },
            new Course { Id = 2, Title = "ASP.NET Core", Credits = 4, Description = "學習 Web 開發" }
        );
    }
}
```

#### 配置連線字串

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CourseManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true",
    "SqliteConnection": "Data Source=coursemanagement.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  }
}
```

#### 在 Program.cs 註冊 DbContext

```csharp
// Program.cs
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 註冊 DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 或使用 SQLite
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### 1.2 基本 CRUD 操作

```csharp
// Controllers/StudentsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        return await _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ToListAsync();
    }

    // GET: api/students/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound(new { message = "學生不存在" });
        }

        return student;
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            EnrollmentDate = DateTime.Now
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    // PUT: api/students/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        
        if (student == null)
        {
            return NotFound();
        }

        student.Name = dto.Name;
        student.Email = dto.Email;
        student.Age = dto.Age;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StudentExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/students/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        
        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool StudentExists(int id)
    {
        return _context.Students.Any(e => e.Id == id);
    }
}

// DTOs
public class CreateStudentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Range(1, 120)]
    public int Age { get; set; }
}

public class UpdateStudentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Range(1, 120)]
    public int Age { get; set; }
}
```

### 1.3 資料遷移（Migration）

```bash
# 建立初始遷移
dotnet ef migrations add InitialCreate

# 更新資料庫
dotnet ef database update

# 新增遷移（當模型變更時）
dotnet ef migrations add AddStudentAge

# 移除最後一個遷移
dotnet ef migrations remove

# 列出所有遷移
dotnet ef migrations list

# 產生 SQL 腳本
dotnet ef migrations script

# 回復到特定遷移
dotnet ef database update PreviousMigrationName
```

#### 自訂遷移

```csharp
// Migrations/20241229000000_CustomMigration.cs
public partial class CustomMigration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Students_Email",
            table: "Students",
            column: "Email",
            unique: true);

        migrationBuilder.Sql(@"
            CREATE PROCEDURE GetTopStudents
            AS
            SELECT TOP 10 * FROM Students 
            ORDER BY EnrollmentDate DESC
        ");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Students_Email",
            table: "Students");

        migrationBuilder.Sql("DROP PROCEDURE GetTopStudents");
    }
}
```

---

## 2️⃣ 非同步操作（60分鐘）

### 2.1 async/await 基礎

#### 為什麼使用非同步？

```csharp
// ❌ 同步版本 - 會阻塞執行緒
public IActionResult GetStudents()
{
    var students = _context.Students.ToList();
    return Ok(students);
}

// ✅ 非同步版本 - 不會阻塞執行緒
public async Task<IActionResult> GetStudents()
{
    var students = await _context.Students.ToListAsync();
    return Ok(students);
}
```

#### Task 與 ValueTask

```csharp
// 使用 Task - 一般情況
public async Task<Student> GetStudentAsync(int id)
{
    return await _context.Students.FindAsync(id);
}

// 使用 ValueTask - 當結果可能已快取時
public async ValueTask<Student> GetStudentFromCacheAsync(int id)
{
    if (_cache.TryGetValue(id, out Student student))
    {
        return student; // 同步返回，不分配 Task
    }
    
    student = await _context.Students.FindAsync(id);
    _cache.Set(id, student);
    return student;
}
```

### 2.2 非同步資料庫操作

```csharp
// Services/StudentService.cs
public class StudentService
{
    private readonly ApplicationDbContext _context;

    public StudentService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 查詢單一記錄
    public async Task<Student> GetByIdAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Enrollments)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // 查詢多筆記錄
    public async Task<List<Student>> GetAllAsync()
    {
        return await _context.Students.ToListAsync();
    }

    // 分頁查詢
    public async Task<PagedResult<Student>> GetPagedAsync(int pageNumber, int pageSize)
    {
        var totalCount = await _context.Students.CountAsync();
        
        var students = await _context.Students
            .OrderBy(s => s.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Student>
        {
            Items = students,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    // 條件查詢
    public async Task<List<Student>> SearchAsync(string keyword)
    {
        return await _context.Students
            .Where(s => s.Name.Contains(keyword) || s.Email.Contains(keyword))
            .ToListAsync();
    }

    // 新增
    public async Task<Student> CreateAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    // 批次新增
    public async Task CreateBatchAsync(List<Student> students)
    {
        _context.Students.AddRange(students);
        await _context.SaveChangesAsync();
    }

    // 更新
    public async Task UpdateAsync(Student student)
    {
        _context.Entry(student).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // 刪除
    public async Task DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }

    // 檢查是否存在
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Students.AnyAsync(s => s.Id == id);
    }

    // 執行原始 SQL
    public async Task<List<Student>> ExecuteRawSqlAsync(string sql)
    {
        return await _context.Students
            .FromSqlRaw(sql)
            .ToListAsync();
    }
}

// 分頁結果類別
public class PagedResult<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}
```

#### 平行處理多個非同步操作

```csharp
public class ReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardData> GetDashboardDataAsync()
    {
        // 平行執行多個查詢
        var studentCountTask = _context.Students.CountAsync();
        var courseCountTask = _context.Courses.CountAsync();
        var enrollmentCountTask = _context.Enrollments.CountAsync();
        var recentStudentsTask = _context.Students
            .OrderByDescending(s => s.EnrollmentDate)
            .Take(5)
            .ToListAsync();

        // 等待所有任務完成
        await Task.WhenAll(studentCountTask, courseCountTask, enrollmentCountTask, recentStudentsTask);

        return new DashboardData
        {
            TotalStudents = await studentCountTask,
            TotalCourses = await courseCountTask,
            TotalEnrollments = await enrollmentCountTask,
            RecentStudents = await recentStudentsTask
        };
    }
}
```

---

## 3️⃣ API 文件生成（90分鐘）

### 3.1 使用 Swagger

#### 安裝套件

```bash
dotnet add package Swashbuckle.AspNetCore
```

#### 配置 Swagger

```csharp
// Program.cs
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 配置 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "課程管理 API",
        Description = "ASP.NET Core Web API 用於管理學生與課程",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "支援團隊",
            Email = "support@example.com",
            Url = new Uri("https://example.com/contact")
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // 讀取 XML 註解
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

    // 支援多個 API 版本
    options.SwaggerDoc("v2", new OpenApiInfo { Version = "v2", Title = "課程管理 API v2" });
});

var app = builder.Build();

// 啟用 Swagger 中介軟體
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "API v2");
        options.RoutePrefix = string.Empty; // 設定 Swagger UI 為首頁
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

#### 啟用 XML 註解

```xml
<!-- .csproj -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <NoWarn>$(NoWarn);1591</NoWarn>
  </PropertyGroup>
</Project>
```

### 3.2 自訂 API 文件

```csharp
// Controllers/StudentsController.cs
/// <summary>
/// 學生管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    /// <summary>
    /// 取得所有學生清單
    /// </summary>
    /// <returns>學生清單</returns>
    /// <response code="200">成功返回學生清單</response>
    /// <response code="500">伺服器錯誤</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        var students = await _context.Students.ToListAsync();
        return Ok(students);
    }

    /// <summary>
    /// 根據 ID 取得特定學生
    /// </summary>
    /// <param name="id">學生 ID</param>
    /// <returns>學生資料</returns>
    /// <response code="200">成功返回學生資料</response>
    /// <response code="404">找不到該學生</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            return NotFound(new { message = "學生不存在" });
        }

        return student;
    }

    /// <summary>
    /// 建立新學生
    /// </summary>
    /// <param name="dto">學生資料</param>
    /// <returns>新建立的學生</returns>
    /// <remarks>
    /// 範例請求:
    ///
    ///     POST /api/students
    ///     {
    ///        "name": "張三",
    ///        "email": "zhang@example.com",
    ///        "age": 20
    ///     }
    ///
    /// </remarks>
    /// <response code="201">成功建立學生</response>
    /// <response code="400">請求資料無效</response>
    [HttpPost]
    [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            EnrollmentDate = DateTime.Now
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    /// <summary>
    /// 更新學生資料
    /// </summary>
    /// <param name="id">學生 ID</param>
    /// <param name="dto">更新的學生資料</param>
    /// <returns>無內容</returns>
    /// <response code="204">成功更新</response>
    /// <response code="400">請求資料無效</response>
    /// <response code="404">找不到該學生</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        
        if (student == null)
        {
            return NotFound();
        }

        student.Name = dto.Name;
        student.Email = dto.Email;
        student.Age = dto.Age;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>
    /// 刪除學生
    /// </summary>
    /// <param name="id">學生 ID</param>
    /// <returns>無內容</returns>
    /// <response code="204">成功刪除</response>
    /// <response code="404">找不到該學生</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        
        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
```

#### 自訂 Swagger 篩選器

```csharp
// Filters/SwaggerFileOperationFilter.cs
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class SwaggerFileOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var fileParams = context.MethodInfo.GetParameters()
            .Where(p => p.ParameterType == typeof(IFormFile));

        if (fileParams.Any())
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = fileParams.ToDictionary(
                                p => p.Name,
                                p => new OpenApiSchema
                                {
                                    Type = "string",
                                    Format = "binary"
                                }
                            ),
                            Required = new HashSet<string>(fileParams.Select(p => p.Name))
                        }
                    }
                }
            };
        }
    }
}

// 在 Program.cs 中註冊
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<SwaggerFileOperationFilter>();
});
```

---

## 🌆 下午課程

## 4️⃣ 身分驗證與授權（90分鐘）

### 4.1 JWT 驗證

#### 安裝套件

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
```

#### 配置 JWT

```json
// appsettings.json
{
  "Jwt": {
    "Key": "ThisIsAVerySecureSecretKey12345678",
    "Issuer": "YourApp",
    "Audience": "YourAppUsers",
    "ExpiryMinutes": 60
  }
}
```

```csharp
// Program.cs
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 配置 JWT 驗證
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication(); // 必須在 UseAuthorization 之前
app.UseAuthorization();

app.MapControllers();
app.Run();
```

#### 建立 JWT Service

```csharp
// Services/JwtService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public interface IJwtService
{
    string GenerateToken(User user);
    ClaimsPrincipal ValidateToken(string token);
}

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpiryMinutes"])),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal ValidateToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

        try
        {
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return principal;
        }
        catch
        {
            return null;
        }
    }
}

// 註冊服務
builder.Services.AddScoped<IJwtService, JwtService>();
```

#### 登入與註冊 API

```csharp
// Controllers/AuthController.cs
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthController(ApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
        {
            return BadRequest(new { message = "使用者名稱已存在" });
        }

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(new { message = "註冊成功" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return Unauthorized(new { message = "帳號或密碼錯誤" });
        }

        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token,
            user = new
            {
                user.Id,
                user.Username,
                user.Email,
                user.Role
            }
        });
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var user = await _context.Users.FindAsync(int.Parse(userId));

        return Ok(new
        {
            user.Id,
            user.Username,
            user.Email,
            user.Role
        });
    }
}

public class RegisterDto
{
    [Required]
    public string Username { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
}

public class LoginDto
{
    [Required]
    public string Username { get; set; }
    
    [Required]
    public string Password { get; set; }
}
```

### 4.2 授權策略

```csharp
// Program.cs
builder.Services.AddAuthorization(options =>
{
    // 基於角色的授權
    options.AddPolicy("RequireAdminRole", policy => 
        policy.RequireRole("Admin"));

    options.AddPolicy("RequireUserRole", policy => 
        policy.RequireRole("User", "Admin"));

    // 基於聲明的授權
    options.AddPolicy("RequireEmailVerified", policy =>
        policy.RequireClaim("EmailVerified", "true"));

    // 自訂授權需求
    options.AddPolicy("MinimumAge18", policy =>
        policy.Requirements.Add(new MinimumAgeRequirement(18)));
});

// 自訂授權需求
public class MinimumAgeRequirement : IAuthorizationRequirement
{
    public int MinimumAge { get; }

    public MinimumAgeRequirement(int minimumAge)
    {
        MinimumAge = minimumAge;
    }
}

// 自訂授權處理器
public class MinimumAgeHandler : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAgeRequirement requirement)
    {
        var dateOfBirthClaim = context.User.FindFirst("DateOfBirth");

        if (dateOfBirthClaim == null)
        {
            return Task.CompletedTask;
        }

        var dateOfBirth = Convert.ToDateTime(dateOfBirthClaim.Value);
        var age = DateTime.Today.Year - dateOfBirth.Year;

        if (dateOfBirth > DateTime.Today.AddYears(-age))
        {
            age--;
        }

        if (age >= requirement.MinimumAge)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// 註冊處理器
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();
```

#### 使用授權策略

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize] // 需要身分驗證
public class StudentsController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous] // 允許匿名存取
    public async Task<IActionResult> GetAll()
    {
        // ...
    }

    [HttpPost]
    [Authorize(Roles = "Admin")] // 需要 Admin 角色
    public async Task<IActionResult> Create(StudentDto dto)
    {
        // ...
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "RequireAdminRole")] // 使用策略
    public async Task<IActionResult> Delete(int id)
    {
        // ...
    }
}
```

---

## 5️⃣ 檔案上傳與下載（60分鐘）

### 5.1 檔案上傳

```csharp
// Controllers/FilesController.cs
[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FilesController> _logger;

    public FilesController(IWebHostEnvironment environment, ILogger<FilesController> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// 上傳單一檔案
    /// </summary>
    [HttpPost("upload")]
    [RequestSizeLimit(10 * 1024 * 1024)] // 限制 10MB
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "請選擇檔案" });
        }

        // 驗證檔案類型
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "不支援的檔案類型" });
        }

        try
        {
            // 建立上傳目錄
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 產生唯一檔名
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 儲存檔案
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation($"檔案已上傳: {uniqueFileName}");

            return Ok(new
            {
                fileName = uniqueFileName,
                originalFileName = file.FileName,
                size = file.Length,
                url = $"/uploads/{uniqueFileName}"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "上傳檔案時發生錯誤");
            return StatusCode(500, new { message = "上傳失敗" });
        }
    }

    /// <summary>
    /// 上傳多個檔案
    /// </summary>
    [HttpPost("upload-multiple")]
    public async Task<IActionResult> UploadMultipleFiles(List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
        {
            return BadRequest(new { message = "請選擇檔案" });
        }

        var uploadedFiles = new List<object>();
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        foreach (var file in files)
        {
            if (file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                uploadedFiles.Add(new
                {
                    fileName = uniqueFileName,
                    originalFileName = file.FileName,
                    size = file.Length
                });
            }
        }

        return Ok(new { files = uploadedFiles, count = uploadedFiles.Count });
    }

    /// <summary>
    /// 上傳圖片並產生縮圖
    /// </summary>
    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage(IFormFile image)
    {
        if (image == null || image.Length == 0)
        {
            return BadRequest(new { message = "請選擇圖片" });
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "僅支援 JPG、PNG 格式" });
        }

        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "images");
        var thumbsFolder = Path.Combine(uploadsFolder, "thumbs");

        Directory.CreateDirectory(uploadsFolder);
        Directory.CreateDirectory(thumbsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
        var thumbPath = Path.Combine(thumbsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(stream);
        }

        // 這裡可以使用 SixLabors.ImageSharp 等套件產生縮圖
        // CreateThumbnail(filePath, thumbPath);

        return Ok(new
        {
            fileName = uniqueFileName,
            url = $"/uploads/images/{uniqueFileName}",
            thumbnailUrl = $"/uploads/images/thumbs/{uniqueFileName}"
        });
    }
}
```

### 5.2 檔案下載

```csharp
/// <summary>
/// 下載檔案
/// </summary>
[HttpGet("download/{fileName}")]
public IActionResult DownloadFile(string fileName)
{
    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
    var filePath = Path.Combine(uploadsFolder, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound(new { message = "檔案不存在" });
    }

    var memory = new MemoryStream();
    using (var stream = new FileStream(filePath, FileMode.Open))
    {
        stream.CopyTo(memory);
    }
    memory.Position = 0;

    var contentType = GetContentType(filePath);
    return File(memory, contentType, fileName);
}

/// <summary>
/// 下載檔案（直接返回實體檔案）
/// </summary>
[HttpGet("download-physical/{fileName}")]
public IActionResult DownloadPhysicalFile(string fileName)
{
    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
    var filePath = Path.Combine(uploadsFolder, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound();
    }

    var contentType = GetContentType(filePath);
    return PhysicalFile(filePath, contentType, fileName);
}

/// <summary>
/// 串流下載大型檔案
/// </summary>
[HttpGet("download-stream/{fileName}")]
public async Task<IActionResult> DownloadFileStream(string fileName)
{
    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
    var filePath = Path.Combine(uploadsFolder, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound();
    }

    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
    var contentType = GetContentType(filePath);

    return File(stream, contentType, fileName, enableRangeProcessing: true);
}

/// <summary>
/// 取得檔案清單
/// </summary>
[HttpGet("list")]
public IActionResult GetFiles()
{
    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

    if (!Directory.Exists(uploadsFolder))
    {
        return Ok(new { files = new List<object>() });
    }

    var files = Directory.GetFiles(uploadsFolder)
        .Select(f => new
        {
            fileName = Path.GetFileName(f),
            size = new FileInfo(f).Length,
            createdDate = System.IO.File.GetCreationTime(f),
            url = $"/uploads/{Path.GetFileName(f)}"
        })
        .ToList();

    return Ok(new { files });
}

/// <summary>
/// 刪除檔案
/// </summary>
[HttpDelete("delete/{fileName}")]
public IActionResult DeleteFile(string fileName)
{
    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
    var filePath = Path.Combine(uploadsFolder, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound();
    }

    System.IO.File.Delete(filePath);
    return NoContent();
}

private string GetContentType(string path)
{
    var types = new Dictionary<string, string>
    {
        { ".txt", "text/plain" },
        { ".pdf", "application/pdf" },
        { ".doc", "application/vnd.ms-word" },
        { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
        { ".xls", "application/vnd.ms-excel" },
        { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
        { ".png", "image/png" },
        { ".jpg", "image/jpeg" },
        { ".jpeg", "image/jpeg" },
        { ".gif", "image/gif" },
        { ".csv", "text/csv" }
    };

    var ext = Path.GetExtension(path).ToLowerInvariant();
    return types.ContainsKey(ext) ? types[ext] : "application/octet-stream";
}
```

---

## 6️⃣ 單元測試（90分鐘）

### 6.1 測試框架介紹

#### 建立測試專案

```bash
# 建立測試專案
dotnet new xunit -n YourApp.Tests

# 加入參考
cd YourApp.Tests
dotnet add reference ../YourApp/YourApp.csproj

# 安裝測試套件
dotnet add package Microsoft.EntityFrameworkCore.InMemory
dotnet add package Moq
dotnet add package FluentAssertions
```

### 6.2 測試 Controller 與 Service

```csharp
// Tests/StudentsControllerTests.cs
using Xunit;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

public class StudentsControllerTests
{
    private ApplicationDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        
        // 種子資料
        context.Students.AddRange(
            new Student { Id = 1, Name = "張三", Email = "zhang@test.com", Age = 20 },
            new Student { Id = 2, Name = "李四", Email = "li@test.com", Age = 22 }
        );
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task GetStudents_ReturnsAllStudents()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);

        // Act
        var result = await controller.GetStudents();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        
        var students = okResult.Value as List<Student>;
        students.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetStudent_WithValidId_ReturnsStudent()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);

        // Act
        var result = await controller.GetStudent(1);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        
        var student = okResult.Value as Student;
        student.Should().NotBeNull();
        student.Name.Should().Be("張三");
    }

    [Fact]
    public async Task GetStudent_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);

        // Act
        var result = await controller.GetStudent(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CreateStudent_WithValidData_ReturnsCreatedStudent()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);
        var dto = new CreateStudentDto
        {
            Name = "王五",
            Email = "wang@test.com",
            Age = 21
        };

        // Act
        var result = await controller.CreateStudent(dto);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        
        var student = createdResult.Value as Student;
        student.Name.Should().Be("王五");
        
        context.Students.Should().HaveCount(3);
    }

    [Fact]
    public async Task UpdateStudent_WithValidData_ReturnsNoContent()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);
        var dto = new UpdateStudentDto
        {
            Name = "張三（已更新）",
            Email = "zhang_new@test.com",
            Age = 21
        };

        // Act
        var result = await controller.UpdateStudent(1, dto);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        
        var updatedStudent = await context.Students.FindAsync(1);
        updatedStudent.Name.Should().Be("張三（已更新）");
    }

    [Fact]
    public async Task DeleteStudent_WithValidId_ReturnsNoContent()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        var controller = new StudentsController(context);

        // Act
        var result = await controller.DeleteStudent(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        context.Students.Should().HaveCount(1);
    }
}
```

#### 測試 Service 層

```csharp
// Tests/StudentServiceTests.cs
public class StudentServiceTests
{
    private ApplicationDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllStudents()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "Test1", Email = "test1@test.com", Age = 20 },
            new Student { Name = "Test2", Email = "test2@test.com", Age = 21 }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context);

        // Act
        var students = await service.GetAllAsync();

        // Assert
        students.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsCorrectPage()
    {
        // Arrange
        var context = GetInMemoryDbContext();
        for (int i = 1; i <= 15; i++)
        {
            context.Students.Add(new Student
            {
                Name = $"Student{i}",
                Email = $"student{i}@test.com",
                Age = 20
            });
        }
        await context.SaveChangesAsync();

        var service = new StudentService(context);

        // Act
        var result = await service.GetPagedAsync(2, 5);

        // Assert
        result.Items.Should().HaveCount(5);
        result.TotalCount.Should().Be(15);
        result.PageNumber.Should().Be(2);
        result.TotalPages.Should().Be(3);
    }

    [Theory]
    [InlineData("張")]
    [InlineData("test.com")]
    public async Task SearchAsync_WithKeyword_ReturnsMatchingStudents(string keyword)
    {
        // Arrange
        var context = GetInMemoryDbContext();
        context.Students.AddRange(
            new Student { Name = "張三", Email = "zhang@test.com", Age = 20 },
            new Student { Name = "李四", Email = "li@example.com", Age = 21 }
        );
        await context.SaveChangesAsync();

        var service = new StudentService(context);

        // Act
        var students = await service.SearchAsync(keyword);

        // Assert
        students.Should().NotBeEmpty();
    }
}
```

#### 使用 Moq 測試

```csharp
// Tests/JwtServiceTests.cs
using Moq;
using Microsoft.Extensions.Configuration;

public class JwtServiceTests
{
    [Fact]
    public void GenerateToken_WithValidUser_ReturnsToken()
    {
        // Arrange
        var mockConfig = new Mock<IConfiguration>();
        mockConfig.Setup(c => c["Jwt:Key"]).Returns("ThisIsAVerySecureSecretKey12345678");
        mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("TestIssuer");
        mockConfig.Setup(c => c["Jwt:Audience"]).Returns("TestAudience");
        mockConfig.Setup(c => c["Jwt:ExpiryMinutes"]).Returns("60");

        var jwtService = new JwtService(mockConfig.Object);
        var user = new User
        {
            Id = 1,
            Username = "testuser",
            Email = "test@test.com",
            Role = "User"
        };

        // Act
        var token = jwtService.GenerateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }
}
```

---

## 📝 實作練習

### 練習 1：完整的學生管理系統
建立一個完整的學生管理系統，包含：
1. 資料庫設計（Student, Course, Enrollment）
2. CRUD API
3. JWT 身分驗證
4. 檔案上傳（學生照片）
5. 單元測試

### 練習 2：非同步操作優化
改善現有 API 的效能：
1. 將所有資料庫操作改為非同步
2. 實作分頁查詢
3. 使用 Task.WhenAll 平行處理

### 練習 3：API 文件完善
為你的 API 建立完整文件：
1. 添加 XML 註解
2. 配置 Swagger
3. 自訂 API 範例

---

## 🎯 學習檢核

完成本課程後，你應該能夠：

- ✅ 使用 Entity Framework Core 進行資料庫操作
- ✅ 理解並實作資料遷移（Migration）
- ✅ 撰寫非同步程式碼
- ✅ 使用 Swagger 生成 API 文件
- ✅ 實作 JWT 身分驗證與授權
- ✅ 處理檔案上傳與下載
- ✅ 撰寫單元測試

---

## 📚 延伸閱讀

1. [Entity Framework Core 官方文件](https://docs.microsoft.com/ef/core/)
2. [ASP.NET Core 安全性](https://docs.microsoft.com/aspnet/core/security/)
3. [async/await 最佳實踐](https://docs.microsoft.com/dotnet/csharp/async)
4. [Swagger/OpenAPI](https://swagger.io/docs/)
5. [xUnit 測試框架](https://xunit.net/)

祝學習順利！🚀
