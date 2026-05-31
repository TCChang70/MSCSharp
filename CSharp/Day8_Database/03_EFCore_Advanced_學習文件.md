# Entity Framework 進階與實戰專案 - 學習文件

## 📚 課程概述
本文件將引導您學習 Entity Framework Core 的進階功能，並通過實戰專案鞏固所學知識。您將學會配置實體關聯、使用 Repository Pattern，以及進行效能優化。

---

## 📖 目錄
1. [實體關聯（Relationships）](#1-實體關聯relationships)
2. [預先載入與延遲載入](#2-預先載入與延遲載入)
3. [資料驗證與設定](#3-資料驗證與設定)
4. [Repository Pattern](#4-repository-pattern)
5. [效能優化](#5-效能優化)
6. [綜合實戰專案](#6-綜合實戰專案)
7. [重點整理](#-重點整理)
8. [練習題](#-練習題)

---

## 1. 實體關聯（Relationships）

### 📝 說明
實體關聯用於描述資料表之間的關係，例如一對多、多對多。

### 💻 一對多關聯

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    // 導覽屬性
    public List<Enrollment> Enrollments { get; set; }
}

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int Score { get; set; }
    
    // 導覽屬性
    public Student Student { get; set; }
    public Course Course { get; set; }
}
```

### 💻 多對多關聯

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public List<Course> Courses { get; set; }
}

public class Course
{
    public int Id { get; set; }
    public string CourseName { get; set; }
    
    public List<Student> Students { get; set; }
}
```

### 💻 Fluent API 配置

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Enrollment>()
        .HasOne(e => e.Student)
        .WithMany(s => s.Enrollments)
        .HasForeignKey(e => e.StudentId);
    
    modelBuilder.Entity<Enrollment>()
        .HasOne(e => e.Course)
        .WithMany(c => c.Enrollments)
        .HasForeignKey(e => e.CourseId);
}
```

### 💡 重點提醒
- 使用導覽屬性描述關聯
- Fluent API 提供更靈活的配置方式
- 多對多關聯需要中間表

---

## 2. 預先載入與延遲載入

### 📝 說明
EF Core 提供多種載入策略：預先載入（Eager Loading）、明確載入（Explicit Loading）、延遲載入（Lazy Loading）。

### 💻 預先載入

```csharp
// Include 單層關聯
var students = context.Students
    .Include(s => s.Enrollments)
    .ToList();

// Include 多層關聯
var students2 = context.Students
    .Include(s => s.Enrollments)
    .ThenInclude(e => e.Course)
    .ToList();
```

### 💻 明確載入

```csharp
var student = context.Students.Find(1);

context.Entry(student)
    .Collection(s => s.Enrollments)
    .Load();
```

### 💻 延遲載入

```csharp
// 安裝套件
> dotnet add package Microsoft.EntityFrameworkCore.Proxies

// 啟用延遲載入
optionsBuilder.UseLazyLoadingProxies()
              .UseSqlServer(connectionString);

// 導覽屬性需要 virtual
public virtual List<Enrollment> Enrollments { get; set; }
```

### 💡 重點提醒
- 預先載入適合需要一次性載入所有資料的場景
- 延遲載入可能導致 N+1 查詢問題
- 明確載入適合需要動態控制載入行為的場景

---

## 3. 資料驗證與設定

### 📝 說明
EF Core 支援使用 Data Annotations 和 Fluent API 進行資料驗證與設定。

### 💻 Data Annotations

```csharp
using System.ComponentModel.DataAnnotations;

public class Student
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "姓名為必填")]
    [MaxLength(50)]
    public string Name { get; set; }
    
    [Range(1, 150, ErrorMessage = "年齡必須在 1-150 之間")]
    public int Age { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
}
```

### 💻 Fluent API 配置

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Student>(entity =>
    {
        entity.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(50);
        
        entity.Property(s => s.Email)
            .HasMaxLength(100);
        
        entity.HasIndex(s => s.Email)
            .IsUnique();
    });
}
```

### 💻 資料播種（Data Seeding）

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Course>().HasData(
        new Course { Id = 1, CourseName = "資料結構", Credits = 3 },
        new Course { Id = 2, CourseName = "演算法", Credits = 3 }
    );
}
```

### 💡 重點提醒
- Data Annotations 適合簡單的驗證需求
- Fluent API 提供更高的靈活性
- 資料播種用於初始化資料庫中的預設資料

---

## 4. Repository Pattern

### 📝 說明
Repository Pattern 是一種設計模式，用於抽象化資料存取邏輯，提升程式碼的可維護性。

### 💻 Repository 介面

```csharp
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
```

### 💻 Repository 實作

```csharp
public class Repository<T> : IRepository<T> where T : class
{
    private readonly SchoolContext _context;
    private readonly DbSet<T> _dbSet;
    
    public Repository(SchoolContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
    
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }
    
    public async Task<T> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }
    
    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }
    
    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
```

### 💡 重點提醒
- Repository Pattern 提供統一的資料存取介面
- 適合中大型專案，提升程式碼的可測試性
- 可與 Unit of Work 模式結合使用

---

## 5. 效能優化

### 📝 說明
效能優化是資料庫應用程式開發中的重要環節，EF Core 提供多種優化策略。

### 💻 AsNoTracking

```csharp
// 只讀查詢，提升效能
var students = await context.Students
    .AsNoTracking()
    .ToListAsync();
```

### 💻 批次操作

```csharp
// 批次新增
context.Students.AddRange(studentList);
await context.SaveChangesAsync();
```

### 💻 查詢優化

```csharp
// 只選取需要的欄位
var studentNames = await context.Students
    .Select(s => s.Name)
    .ToListAsync();
```

### 💡 重點提醒
- 使用 `AsNoTracking` 提升只讀查詢效能
- 批次操作能減少資料庫交互次數
- 查詢時只選取必要的欄位，避免不必要的資料傳輸

---

## 6. 綜合實戰專案

### 📝 專案需求
**學生管理系統**：
1. **學生管理**
   - 新增、修改、刪除學生
   - 查詢學生列表
   - 學生詳細資訊

2. **課程管理**
   - 新增、修改、刪除課程
   - 查詢課程列表

3. **選課管理**
   - 學生選課
   - 退選
   - 查詢學生已選課程
   - 查詢課程選修人數

4. **成績管理**
   - 輸入成績
   - 查詢學生成績單
   - 計算平均分數
   - 成績統計

5. **報表功能**
   - 各科系學生人數統計
   - 各課程平均分數
   - 學生成績排名

### 💻 技術要求
- 使用 EF Core
- 實作 Repository Pattern
- 使用 LINQ 查詢
- 適當的關聯配置
- 資料驗證
- 錯誤處理
- 非同步操作

---

## 📋 重點整理

### ✅ 核心概念
1. **實體關聯** 描述資料表之間的關係
2. **載入策略** 包括預先載入、明確載入、延遲載入
3. **資料驗證** 確保資料完整性
4. **Repository Pattern** 提供統一的資料存取介面
5. **效能優化** 提升應用程式效能

### ✅ 最佳實踐
- ✅ 使用 Fluent API 配置複雜關聯
- ✅ 使用 `AsNoTracking` 提升查詢效能
- ✅ 使用 Repository Pattern 抽象化資料存取邏輯

### ❌ 常見錯誤
- ❌ 忽略 N+1 查詢問題
- ❌ 忘記處理例外情況
- ❌ 查詢時選取過多欄位，導致效能問題

---

## 🎯 練習題

### 📝 練習 1：實體關聯
建立學生與課程的多對多關聯，並查詢每位學生的選課資訊。

### 📝 練習 2：載入策略
比較預先載入、明確載入和延遲載入的效能差異。

### 📝 練習 3：資料驗證
為學生實體新增資料驗證規則，並測試驗證效果。

### 📝 練習 4：Repository Pattern
實作 Repository Pattern，並使用它完成學生管理功能。

### 📝 練習 5：效能優化
優化學生查詢功能，使用 `AsNoTracking` 和批次操作。

---

## 📚 延伸學習

### 下一步學習方向
1. **EF Core 進階功能** - 全文檢索、分區表
2. **Dapper** - 輕量級 ORM
3. **ASP.NET Core** - 使用 EF Core 建立 Web API
4. **資料庫效能調校** - 索引、查詢優化

### 推薦資源
- [Entity Framework Core 文件](https://docs.microsoft.com/ef/core/)
- [Repository Pattern 教學](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design)

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 配置實體關聯
- ✅ 使用適當的載入策略
- ✅ 實作資料驗證
- ✅ 使用 Repository Pattern
- ✅ 優化查詢效能

繼續加油！💪 下一步可以學習 ASP.NET Core，將學生管理系統擴展為 Web 應用程式。