# C# 資料庫連線學習課程大綱（3天）

## 📚 課程概述

本課程專注於 C# 與資料庫的整合，從基礎的 ADO.NET 到現代的 Entity Framework Core，讓您掌握完整的資料庫操作技能。

### 🎯 學習目標
- 理解 C# 資料庫連線的核心概念
- 掌握 ADO.NET 的基本操作
- 學會使用 Entity Framework Core 進行 ORM 開發
- 能夠建立完整的資料庫應用程式

### 📋 適合對象
- 已學習 C# 基礎語法（變數、控制流程、OOP）
- 對 SQL 有基本認識
- 想學習資料庫應用程式開發

### 💻 開發環境
- Visual Studio 2022 或 VS Code
- .NET 6.0 或更新版本
- SQL Server Express 或 SQLite
- SQL Server Management Studio (SSMS) - 可選

---

## 📅 Day 1：ADO.NET 基礎與資料庫連線

### 🌅 上午課程（4小時）

#### 1. 資料庫連線基礎（60分鐘）
- **1.1 ADO.NET 架構介紹**
  - 什麼是 ADO.NET
  - ADO.NET 核心元件
  - 連線提供者（Provider）
  - 命名空間：`System.Data.SqlClient`

- **1.2 連線字串（Connection String）**
  - 連線字串格式
  - Windows 驗證 vs SQL Server 驗證
  - 連線字串的安全存放
  - `appsettings.json` 配置

- **1.3 建立資料庫連線**
  ```csharp
  using System.Data.SqlClient;
  
  string connectionString = "Server=localhost;Database=MyDB;Integrated Security=true;";
  using (SqlConnection connection = new SqlConnection(connectionString))
  {
      connection.Open();
      Console.WriteLine("連線成功！");
  }
  ```

- **實作練習**：建立第一個資料庫連線程式

#### 2. SqlCommand 與查詢執行（90分鐘）
- **2.1 SqlCommand 基礎**
  - `CommandText` 屬性
  - `CommandType` 類型
  - `ExecuteReader()`、`ExecuteScalar()`、`ExecuteNonQuery()`

- **2.2 查詢資料（SELECT）**
  ```csharp
  string query = "SELECT * FROM Students";
  using (SqlCommand command = new SqlCommand(query, connection))
  {
      using (SqlDataReader reader = command.ExecuteReader())
      {
          while (reader.Read())
          {
              Console.WriteLine($"{reader["Name"]}");
          }
      }
  }
  ```

- **2.3 SqlDataReader 資料讀取**
  - 逐行讀取資料
  - 型別安全的存取方法
  - 關閉 Reader 的重要性

- **實作練習**：查詢並顯示學生資料表

#### 3. 資料插入、更新、刪除（90分鐘）
- **3.1 INSERT 操作**
  ```csharp
  string insertQuery = "INSERT INTO Students (Name, Age) VALUES (@Name, @Age)";
  using (SqlCommand command = new SqlCommand(insertQuery, connection))
  {
      command.Parameters.AddWithValue("@Name", "張三");
      command.Parameters.AddWithValue("@Age", 20);
      int rowsAffected = command.ExecuteNonQuery();
  }
  ```

- **3.2 UPDATE 操作**
  - 更新單筆資料
  - 更新多筆資料
  - 檢查影響的行數

- **3.3 DELETE 操作**
  - 刪除資料
  - 安全刪除的考量

- **3.4 參數化查詢**
  - SQL Injection 風險
  - 使用 `SqlParameter`
  - 參數化查詢的優勢

- **實作練習**：建立學生管理 CRUD 基本功能

---

### 🌆 下午課程（4小時）

#### 4. DataSet 與 DataAdapter（90分鐘）
- **4.1 DataSet 架構**
  - DataSet vs DataReader
  - DataTable、DataRow、DataColumn
  - 離線資料處理

- **4.2 SqlDataAdapter 使用**
  ```csharp
  SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Students", connection);
  DataSet dataSet = new DataSet();
  adapter.Fill(dataSet, "Students");
  
  DataTable table = dataSet.Tables["Students"];
  foreach (DataRow row in table.Rows)
  {
      Console.WriteLine(row["Name"]);
  }
  ```

- **4.3 DataAdapter 的 CRUD**
  - `Fill()` 方法
  - `Update()` 方法
  - `CommandBuilder` 自動產生命令

- **實作練習**：使用 DataSet 管理學生資料

#### 5. 交易處理（Transaction）（60分鐘）
- **5.1 交易的概念**
  - ACID 特性
  - 為什麼需要交易
  - 交易的應用場景

- **5.2 SqlTransaction 使用**
  ```csharp
  using (SqlTransaction transaction = connection.BeginTransaction())
  {
      try
      {
          // 執行多個操作
          command1.Transaction = transaction;
          command1.ExecuteNonQuery();
          
          command2.Transaction = transaction;
          command2.ExecuteNonQuery();
          
          transaction.Commit();
      }
      catch
      {
          transaction.Rollback();
          throw;
      }
  }
  ```

- **實作練習**：實作轉帳功能（需要交易）

#### 6. 預存程序（Stored Procedure）（90分鐘）
- **6.1 什麼是預存程序**
  - 預存程序的優勢
  - 建立預存程序（SQL）
  - 輸入/輸出參數

- **6.2 呼叫預存程序**
  ```csharp
  using (SqlCommand command = new SqlCommand("sp_GetStudentById", connection))
  {
      command.CommandType = CommandType.StoredProcedure;
      command.Parameters.AddWithValue("@StudentId", 1);
      
      using (SqlDataReader reader = command.ExecuteReader())
      {
          // 處理結果
      }
  }
  ```

- **6.3 輸出參數處理**
  ```csharp
  SqlParameter outputParam = new SqlParameter("@TotalCount", SqlDbType.Int);
  outputParam.Direction = ParameterDirection.Output;
  command.Parameters.Add(outputParam);
  
  command.ExecuteNonQuery();
  int total = (int)outputParam.Value;
  ```

- **實作練習**：建立並呼叫預存程序

---

### 📝 Day 1 作業與專案
**專案：學生管理系統（ADO.NET 版本）**
- 建立資料庫和資料表
- 實作 CRUD 功能（新增、查詢、更新、刪除學生）
- 使用參數化查詢防止 SQL Injection
- 加入基本的錯誤處理

---

## 📅 Day 2：進階查詢與 Entity Framework 入門

### 🌅 上午課程（4小時）

#### 1. 複雜查詢與關聯（90分鐘）
- **1.1 JOIN 查詢**
  ```csharp
  string query = @"
      SELECT s.Name, c.CourseName, e.Score
      FROM Students s
      INNER JOIN Enrollments e ON s.Id = e.StudentId
      INNER JOIN Courses c ON e.CourseId = c.Id
  ";
  ```

- **1.2 多表關聯查詢**
  - INNER JOIN
  - LEFT JOIN
  - 處理關聯資料

- **1.3 聚合查詢**
  ```csharp
  string query = "SELECT Department, AVG(Score) as AvgScore FROM Students GROUP BY Department";
  ```

- **實作練習**：查詢學生選課成績

#### 2. 非同步資料庫操作（60分鐘）
- **2.1 為什麼需要非同步**
  - 同步 vs 非同步
  - UI 凍結問題
  - 效能考量

- **2.2 async/await 與資料庫**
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

- **實作練習**：改寫 Day 1 專案為非同步版本

#### 3. Entity Framework Core 簡介（90分鐘）
- **3.1 ORM 概念**
  - 什麼是 ORM
  - ORM 的優缺點
  - EF Core vs ADO.NET

- **3.2 安裝 Entity Framework Core**
  ```bash
  dotnet add package Microsoft.EntityFrameworkCore.SqlServer
  dotnet add package Microsoft.EntityFrameworkCore.Tools
  ```

- **3.3 建立第一個 DbContext**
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

- **3.4 定義實體類別（Entity）**
  ```csharp
  public class Student
  {
      public int Id { get; set; }
      public string Name { get; set; }
      public int Age { get; set; }
      public string Department { get; set; }
  }
  ```

- **實作練習**：建立 DbContext 和實體類別

---

### 🌆 下午課程（4小時）

#### 4. EF Core 基本 CRUD（120分鐘）
- **4.1 查詢資料**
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

- **4.2 新增資料**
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

- **4.3 更新資料**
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

- **4.4 刪除資料**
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

- **實作練習**：使用 EF Core 實作 CRUD

#### 5. LINQ to Entities（90分鐘）
- **5.1 基本 LINQ 查詢**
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

- **5.2 複雜查詢**
  - 分組查詢（GroupBy）
  - 聚合函數（Count, Sum, Average）
  - 分頁查詢（Skip, Take）

- **5.3 延遲執行 vs 立即執行**
  ```csharp
  // 延遲執行
  var query = context.Students.Where(s => s.Age > 20);
  
  // 立即執行
  var list = context.Students.Where(s => s.Age > 20).ToList();
  ```

- **實作練習**：使用 LINQ 進行複雜查詢

#### 6. Code First 遷移（Migration）（60分鐘）
- **6.1 Code First 概念**
  - Code First vs Database First
  - 遷移的用途

- **6.2 建立和執行遷移**
  ```bash
  # 建立遷移
  dotnet ef migrations add InitialCreate
  
  # 更新資料庫
  dotnet ef database update
  ```

- **6.3 修改資料模型**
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
  dotnet ef migrations add AddEmailToStudent
  dotnet ef database update
  ```

- **實作練習**：建立遷移並更新資料庫

---

### 📝 Day 2 作業與專案
**專案：學生選課系統（EF Core 版本）**
- 使用 EF Core 建立 DbContext
- 定義 Student、Course、Enrollment 實體
- 實作查詢學生選課資料
- 實作新增選課記錄
- 使用 LINQ 查詢統計資訊

---

## 📅 Day 3：Entity Framework 進階與實戰專案

### 🌅 上午課程（4小時）

#### 1. 實體關聯（Relationships）（120分鐘）
- **1.1 一對多關聯**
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

- **1.2 多對多關聯**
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

- **1.3 Fluent API 配置關聯**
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

- **實作練習**：建立學生-課程多對多關聯

#### 2. 預先載入與延遲載入（90分鐘）
- **2.1 預先載入（Eager Loading）**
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

- **2.2 明確載入（Explicit Loading）**
  ```csharp
  var student = context.Students.Find(1);
  
  context.Entry(student)
      .Collection(s => s.Enrollments)
      .Load();
  ```

- **2.3 延遲載入（Lazy Loading）**
  ```csharp
  // 安裝套件
  dotnet add package Microsoft.EntityFrameworkCore.Proxies
  
  // 啟用延遲載入
  optionsBuilder.UseLazyLoadingProxies()
                .UseSqlServer(connectionString);
  
  // 導覽屬性需要 virtual
  public virtual List<Enrollment> Enrollments { get; set; }
  ```

- **2.4 N+1 查詢問題**
  - 問題說明
  - 如何避免

- **實作練習**：比較不同載入策略的效能

---

### 🌆 下午課程（4小時）

#### 3. 資料驗證與設定（90分鐘）
- **3.1 Data Annotations**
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

- **3.2 Fluent API 配置**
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

- **3.3 資料播種（Data Seeding）**
  ```csharp
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
      modelBuilder.Entity<Course>().HasData(
          new Course { Id = 1, CourseName = "資料結構", Credits = 3 },
          new Course { Id = 2, CourseName = "演算法", Credits = 3 }
      );
  }
  ```

- **實作練習**：加入資料驗證和初始資料

#### 4. Repository Pattern（60分鐘）
- **4.1 Repository Pattern 概念**
  - 為什麼需要 Repository
  - 抽象化資料存取

- **4.2 實作 Generic Repository**
  ```csharp
  public interface IRepository<T> where T : class
  {
      Task<IEnumerable<T>> GetAllAsync();
      Task<T> GetByIdAsync(int id);
      Task AddAsync(T entity);
      Task UpdateAsync(T entity);
      Task DeleteAsync(int id);
  }
  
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
      
      // ... 其他方法
  }
  ```

- **實作練習**：實作 Repository Pattern

#### 5. 效能優化（60分鐘）
- **5.1 AsNoTracking**
  ```csharp
  // 只讀查詢，提升效能
  var students = await context.Students
      .AsNoTracking()
      .ToListAsync();
  ```

- **5.2 批次操作**
  ```csharp
  // 批次新增
  context.Students.AddRange(studentList);
  await context.SaveChangesAsync();
  ```

- **5.3 查詢優化**
  - 只選取需要的欄位
  - 適當使用索引
  - 避免 N+1 問題

- **5.4 連線池管理**
  - 連線池概念
  - 最佳實踐

- **實作練習**：優化查詢效能

#### 6. 綜合實戰專案（90分鐘）
**專案：完整的學生管理系統**

專案需求：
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

**技術要求**：
- 使用 EF Core
- 實作 Repository Pattern
- 使用 LINQ 查詢
- 適當的關聯配置
- 資料驗證
- 錯誤處理
- 非同步操作

---

### 📝 Day 3 最終專案
**完成學生管理系統並加入進階功能**
- 使用者介面（Console 或 WPF/WinForms）
- 完整的 CRUD 功能
- 複雜的查詢和統計
- 匯出報表（CSV 或 Excel）
- 完整的錯誤處理和日誌

---

## 📚 補充資源

### 推薦學習資源
1. **官方文件**
   - [Entity Framework Core 文件](https://docs.microsoft.com/ef/core/)
   - [ADO.NET 文件](https://docs.microsoft.com/dotnet/framework/data/adonet/)

2. **練習資料庫**
   - AdventureWorks
   - Northwind
   - 自建學校管理系統資料庫

3. **進階主題**
   - Dapper（輕量級 ORM）
   - 資料庫效能調校
   - 資料庫設計模式
   - 微服務架構中的資料庫

### 常見問題與除錯
1. **連線字串錯誤**
2. **SQL Injection 防護**
3. **記憶體洩漏（未關閉連線）**
4. **交易死鎖**
5. **EF Core 追蹤問題**

---

## 🎯 課程總結

### 知識檢核清單
- [ ] 能夠建立資料庫連線
- [ ] 能夠執行 CRUD 操作（ADO.NET）
- [ ] 理解參數化查詢
- [ ] 能夠使用交易處理
- [ ] 能夠呼叫預存程序
- [ ] 能夠使用 Entity Framework Core
- [ ] 能夠配置實體關聯
- [ ] 能夠使用 LINQ to Entities
- [ ] 理解 Repository Pattern
- [ ] 能夠進行效能優化

### 建議後續學習
1. **ASP.NET Core Web API** - 建立 RESTful API
2. **Blazor** - 現代化 Web 應用程式
3. **微服務架構** - 分散式系統資料庫設計
4. **NoSQL 資料庫** - MongoDB、Redis 等
5. **資料庫進階主題** - 索引優化、查詢計畫分析

---

## 💡 實用範例程式碼庫

課程中所有範例程式碼將包含：

### ADO.NET 範例
- `01_BasicConnection.cs` - 基本連線
- `02_CRUD_Operations.cs` - CRUD 操作
- `03_DataSet_Example.cs` - DataSet 使用
- `04_Transaction_Example.cs` - 交易處理
- `05_StoredProcedure.cs` - 預存程序

### Entity Framework Core 範例
- `06_EF_DbContext.cs` - DbContext 設定
- `07_EF_CRUD.cs` - EF Core CRUD
- `08_EF_Relationships.cs` - 關聯配置
- `09_EF_LINQ.cs` - LINQ 查詢
- `10_Repository_Pattern.cs` - Repository 實作

### 完整專案
- `StudentManagementSystem/` - 學生管理系統完整專案

---

## 🎓 課程認證

完成以下項目可獲得課程完成證明：
- ✅ 完成所有實作練習
- ✅ 通過每日測驗（80分以上）
- ✅ 完成最終專案
- ✅ 程式碼符合最佳實踐

祝學習順利！💪
