# Day 3：Entity Framework Core 進階與關聯

## 1. 實體關聯 (Relationships)

在關聯式資料庫中，資料表之間通常存在關聯。EF Core 允許我們在實體類別中定義這些關聯。

### 1.1 一對多 (One-to-Many)
這是最常見的關聯。例如：一個學生 (Student) 可以有多個選課記錄 (Enrollment)。

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    // 導覽屬性 (Navigation Property)
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class Enrollment
{
    public int Id { get; set; }
    public string CourseName { get; set; }
    
    // 外鍵 (Foreign Key)
    public int StudentId { get; set; }
    
    // 導覽屬性
    public Student Student { get; set; }
}
```

### 1.2 多對多 (Many-to-Many)
例如：一個學生可以修多門課，一門課也可以有多個學生。
*在 EF Core 5.0 之後，可以直接定義多對多，不需要手動建立中間表實體。*

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Course> Courses { get; set; } = new List<Course>();
}

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public List<Student> Students { get; set; } = new List<Student>();
}
```

---

## 2. 載入關聯資料 (Loading Related Data)

當你查詢主實體時，EF Core 預設**不會**載入關聯的資料。你需要明確指定。

### 2.1 預先載入 (Eager Loading) - 使用 `Include`
這是最常用的方式，在查詢時一次把資料抓回來。

```csharp
using Microsoft.EntityFrameworkCore; // 必須引用

var students = context.Students
                      .Include(s => s.Enrollments) // 載入 Enrollments
                      .ToList();

foreach (var s in students)
{
    Console.WriteLine($"學生: {s.Name}");
    foreach (var e in s.Enrollments)
    {
        Console.WriteLine($"  - 課程: {e.CourseName}");
    }
}
```

### 2.2 延遲載入 (Lazy Loading)
只有在存取導覽屬性時，才去資料庫查詢。
*需安裝 `Microsoft.EntityFrameworkCore.Proxies` 套件並設定 `UseLazyLoadingProxies()`，且屬性需設為 `virtual`。*

**注意**：延遲載入容易造成 **N+1 查詢問題**（查詢 1 次主表，N 筆資料又各查詢 1 次關聯表），導致效能低落，請謹慎使用。

---

## 3. 資料驗證 (Data Annotations)

使用 `System.ComponentModel.DataAnnotations` 命名空間下的屬性來設定欄位限制。

```csharp
using System.ComponentModel.DataAnnotations;

public class Student
{
    public int Id { get; set; }

    [Required] // 必填
    [MaxLength(50)] // 最大長度 50
    public string Name { get; set; }

    [Range(18, 100)] // 範圍限制
    public int Age { get; set; }
    
    [EmailAddress] // Email 格式檢查
    public string Email { get; set; }
}
```

---

## 4. Repository Pattern (倉儲模式)

Repository Pattern 是一種設計模式，用來將資料存取邏輯與商業邏輯分離。

### 4.1 定義介面 (Interface)
```csharp
public interface IRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    void Save();
}
```

### 4.2 實作 Repository
```csharp
public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly SchoolContext _context;
    private readonly DbSet<T> _table;

    public GenericRepository(SchoolContext context)
    {
        _context = context;
        _table = _context.Set<T>();
    }

    public IEnumerable<T> GetAll() => _table.ToList();
    public T GetById(int id) => _table.Find(id);
    public void Add(T entity) => _table.Add(entity);
    public void Update(T entity) => _table.Update(entity); // 或 _context.Entry(entity).State = EntityState.Modified;
    public void Delete(int id)
    {
        T existing = _table.Find(id);
        if (existing != null) _table.Remove(existing);
    }
    public void Save() => _context.SaveChanges();
}
```

### 4.3 使用方式
```csharp
using (var context = new SchoolContext())
{
    var studentRepo = new GenericRepository<Student>(context);
    
    // 新增
    studentRepo.Add(new Student { Name = "Alice", Age = 22 });
    studentRepo.Save();
    
    // 查詢
    var allStudents = studentRepo.GetAll();
}
```

---

## 5. 效能優化技巧

1.  **AsNoTracking()**：
    如果查詢出來的資料只是為了顯示，不會進行修改，請使用 `.AsNoTracking()`。這會關閉 EF Core 的變更追蹤，大幅提升查詢效能。
    ```csharp
    var students = context.Students.AsNoTracking().ToList();
    ```

2.  **只查詢需要的欄位 (Select)**：
    不要總是 `SELECT *`，只選取需要的屬性。
    ```csharp
    var names = context.Students.Select(s => s.Name).ToList();
    ```

3.  **批次操作**：
    盡量累積多個變更後，再一次呼叫 `SaveChanges()`，而不是每改一筆就存一次。

---

## 6. 綜合實戰專案：學生管理系統 (完整版)

請整合這三天所學，完成一個具備以下功能的系統：

### 系統需求
1.  **資料庫**：使用 Code First 建立包含 `Student`, `Course`, `Enrollment` (關聯表) 的資料庫。
2.  **架構**：使用 Repository Pattern。
3.  **功能**：
    *   新增學生、新增課程。
    *   學生選課 (建立 Enrollment)。
    *   查詢某位學生的所有選課及成績 (使用 Include)。
    *   統計每門課的平均分數 (使用 LINQ GroupBy)。
    *   列出所有成績不及格 (< 60) 的學生名單。

### 範例程式碼結構
```text
Project/
├── Models/
│   ├── Student.cs
│   ├── Course.cs
│   └── Enrollment.cs
├── Data/
│   ├── SchoolContext.cs
│   └── Repositories/
│       ├── IRepository.cs
│       └── GenericRepository.cs
└── Program.cs (主程式邏輯)
```

---
**恭喜！** 您已完成 3 天的 C# 資料庫連線課程。從 ADO.NET 的底層操作，到 EF Core 的高階應用，您現在應該具備開發資料庫應用程式的堅實基礎。
