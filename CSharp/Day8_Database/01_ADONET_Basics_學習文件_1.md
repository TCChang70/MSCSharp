# Day 1：ADO.NET 基礎與資料庫連線學習文件

## 1. ADO.NET 簡介

ADO.NET 是 .NET Framework 中用於資料存取的一組類別庫。它提供了與資料來源（如 SQL Server、Oracle、XML 等）進行互動的一致性存取模式。雖然現代開發常使用 ORM（如 Entity Framework），但理解 ADO.NET 對於掌握底層運作及處理高效能需求至關重要。

### 核心元件
ADO.NET 主要包含以下幾個核心物件（以 SQL Server 為例）：

| 物件 | 類別名稱 (`System.Data.SqlClient`) | 描述 |
| :--- | :--- | :--- |
| **Connection** | `SqlConnection` | 建立與資料庫的連線通道。 |
| **Command** | `SqlCommand` | 對資料庫執行 SQL 指令（查詢、新增、修改、刪除）。 |
| **DataReader** | `SqlDataReader` | 提供唯讀、順向（Forward-only）的資料串流讀取方式，效能極佳。 |
| **DataAdapter** | `SqlDataAdapter` | 用於填入 `DataSet` 或 `DataTable` 的橋樑（離線模式）。 |

---

## 2. 建立資料庫連線 (SqlConnection)

### 連線字串 (Connection String)
連線字串包含了連線所需的資訊，如伺服器位置、資料庫名稱、驗證方式等。

```csharp
// 標準 SQL Server 連線字串範例
string connectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";

// 使用 Windows 驗證 (Trusted_Connection=True)
string connectionString = "Server=localhost;Database=TestDB;Trusted_Connection=True;TrustServerCertificate=True;";
```

### 使用 `using` 陳述式管理資源
資料庫連線是昂貴的資源，務必確保在使用後關閉。使用 `using` 區塊可以確保即使發生例外，連線也會自動關閉（Dispose）。

```csharp
using System.Data.SqlClient;

string connString = "Server=.;Database=TestDB;Trusted_Connection=True;TrustServerCertificate=True;";

try 
{
    using (SqlConnection conn = new SqlConnection(connString))
    {
        conn.Open(); // 開啟連線
        Console.WriteLine("資料庫連線成功！");
        // 執行資料庫操作...
    } // 離開區塊時自動呼叫 conn.Close() 和 conn.Dispose()
}
catch (Exception ex)
{
    Console.WriteLine($"連線失敗: {ex.Message}");
}
```

---

## 3. 執行 SQL 命令 (SqlCommand)

`SqlCommand` 用於執行 SQL 語句。根據操作類型，有三種主要執行方法：

### 3.1 ExecuteNonQuery (新增、修改、刪除)
用於執行不回傳資料列的指令（INSERT, UPDATE, DELETE）。回傳值為**受影響的資料列數 (int)**。

```csharp
string sql = "INSERT INTO Students (Name, Age) VALUES ('Alice', 20)";

using (SqlConnection conn = new SqlConnection(connString))
{
    SqlCommand cmd = new SqlCommand(sql, conn);
    conn.Open();
    int rowsAffected = cmd.ExecuteNonQuery();
    Console.WriteLine($"已新增 {rowsAffected} 筆資料");
}
```

### 3.2 ExecuteScalar (查詢單一值)
用於查詢單一結果（如 `COUNT`, `SUM`, 或查詢單一欄位）。回傳值為 `object`，需自行轉型。

```csharp
string sql = "SELECT COUNT(*) FROM Students";

using (SqlConnection conn = new SqlConnection(connString))
{
    SqlCommand cmd = new SqlCommand(sql, conn);
    conn.Open();
    int count = (int)cmd.ExecuteScalar();
    Console.WriteLine($"學生總數: {count}");
}
```

### 3.3 ExecuteReader (查詢多筆資料)
用於 `SELECT` 查詢，回傳 `SqlDataReader` 物件以逐行讀取資料。

```csharp
string sql = "SELECT Id, Name, Age FROM Students";

using (SqlConnection conn = new SqlConnection(connString))
{
    SqlCommand cmd = new SqlCommand(sql, conn);
    conn.Open();
    
    using (SqlDataReader reader = cmd.ExecuteReader())
    {
        while (reader.Read()) // 逐行讀取
        {
            // 使用索引或欄位名稱讀取
            int id = (int)reader["Id"]; // 或 reader.GetInt32(0)
            string name = (string)reader["Name"]; // 或 reader.GetString(1)
            int age = (int)reader["Age"];
            
            Console.WriteLine($"ID: {id}, Name: {name}, Age: {age}");
        }
    }
}
```

---

## 4. 參數化查詢 (Parameterized Queries) - 重要！

**永遠不要**使用字串串接來建立 SQL 指令，這會導致 **SQL Injection (資料隱碼攻擊)**。請務必使用參數化查詢。

### ❌ 錯誤示範 (危險)
```csharp
string name = "'; DROP TABLE Students; --"; 
string sql = "SELECT * FROM Students WHERE Name = '" + name + "'"; // 極度危險！
```

### ✅ 正確示範 (安全)
使用 `@參數名稱` 並透過 `cmd.Parameters.AddWithValue` 加入值。

```csharp
string inputName = "Alice";
string sql = "SELECT * FROM Students WHERE Name = @Name";

using (SqlConnection conn = new SqlConnection(connString))
{
    SqlCommand cmd = new SqlCommand(sql, conn);
    
    // 加入參數
    cmd.Parameters.AddWithValue("@Name", inputName);
    // 或者更嚴謹的寫法：
    // cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = inputName;

    conn.Open();
    using (SqlDataReader reader = cmd.ExecuteReader())
    {
        while (reader.Read())
        {
            Console.WriteLine($"Found: {reader["Name"]}");
        }
    }
}
```

---

## 5. 完整實作範例：學生管理系統 (Console版)

以下是一個整合了 CRUD 功能的簡單類別範例。

```csharp
using System;
using System.Data;
using System.Data.SqlClient;

public class StudentRepository
{
    private readonly string _connString;

    public StudentRepository(string connString)
    {
        _connString = connString;
    }

    // Create
    public void AddStudent(string name, int age)
    {
        string sql = "INSERT INTO Students (Name, Age) VALUES (@Name, @Age)";
        
        using (SqlConnection conn = new SqlConnection(_connString))
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Age", age);
            
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Read
    public void GetAllStudents()
    {
        string sql = "SELECT Id, Name, Age FROM Students";
        
        using (SqlConnection conn = new SqlConnection(_connString))
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine("--- 學生列表 ---");
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["Id"]}, Name: {reader["Name"]}, Age: {reader["Age"]}");
                }
            }
        }
    }

    // Update
    public void UpdateStudentAge(int id, int newAge)
    {
        string sql = "UPDATE Students SET Age = @Age WHERE Id = @Id";
        
        using (SqlConnection conn = new SqlConnection(_connString))
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Age", newAge);
            cmd.Parameters.AddWithValue("@Id", id);
            
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows == 0) Console.WriteLine("找不到指定 ID 的學生。");
        }
    }

    // Delete
    public void DeleteStudent(int id)
    {
        string sql = "DELETE FROM Students WHERE Id = @Id";
        
        using (SqlConnection conn = new SqlConnection(_connString))
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
```

---

## 6. 最佳實踐 (Best Practices)

1.  **總是使用 `using` 區塊**：確保 `SqlConnection`、`SqlCommand` 和 `SqlDataReader` 正確釋放資源。
2.  **使用參數化查詢**：防止 SQL Injection 攻擊。
3.  **連線字串管理**：不要將連線字串寫死在程式碼中，應存放在設定檔（如 `appsettings.json` 或環境變數）。
4.  **例外處理**：使用 `try-catch` 捕捉 `SqlException` 以處理連線失敗或 SQL 語法錯誤。
5.  **最小權限原則**：資料庫帳號應只給予執行所需操作的最小權限。

---

## 7. 練習題

1.  **建立資料表**：在您的 SQL Server (LocalDB 或 Express) 中建立一個 `Products` 資料表，包含 `Id` (INT, PK, Identity), `ProductName` (NVARCHAR), `Price` (DECIMAL)。
2.  **實作 CRUD**：撰寫一個 C# Console 程式，實作對 `Products` 資料表的：
    *   新增產品
    *   查詢所有產品
    *   根據 ID 更新價格
    *   根據 ID 刪除產品
3.  **搜尋功能**：實作一個方法 `SearchProducts(string keyword)`，使用 `LIKE` 語法查詢產品名稱包含關鍵字的產品（記得使用參數化查詢！）。

---
**下一步**：完成練習後，請繼續閱讀 Day 2 課程，學習如何使用 Entity Framework Core 來簡化這些操作。
