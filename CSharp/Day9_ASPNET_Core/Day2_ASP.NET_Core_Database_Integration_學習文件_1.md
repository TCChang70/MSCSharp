# Day 2：資料庫整合與進階功能 - 完整學習文件

## 📋 課程目標
- 掌握 Entity Framework Core 的使用
- 學會非同步程式設計
- 使用 Swagger 生成 API 文件
- 實作 JWT 身分驗證與授權
- 實現檔案上傳與下載功能
- 撰寫 API 單元測試

---

## 🌅 上午課程

## 1. 資料庫整合

### 1.1 使用 Entity Framework Core

**Entity Framework Core (EF Core)** 是一個輕量級、可擴展的 ORM（物件關聯映射）框架，讓開發者使用 .NET 物件操作資料庫。

#### 安裝 EF Core 套件

```bash
# 安裝 EF Core
dotnet add package Microsoft.EntityFrameworkCore

# 安裝 SQL Server 提供者
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# 或安裝 SQLite 提供者（輕量級選擇）
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

# 安裝設計時工具
dotnet add package Microsoft.EntityFrameworkCore.Design

# 安裝 EF Core 工具（全域）
dotnet tool install --global dotnet-ef
```

#### 建立實體模型（Entity Models）

```csharp
// Models/Student.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFirstApi.Models
{
    [Table("Students")]
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Age { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        // 導覽屬性
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    [Table("Courses")]
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 10)]
        public int Credits { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

    [Table("Enrollments")]
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public DateTime EnrolledDate { get; set; } = DateTime.Now;

        [Range(0, 100)]
        public decimal? Grade { get; set; }
    }
}
```

---

### 1.2 配置 DbContext

#### 建立 DbContext 類別

```csharp
// Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Models;

namespace MyFirstApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet 屬性
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        // 模型配置
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 配置索引
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            // 配置關聯
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // 種子資料
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "C# Programming", Description = "Learn C#", Credits = 3 },
                new Course { Id = 2, Title = "ASP.NET Core", Description = "Learn ASP.NET", Credits = 4 },
                new Course { Id = 3, Title = "Entity Framework", Description = "Learn EF Core", Credits = 3 }
            );
        }
    }
}
```

#### 在 Program.cs 註冊 DbContext

```csharp
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;

var builder = WebApplication.CreateBuilder(args);

// 註冊 DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 或使用 SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("SqliteConnection")));

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
```

#### 配置連線字串

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MyFirstApiDb;Trusted_Connection=true;MultipleActiveResultSets=true",
    "SqliteConnection": "Data Source=myapp.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

### 1.3 資料遷移（Migration）

#### 建立和執行遷移

```bash
# 建立初始遷移
dotnet ef migrations add InitialCreate

# 更新資料庫
dotnet ef database update

# 查看遷移清單
dotnet ef migrations list

# 移除最後一個遷移（尚未套用到資料庫時）
dotnet ef migrations remove

# 回復到特定遷移
dotnet ef database update PreviousMigrationName

# 生成 SQL 腳本
dotnet ef migrations script

# 刪除資料庫
dotnet ef database drop
```

#### 遷移檔案範例

```csharp
// Migrations/20231228000000_InitialCreate.cs
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Age = table.Column<int>(type: "int", nullable: false),
                EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Students_Email",
            table: "Students",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Students");
    }
}
```

---

### 1.4 基本 CRUD 操作

#### 建立 Repository 模式（選擇性，但推薦）

```csharp
// Repositories/IStudentRepository.cs
public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<Student> CreateAsync(Student student);
    Task<Student> UpdateAsync(Student student);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

// Repositories/StudentRepository.cs
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

public class StudentRepository : IStudentRepository
{
    private readonly ApplicationDbContext _context;

    public StudentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Enrollments)
            .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<Student> UpdateAsync(Student student)
    {
        _context.Entry(student).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return student;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
            return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Students.AnyAsync(s => s.Id == id);
    }
}

// Program.cs 註冊
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
```

#### Controller 實作

```csharp
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Repositories;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(
            IStudentRepository repository,
            ILogger<StudentsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            try
            {
                var students = await _repository.GetAllAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all students");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _repository.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound(new { Message = $"Student with ID {id} not found" });
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<Student>> Create([FromBody] StudentCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                EnrollmentDate = DateTime.Now
            };

            var createdStudent = await _repository.CreateAsync(student);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdStudent.Id },
                createdStudent);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _repository.ExistsAsync(id))
            {
                return NotFound();
            }

            var student = await _repository.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Age = dto.Age;

            await _repository.UpdateAsync(student);

            return Ok(student);
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

    // DTOs
    public class StudentCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Age { get; set; }
    }

    public class StudentUpdateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Age { get; set; }
    }
}
```

---

## 2. 非同步操作

### 2.1 async/await 基礎

#### 為什麼使用非同步？

- ✅ **提升效能**：不阻塞執行緒，提高伺服器吞吐量
- ✅ **改善回應性**：UI 不會凍結（雖然 API 較少此問題）
- ✅ **資源利用**：更有效利用執行緒池
- ✅ **可擴展性**：能處理更多並發請求

#### 同步 vs 非同步

```csharp
// ❌ 同步版本（不推薦）
[HttpGet]
public IActionResult GetAllSync()
{
    var students = _context.Students.ToList(); // 阻塞執行緒
    return Ok(students);
}

// ✅ 非同步版本（推薦）
[HttpGet]
public async Task<IActionResult> GetAllAsync()
{
    var students = await _context.Students.ToListAsync(); // 不阻塞執行緒
    return Ok(students);
}
```

---

### 2.2 非同步資料庫操作

#### EF Core 非同步方法

```csharp
// 查詢
var all = await _context.Students.ToListAsync();
var first = await _context.Students.FirstOrDefaultAsync(s => s.Id == 1);
var any = await _context.Students.AnyAsync(s => s.Age > 20);
var count = await _context.Students.CountAsync();

// 新增
_context.Students.Add(student);
await _context.SaveChangesAsync();

// 更新
_context.Students.Update(student);
await _context.SaveChangesAsync();

// 刪除
_context.Students.Remove(student);
await _context.SaveChangesAsync();

// 查找（依主鍵）
var student = await _context.Students.FindAsync(id);
```

#### 複雜查詢範例

```csharp
[HttpGet("advanced-queries")]
public async Task<IActionResult> AdvancedQueries()
{
    // 1. 條件查詢
    var adults = await _context.Students
        .Where(s => s.Age >= 18)
        .ToListAsync();

    // 2. 排序
    var sorted = await _context.Students
        .OrderByDescending(s => s.EnrollmentDate)
        .ThenBy(s => s.Name)
        .ToListAsync();

    // 3. 分頁
    int pageNumber = 1;
    int pageSize = 10;
    var paged = await _context.Students
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    // 4. 投影（只選擇特定欄位）
    var names = await _context.Students
        .Select(s => new { s.Id, s.Name, s.Email })
        .ToListAsync();

    // 5. 群組
    var grouped = await _context.Students
        .GroupBy(s => s.Age)
        .Select(g => new { Age = g.Key, Count = g.Count() })
        .ToListAsync();

    // 6. Join
    var enrollmentInfo = await _context.Enrollments
        .Include(e => e.Student)
        .Include(e => e.Course)
        .Select(e => new
        {
            StudentName = e.Student.Name,
            CourseName = e.Course.Title,
            e.Grade
        })
        .ToListAsync();

    return Ok(new { adults, sorted, paged, names, grouped, enrollmentInfo });
}
```

#### 多個非同步操作

```csharp
[HttpGet("multiple-operations")]
public async Task<IActionResult> MultipleOperations()
{
    // ❌ 序列執行（較慢）
    var students = await _context.Students.ToListAsync();
    var courses = await _context.Courses.ToListAsync();
    var enrollments = await _context.Enrollments.ToListAsync();

    // ✅ 並行執行（較快）
    var studentsTask = _context.Students.ToListAsync();
    var coursesTask = _context.Courses.ToListAsync();
    var enrollmentsTask = _context.Enrollments.ToListAsync();

    await Task.WhenAll(studentsTask, coursesTask, enrollmentsTask);

    var studentsResult = await studentsTask;
    var coursesResult = await coursesTask;
    var enrollmentsResult = await enrollmentsTask;

    return Ok(new { studentsResult, coursesResult, enrollmentsResult });
}
```

---

## 3. API 文件生成

### 3.1 使用 Swagger

**Swagger (OpenAPI)** 是一個 API 文件規範，Swashbuckle 是其 ASP.NET Core 實作。

#### 安裝 Swashbuckle

```bash
dotnet add package Swashbuckle.AspNetCore
```

#### 基本配置

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 註冊 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "My First API",
        Version = "v1",
        Description = "A simple example ASP.NET Core Web API",
        Contact = new OpenApiContact
        {
            Name = "Your Name",
            Email = "your.email@example.com",
            Url = new Uri("https://example.com")
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
});

var app = builder.Build();

// 啟用 Swagger 中介軟體
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        options.RoutePrefix = string.Empty; // Swagger UI 在根路徑
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

訪問 Swagger UI：`https://localhost:7001/swagger`

---

### 3.2 自訂 API 文件

#### 使用 XML 註解

```csharp
// Program.cs
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    // 啟用 XML 註解
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});
```

在 `.csproj` 檔案中啟用 XML 文件生成：

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);1591</NoWarn>
</PropertyGroup>
```

#### 在 Controller 中使用註解

```csharp
/// <summary>
/// 學生管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StudentsController : ControllerBase
{
    /// <summary>
    /// 取得所有學生
    /// </summary>
    /// <returns>學生清單</returns>
    /// <response code="200">成功返回學生清單</response>
    /// <response code="500">伺服器內部錯誤</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Student>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll()
    {
        var students = await _repository.GetAllAsync();
        return Ok(students);
    }

    /// <summary>
    /// 依 ID 取得學生
    /// </summary>
    /// <param name="id">學生 ID</param>
    /// <returns>學生資料</returns>
    /// <response code="200">成功返回學生資料</response>
    /// <response code="404">找不到學生</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        if (student == null)
            return NotFound();
        return Ok(student);
    }

    /// <summary>
    /// 建立新學生
    /// </summary>
    /// <param name="dto">學生建立資料</param>
    /// <returns>新建立的學生</returns>
    /// <response code="201">成功建立學生</response>
    /// <response code="400">驗證失敗</response>
    [HttpPost]
    [ProducesResponseType(typeof(Student), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Student>> Create(
        [FromBody] StudentCreateDto dto)
    {
        // ...
    }
}
```

#### 進階 Swagger 配置

```csharp
builder.Services.AddSwaggerGen(options =>
{
    // 基本資訊
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student Management API",
        Version = "v1",
        Description = "API for managing students and courses"
    });

    // XML 註解
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // 加入 JWT 授權
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // 自訂 Schema IDs
    options.CustomSchemaIds(type => type.FullName);
});
```

---

## 🌆 下午課程

## 4. 身分驗證與授權

### 4.1 JWT（JSON Web Token）驗證

#### 什麼是 JWT？

JWT 是一個開放標準（RFC 7519），定義了一種緊湊且自包含的方式，用於在各方之間安全地傳輸資訊。

**JWT 結構：**
```
Header.Payload.Signature

例如：
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.
eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.
SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c
```

#### 安裝套件

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
```

#### 配置 JWT

```csharp
// appsettings.json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "MyFirstApi",
    "Audience": "MyFirstApiUsers",
    "ExpiryMinutes": 60
  }
}
```

```csharp
// Models/JwtSettings.cs
public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
}
```

#### Program.cs 配置

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 綁定 JWT 設定
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// 配置 JWT 驗證
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication(); // 必須在 UseAuthorization 之前
app.UseAuthorization();

app.MapControllers();
app.Run();
```

---

#### 建立 Token Service

```csharp
// Services/ITokenService.cs
public interface ITokenService
{
    string GenerateToken(User user);
}

// Services/TokenService.cs
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// User Model
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
}

// Program.cs 註冊
builder.Services.AddScoped<ITokenService, TokenService>();
```

---

#### 建立 Auth Controller

```csharp
// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly ApplicationDbContext _context;

    // 模擬用戶資料（實際應從資料庫取得）
    private static readonly List<User> _users = new()
    {
        new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@example.com",
            PasswordHash = HashPassword("admin123"),
            Role = "Admin"
        },
        new User
        {
            Id = 2,
            Username = "user",
            Email = "user@example.com",
            PasswordHash = HashPassword("user123"),
            Role = "User"
        }
    };

    public AuthController(ITokenService tokenService, ApplicationDbContext context)
    {
        _tokenService = tokenService;
        _context = context;
    }

    /// <summary>
    /// 使用者登入
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto loginDto)
    {
        var user = _users.FirstOrDefault(u =>
            u.Username == loginDto.Username &&
            u.PasswordHash == HashPassword(loginDto.Password));

        if (user == null)
        {
            return Unauthorized(new { Message = "Invalid username or password" });
        }

        var token = _tokenService.GenerateToken(user);

        return Ok(new
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role
        });
    }

    /// <summary>
    /// 使用者註冊
    /// </summary>
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto registerDto)
    {
        if (_users.Any(u => u.Username == registerDto.Username))
        {
            return BadRequest(new { Message = "Username already exists" });
        }

        var user = new User
        {
            Id = _users.Max(u => u.Id) + 1,
            Username = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = HashPassword(registerDto.Password),
            Role = "User"
        };

        _users.Add(user);

        var token = _tokenService.GenerateToken(user);

        return Ok(new
        {
            Token = token,
            Username = user.Username,
            Email = user.Email
        });
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}

// DTOs
public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RegisterDto
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
```

---

### 4.2 授權策略

#### 使用 [Authorize] 屬性

```csharp
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // 所有已驗證使用者都可存取
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll() { }

    // 僅 Admin 角色可存取
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) { }

    // Admin 或 Manager 都可存取
    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id) { }

    // 公開存取
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult GetPublic() { }
}
```

#### Policy-Based 授權

```csharp
// Program.cs
builder.Services.AddAuthorization(options =>
{
    // 自訂政策
    options.AddPolicy("RequireAdminRole", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("RequireEmailVerified", policy =>
        policy.RequireClaim("EmailVerified", "true"));

    options.AddPolicy("MinimumAge18", policy =>
        policy.Requirements.Add(new MinimumAgeRequirement(18)));
});

// Controller
[Authorize(Policy = "RequireAdminRole")]
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id) { }
```

#### 自訂授權需求

```csharp
// Requirements/MinimumAgeRequirement.cs
using Microsoft.AspNetCore.Authorization;

public class MinimumAgeRequirement : IAuthorizationRequirement
{
    public int MinimumAge { get; }

    public MinimumAgeRequirement(int minimumAge)
    {
        MinimumAge = minimumAge;
    }
}

public class MinimumAgeHandler : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAgeRequirement requirement)
    {
        var ageClaim = context.User.FindFirst(c => c.Type == "Age");

        if (ageClaim != null && int.TryParse(ageClaim.Value, out int age))
        {
            if (age >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}

// Program.cs 註冊
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();
```

---

## 5. 檔案上傳與下載

### 5.1 檔案上傳

#### 單檔上傳

```csharp
[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FilesController> _logger;

    public FilesController(
        IWebHostEnvironment environment,
        ILogger<FilesController> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// 上傳單一檔案
    /// </summary>
    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file uploaded");
        }

        // 驗證檔案大小（例如：限制 10MB）
        if (file.Length > 10 * 1024 * 1024)
        {
            return BadRequest("File size exceeds 10MB");
        }

        // 驗證檔案類型
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file type");
        }

        try
        {
            // 建立上傳目錄
            var uploadPath = Path.Combine(_environment.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            // 生成唯一檔名
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadPath, fileName);

            // 儲存檔案
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("File uploaded: {FileName}", fileName);

            return Ok(new
            {
                FileName = fileName,
                OriginalName = file.FileName,
                Size = file.Length,
                ContentType = file.ContentType,
                UploadDate = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading file");
            return StatusCode(500, "Error uploading file");
        }
    }
}
```

#### 多檔上傳

```csharp
/// <summary>
/// 上傳多個檔案
/// </summary>
[HttpPost("upload-multiple")]
public async Task<IActionResult> UploadMultipleFiles(List<IFormFile> files)
{
    if (files == null || files.Count == 0)
    {
        return BadRequest("No files uploaded");
    }

    var uploadedFiles = new List<object>();
    var uploadPath = Path.Combine(_environment.ContentRootPath, "uploads");

    if (!Directory.Exists(uploadPath))
    {
        Directory.CreateDirectory(uploadPath);
    }

    foreach (var file in files)
    {
        if (file.Length > 0)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            uploadedFiles.Add(new
            {
                FileName = fileName,
                OriginalName = file.FileName,
                Size = file.Length
            });
        }
    }

    return Ok(new
    {
        Count = uploadedFiles.Count,
        Files = uploadedFiles
    });
}
```

---

### 5.2 檔案下載

```csharp
/// <summary>
/// 下載檔案
/// </summary>
[HttpGet("download/{fileName}")]
public IActionResult DownloadFile(string fileName)
{
    var uploadPath = Path.Combine(_environment.ContentRootPath, "uploads");
    var filePath = Path.Combine(uploadPath, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound("File not found");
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
/// 串流下載（適合大檔案）
/// </summary>
[HttpGet("download-stream/{fileName}")]
public IActionResult DownloadFileStream(string fileName)
{
    var uploadPath = Path.Combine(_environment.ContentRootPath, "uploads");
    var filePath = Path.Combine(uploadPath, fileName);

    if (!System.IO.File.Exists(filePath))
    {
        return NotFound();
    }

    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
    var contentType = GetContentType(filePath);

    return File(stream, contentType, fileName);
}

/// <summary>
/// 取得檔案列表
/// </summary>
[HttpGet("list")]
public IActionResult ListFiles()
{
    var uploadPath = Path.Combine(_environment.ContentRootPath, "uploads");
    
    if (!Directory.Exists(uploadPath))
    {
        return Ok(new { Files = new List<object>() });
    }

    var files = Directory.GetFiles(uploadPath)
        .Select(f => new
        {
            FileName = Path.GetFileName(f),
            Size = new FileInfo(f).Length,
            CreatedDate = System.IO.File.GetCreationTime(f)
        })
        .ToList();

    return Ok(new { Files = files });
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

## 6. 單元測試

### 6.1 測試框架介紹

#### 安裝 xUnit 與相關套件

```bash
# 建立測試專案
dotnet new xunit -n MyFirstApi.Tests

# 加入專案參考
dotnet add MyFirstApi.Tests/MyFirstApi.Tests.csproj reference MyFirstApi/MyFirstApi.csproj

# 安裝 Moq（模擬框架）
dotnet add package Moq

# 安裝 EF Core InMemory（測試用資料庫）
dotnet add package Microsoft.EntityFrameworkCore.InMemory

# 安裝 FluentAssertions（斷言庫）
dotnet add package FluentAssertions
```

---

### 6.2 測試 Repository

```csharp
// Tests/StudentRepositoryTests.cs
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;
using MyFirstApi.Repositories;
using Xunit;

namespace MyFirstApi.Tests
{
    public class StudentRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllStudents()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new StudentRepository(context);

            context.Students.AddRange(
                new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 },
                new Student { Id = 2, Name = "Jane", Email = "jane@test.com", Age = 22 }
            );
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnStudent_WhenExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new StudentRepository(context);

            var student = new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new StudentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_ShouldAddStudent()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new StudentRepository(context);

            var student = new Student
            {
                Name = "New Student",
                Email = "new@test.com",
                Age = 25
            };

            // Act
            var result = await repository.CreateAsync(student);

            // Assert
            Assert.NotEqual(0, result.Id);
            Assert.Equal(1, await context.Students.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveStudent_WhenExists()
        {
            // Arrange
            var context = GetInMemoryDbContext();
            var repository = new StudentRepository(context);

            var student = new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 };
            context.Students.Add(student);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.DeleteAsync(1);

            // Assert
            Assert.True(result);
            Assert.Equal(0, await context.Students.CountAsync());
        }
    }
}
```

---

### 6.3 測試 Controller

```csharp
// Tests/StudentsControllerTests.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MyFirstApi.Controllers;
using MyFirstApi.Models;
using MyFirstApi.Repositories;
using Xunit;

namespace MyFirstApi.Tests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentRepository> _repositoryMock;
        private readonly Mock<ILogger<StudentsController>> _loggerMock;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _repositoryMock = new Mock<IStudentRepository>();
            _loggerMock = new Mock<ILogger<StudentsController>>();
            _controller = new StudentsController(_repositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk_WithStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 },
                new Student { Id = 2, Name = "Jane", Email = "jane@test.com", Age = 22 }
            };

            _repositoryMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(students);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedStudents = Assert.IsAssignableFrom<IEnumerable<Student>>(okResult.Value);
            Assert.Equal(2, returnedStudents.Count());
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenStudentExists()
        {
            // Arrange
            var student = new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 };
            
            _repositoryMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(student);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedStudent = Assert.IsType<Student>(okResult.Value);
            Assert.Equal(1, returnedStudent.Id);
            Assert.Equal("John", returnedStudent.Name);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenStudentDoesNotExist()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Student?)null);

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction_WithStudent()
        {
            // Arrange
            var dto = new StudentCreateDto
            {
                Name = "New Student",
                Email = "new@test.com",
                Age = 25
            };

            var createdStudent = new Student
            {
                Id = 1,
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age
            };

            _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Student>()))
                .ReturnsAsync(createdStudent);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedStudent = Assert.IsType<Student>(createdResult.Value);
            Assert.Equal(1, returnedStudent.Id);
            Assert.Equal("New Student", returnedStudent.Name);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenDeleted()
        {
            // Arrange
            _repositoryMock.Setup(r => r.DeleteAsync(1))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ShouldReturnNotFound_WhenStudentDoesNotExist()
        {
            // Arrange
            _repositoryMock.Setup(r => r.DeleteAsync(999))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
```

---

### 6.4 使用 FluentAssertions

```csharp
using FluentAssertions;
using Xunit;

public class StudentTests
{
    [Fact]
    public async Task GetAll_ShouldReturnStudents_WithFluentAssertions()
    {
        // Arrange
        var students = new List<Student>
        {
            new Student { Id = 1, Name = "John", Email = "john@test.com", Age = 20 },
            new Student { Id = 2, Name = "Jane", Email = "jane@test.com", Age = 22 }
        };

        _repositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(students);

        // Act
        var result = await _controller.GetAll();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var returnedStudents = okResult.Value as IEnumerable<Student>;
        
        returnedStudents.Should().NotBeNull();
        returnedStudents.Should().HaveCount(2);
        returnedStudents.Should().Contain(s => s.Name == "John");
        returnedStudents.Should().Contain(s => s.Age == 22);
    }
}
```

---

## 📝 實作練習

### 練習 1：完整的學生課程系統

建立一個包含學生、課程、選課的完整系統：

1. **資料模型**
   - Student（學生）
   - Course（課程）
   - Enrollment（選課記錄）

2. **功能需求**
   - 學生 CRUD
   - 課程 CRUD
   - 學生選課/退選
   - 查詢學生已選課程
   - 查詢課程選修人數

3. **技術要求**
   - 使用 EF Core
   - 實作 Repository 模式
   - 所有操作使用非同步
   - 加入適當的驗證

---

### 練習 2：JWT 驗證實作

1. 實作完整的使用者註冊/登入功能
2. 保護特定 API 端點
3. 實作角色授權（Admin, User）
4. 在 Swagger 中整合 JWT 授權

---

### 練習 3：檔案管理系統

建立一個檔案管理 API：

1. 上傳檔案（單檔、多檔）
2. 下載檔案
3. 列出所有檔案
4. 刪除檔案
5. 檔案類型驗證
6. 檔案大小限制

---

### 練習 4：撰寫單元測試

為你建立的 API 撰寫完整的單元測試：

1. Repository 測試（至少 5 個測試案例）
2. Controller 測試（至少 8 個測試案例）
3. 使用 Moq 模擬依賴
4. 達到 80% 以上的程式碼覆蓋率

---

## 🎯 重點回顧

### Entity Framework Core
- ✅ EF Core 是輕量級的 ORM 框架
- ✅ 使用 DbContext 管理資料庫連接
- ✅ Code First 開發，使用 Migration 管理資料庫結構
- ✅ 支援 LINQ 查詢

### 非同步程式設計
- ✅ 使用 async/await 提升效能與可擴展性
- ✅ EF Core 提供完整的非同步方法
- ✅ 避免阻塞執行緒，提高吞吐量

### Swagger/OpenAPI
- ✅ 自動生成 API 文件
- ✅ 提供互動式測試介面
- ✅ 使用 XML 註解增強文件內容
- ✅ 支援 JWT 授權整合

### JWT 驗證與授權
- ✅ JWT 是無狀態的身分驗證機制
- ✅ 使用 Token 進行 API 授權
- ✅ 支援角色與政策授權
- ✅ 可自訂授權需求

### 檔案處理
- ✅ 使用 IFormFile 處理檔案上傳
- ✅ 驗證檔案類型與大小
- ✅ 支援單檔與多檔上傳
- ✅ 提供檔案下載與串流

### 單元測試
- ✅ 使用 xUnit 測試框架
- ✅ 使用 Moq 模擬依賴
- ✅ InMemory Database 用於測試
- ✅ FluentAssertions 提升測試可讀性

---

## 📚 延伸學習資源

- [Entity Framework Core 官方文件](https://docs.microsoft.com/ef/core/)
- [JWT 官方規範](https://jwt.io/)
- [Swagger/OpenAPI 規範](https://swagger.io/specification/)
- [xUnit 官方文件](https://xunit.net/)
- [Moq 官方文件](https://github.com/moq/moq4)

---

**下一步：Day 3 - 部署與實戰專案**
