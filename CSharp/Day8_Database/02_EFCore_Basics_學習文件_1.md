# Day 2：Entity Framework Core 基礎與進階查詢

## 1. 進階 ADO.NET 與非同步操作

在進入 Entity Framework Core 之前，我們先補充一些 ADO.NET 的進階技巧，特別是非同步操作，這在現代 Web 開發中至關重要。

### 1.1 非同步資料庫操作 (Async/Await)
為了避免資料庫操作阻塞主執行緒（特別是在 UI 應用程式或高併發 Web API 中），應使用 `Async` 結尾的方法。

```csharp
using System.Data.SqlClient;
using System.Threading.Tasks;

public async Task<List<string>> GetStudentNamesAsync(string connString)
{
    var names = new List<string>();
    
    using (SqlConnection conn = new SqlConnection(connString))
    {
        // 1. 非同步開啟連線
        await conn.OpenAsync();
        
        string sql = "SELECT Name FROM Students";
        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            // 2. 非同步執行查詢
            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
            {
                // 3. 非同步讀取資料
                while (await reader.ReadAsync())
                {
                    names.Add(reader["Name"].ToString());
                }
            }
        }
    }
    return names;
}
```

---

## 2. Entity Framework Core (EF Core) 簡介

### 什麼是 ORM？
**ORM (Object-Relational Mapper)** 是一種技術，讓開發者可以使用物件導向程式語言（如 C#）來操作關聯式資料庫，而不需要撰寫大量的 SQL 語句。

*   **資料表 (Table)** ➜ **類別 (Class)**
*   **資料列 (Row)** ➜ **物件 (Object)**
*   **欄位 (Column)** ➜ **屬性 (Property)**

### EF Core 優點
*   **生產力高**：自動產生 SQL，減少重複程式碼。
*   **強型別**：編譯時期檢查，減少字串拼寫錯誤。
*   **跨資料庫**：更換資料庫（如從 SQL Server 換到 SQLite）只需修改設定，不需重寫 SQL。

---

## 3. 環境建置與安裝

### 3.1 安裝 NuGet 套件
在專案中執行以下指令安裝必要的套件：

```bash
# 安裝 SQL Server 提供者
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

# 安裝工具 (用於執行 Migration 指令)
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

### 3.2 建立實體類別 (Entity)
定義對應到資料庫資料表的類別。

```csharp
public class Student
{
    public int Id { get; set; } // 預設主鍵 (因為名稱為 Id)
    public string Name { get; set; }
    public int Age { get; set; }
    public string Department { get; set; }
}
```

### 3.3 建立 DbContext
`DbContext` 是 EF Core 與資料庫溝通的核心類別。

```csharp
using Microsoft.EntityFrameworkCore;

public class SchoolContext : DbContext
{
    // DbSet 代表資料表
    public DbSet<Student> Students { get; set; }

    // 設定資料庫連線
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // 實際專案中，連線字串應從設定檔讀取
        optionsBuilder.UseSqlServer("Server=.;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
```

---

## 4. Code First Migrations (資料庫遷移)

Code First 模式允許我們先寫程式碼（Class），再由 EF Core 自動建立或更新資料庫結構。

### 常用指令 (在套件管理器主控台或終端機執行)

1.  **建立遷移 (Add-Migration)**：
    當你修改了 Entity 類別後，建立一個遷移檔案來描述變更。
    ```bash
    dotnet ef migrations add InitialCreate
    ```

2.  **更新資料庫 (Update-Database)**：
    將遷移應用到實際的資料庫中。
    ```bash
    dotnet ef database update
    ```

---

## 5. EF Core 基本 CRUD 操作

### 5.1 新增 (Create)
```csharp
using (var context = new SchoolContext())
{
    var newStudent = new Student { Name = "John", Age = 20, Department = "CS" };
    
    context.Students.Add(newStudent); // 加入追蹤
    context.SaveChanges(); // 產生 INSERT SQL 並執行
    
    Console.WriteLine($"新增成功，ID: {newStudent.Id}"); // ID 會自動填回
}
```

### 5.2 查詢 (Read) - 使用 LINQ
```csharp
using (var context = new SchoolContext())
{
    // 查詢所有學生
    var allStudents = context.Students.ToList();

    // 條件查詢 (Where)
    var csStudents = context.Students
                            .Where(s => s.Department == "CS")
                            .OrderBy(s => s.Age)
                            .ToList();

    // 查詢單筆 (Find - 依主鍵)
    var student = context.Students.Find(1);
    
    // 查詢單筆 (FirstOrDefault - 依條件)
    var studentByName = context.Students.FirstOrDefault(s => s.Name == "John");
}
```

### 5.3 更新 (Update)
先查詢出來，修改屬性，再儲存。EF Core 會自動偵測變更。

```csharp
using (var context = new SchoolContext())
{
    var student = context.Students.Find(1);
    if (student != null)
    {
        student.Age = 21; // 修改屬性
        context.SaveChanges(); // 產生 UPDATE SQL
    }
}
```

### 5.4 刪除 (Delete)
先查詢出來，標記為刪除，再儲存。

```csharp
using (var context = new SchoolContext())
{
    var student = context.Students.Find(1);
    if (student != null)
    {
        context.Students.Remove(student); // 標記刪除
        context.SaveChanges(); // 產生 DELETE SQL
    }
}
```

---

## 6. LINQ to Entities 進階查詢

EF Core 強大的地方在於可以使用 LINQ 進行複雜查詢，這些 LINQ 會被翻譯成 SQL 執行。

### 投影 (Select) - 只查詢需要的欄位
```csharp
var studentNames = context.Students
                          .Where(s => s.Age > 18)
                          .Select(s => new { s.Name, s.Department }) // 匿名型別
                          .ToList();
```

### 分頁 (Skip / Take)
```csharp
int pageNumber = 1;
int pageSize = 10;

var pagedData = context.Students
                       .OrderBy(s => s.Id) // 分頁前務必排序
                       .Skip((pageNumber - 1) * pageSize)
                       .Take(pageSize)
                       .ToList();
```

### 聚合函數 (Count, Sum, Max)
```csharp
int count = context.Students.Count();
double avgAge = context.Students.Average(s => s.Age);
```

---

## 7. 練習題：學生選課系統 (EF Core 版)

請建立一個新的 Console 專案，並完成以下任務：

1.  **建立模型**：
    *   `Student`: Id, Name, DateOfBirth
    *   `Course`: Id, Title, Credits
2.  **設定 DbContext**：設定 SQL Server 連線。
3.  **執行遷移**：產生資料庫。
4.  **資料初始化 (Seeding)**：在程式啟動時，如果資料庫是空的，自動寫入 3 門課程和 5 位學生。
5.  **功能實作**：
    *   列出所有課程。
    *   新增一位學生。
    *   修改某位學生的名字。
    *   刪除一位學生。

---
**下一步**：熟悉 EF Core 基礎後，Day 3 將深入探討 **資料表關聯 (Relationships)** 與 **效能優化**。
