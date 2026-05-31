# 進階查詢與 Entity Framework 入門 - 學習文件

## 📚 課程概述
本文件將引導您學習進階的 SQL 查詢技術以及 Entity Framework Core 的基礎知識。透過實際範例，您將了解如何使用 LINQ 和 EF Core 進行資料庫操作。

---

## 📖 目錄
1. [複雜查詢與關聯](#1-複雜查詢與關聯)
2. [非同步資料庫操作](#2-非同步資料庫操作)
3. [Entity Framework Core 簡介](#3-entity-framework-core-簡介)
4. [EF Core 基本 CRUD](#4-ef-core-基本-crud)
5. [LINQ to Entities](#5-linq-to-entities)
6. [Code First 遷移](#6-code-first-遷移)
7. [重點整理](#-重點整理)
8. [練習題](#-練習題)

---

## 1. 複雜查詢與關聯

### 📝 說明
在資料庫中，複雜查詢通常涉及多表關聯（JOIN）、聚合函數（如 AVG、SUM）以及分組查詢（GROUP BY）。

### 💻 JOIN 查詢範例

```csharp
string query = @"
    SELECT s.Name, c.CourseName, e.Score
    FROM Students s
    INNER JOIN Enrollments e ON s.Id = e.StudentId
    INNER JOIN Courses c ON e.CourseId = c.Id
";
```

### 💻 聚合查詢範例

```csharp
string query = "SELECT Department, AVG(Score) as AvgScore FROM Students GROUP BY Department";
```

### 💡 重點提醒
- INNER JOIN 用於取得兩表中匹配的資料
- LEFT JOIN 可取得左表中所有資料，即使右表無匹配
- 聚合函數（如 COUNT, AVG, SUM）用於統計資料

---

## 2. 非同步資料庫操作

### 📝 說明
非同步操作（async/await）能提升應用程式效能，避免 UI 凍結。

### 💻 非同步查詢範例

```csharp
public async Task<List<Student>> GetStudentsAsync()
{
    List<Student> students = new List<Student>();
    
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        await connection.OpenAsync();
        
        string query = "SELECT * FROM Students";
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            using (SqlDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    students.Add(new Student
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }
        }
    }
    
    return students;
}
```

### 💡 重點提醒
- 使用 `async/await` 實現非同步操作
- 非同步方法名稱建議以 `Async` 結尾
- 非同步操作能提升效能，特別是在 I/O 密集型應用中

---

## 3. Entity Framework Core 簡介

### 📝 說明
Entity Framework Core（EF Core）是一個現代化的 ORM（物件關聯映射）框架，能讓開發者以物件的方式操作資料庫。

### 💻 安裝 EF Core

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 💻 建立 DbContext

```csharp
public class SchoolContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=SchoolDB;Integrated Security=true;");
    }
}
```

### 💻 定義實體類別

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }
}
```

### 💡 重點提醒
- EF Core 支援多種資料庫（SQL Server, SQLite, PostgreSQL 等）
- DbContext 是資料庫操作的核心
- 實體類別對應資料庫中的資料表

---

## 4. EF Core 基本 CRUD

### 📝 說明
EF Core 提供簡單的 API 來執行 CRUD 操作。

### 💻 查詢資料

```csharp
using (var context = new SchoolContext())
{
    // 查詢所有
    var students = context.Students.ToList();
    
    // 條件查詢
    var csStudents = context.Students
        .Where(s => s.Department == "資訊工程")
        .ToList();
    
    // 單筆查詢
    var student = context.Students.Find(1);
}
```

### 💻 新增資料

```csharp
using (var context = new SchoolContext())
{
    var student = new Student
    {
        Name = "李四",
        Age = 21,
        Department = "電機工程"
    };
    
    context.Students.Add(student);
    context.SaveChanges();
}
```

### 💻 更新資料

```csharp
using (var context = new SchoolContext())
{
    var student = context.Students.Find(1);
    if (student != null)
    {
        student.Age = 22;
        context.SaveChanges();
    }
}
```

### 💻 刪除資料

```csharp
using (var context = new SchoolContext())
{
    var student = context.Students.Find(1);
    if (student != null)
    {
        context.Students.Remove(student);
        context.SaveChanges();
    }
}
```

### 💡 重點提醒
- `Add` 用於新增資料
- `Find` 用於根據主鍵查詢資料
- `Remove` 用於刪除資料
- `SaveChanges` 提交所有變更

---

## 5. LINQ to Entities

### 📝 說明
LINQ（Language Integrated Query）是一種查詢語言，能讓開發者以直觀的方式查詢資料。

### 💻 基本 LINQ 查詢

```csharp
// 方法語法
var result = context.Students
    .Where(s => s.Age >= 20)
    .OrderBy(s => s.Name)
    .Select(s => new { s.Name, s.Age })
    .ToList();

// 查詢語法
var result2 = (from s in context.Students
               where s.Age >= 20
               orderby s.Name
               select new { s.Name, s.Age }).ToList();
```

### 💻 複雜查詢

```csharp
// 分組查詢
var grouped = context.Students
    .GroupBy(s => s.Department)
    .Select(g => new { Department = g.Key, Count = g.Count() })
    .ToList();

// 分頁查詢
var paged = context.Students
    .OrderBy(s => s.Id)
    .Skip(10)
    .Take(10)
    .ToList();
```

### 💡 重點提醒
- LINQ 支援方法語法和查詢語法
- 延遲執行：查詢僅在 `ToList` 等方法被呼叫時執行
- 支援分組、聚合、分頁等操作

---

## 6. Code First 遷移

### 📝 說明
Code First 是 EF Core 的一種開發模式，允許開發者以程式碼定義資料模型，並自動生成資料庫。

### 💻 建立遷移

```bash
# 建立遷移
> dotnet ef migrations add InitialCreate

# 更新資料庫
> dotnet ef database update
```

### 💻 修改資料模型

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }
    public string Email { get; set; }  // 新增欄位
}
```

```bash
# 新增遷移
> dotnet ef migrations add AddEmailToStudent

# 更新資料庫
> dotnet ef database update
```

### 💡 重點提醒
- Code First 適合從零開始的專案
- 每次修改資料模型後需建立新的遷移
- 遷移檔案記錄了資料庫的變更歷史

---

## 📋 重點整理

### ✅ 核心概念
1. **JOIN 查詢** 用於多表關聯
2. **非同步操作** 提升效能，避免 UI 凍結
3. **EF Core** 是現代化的 ORM 框架
4. **LINQ** 提供直觀的查詢語法
5. **Code First** 允許以程式碼定義資料模型

### ✅ 最佳實踐
- ✅ 使用 LINQ 替代手寫 SQL
- ✅ 使用非同步操作處理 I/O 密集型任務
- ✅ 定期更新遷移，保持資料庫與程式碼同步

### ❌ 常見錯誤
- ❌ 忘記呼叫 `SaveChanges` 提交變更
- ❌ 忘記執行遷移更新資料庫
- ❌ 忽略延遲執行的特性，導致效能問題

---

## 🎯 練習題

### 📝 練習 1：JOIN 查詢
撰寫一個程式，查詢每位學生的選課成績，並顯示學生姓名、課程名稱和分數。

### 📝 練習 2：非同步操作
將 Day 1 的學生管理系統改寫為非同步版本。

### 📝 練習 3：EF Core CRUD
使用 EF Core 實作以下功能：
1. 新增學生
2. 查詢所有學生
3. 更新學生的 Email
4. 刪除學生

### 📝 練習 4：LINQ 查詢
使用 LINQ 查詢以下資訊：
1. 每個系所的學生人數
2. 年齡大於 20 的學生列表
3. 學生的分頁結果（每頁 10 筆）

### 📝 練習 5：Code First 遷移
1. 定義 Student 和 Course 實體
2. 建立遷移並生成資料庫
3. 新增 Email 欄位，並更新資料庫

---

## 📚 延伸學習

### 下一步學習方向
1. **EF Core 進階功能** - 關聯配置、資料驗證
2. **Dapper** - 輕量級 ORM
3. **效能優化** - AsNoTracking、批次操作
4. **ASP.NET Core** - 使用 EF Core 建立 Web API

### 推薦資源
- [Entity Framework Core 文件](https://docs.microsoft.com/ef/core/)
- [LINQ 教學](https://learn.microsoft.com/dotnet/csharp/programming-guide/concepts/linq/)

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 使用 JOIN 查詢多表資料
- ✅ 使用非同步操作提升效能
- ✅ 使用 EF Core 實作 CRUD
- ✅ 使用 LINQ 查詢資料
- ✅ 使用 Code First 定義資料模型

繼續加油！💪 下一步可以學習 EF Core 的進階功能，打造更強大的資料庫應用程式。