# ADO.NET 基礎與資料庫連線 - 學習文件

## 📚 課程概述
本文件將引導您學習 C# 與資料庫連線的基礎知識，從最基本的 ADO.NET 架構到實際的資料庫操作。透過實際範例，您將了解如何在 C# 應用程式中連接和操作資料庫。

---

## 📖 目錄
1. [ADO.NET 架構介紹](#1-adonet-架構介紹)
2. [連線字串 (Connection String)](#2-連線字串-connection-string)
3. [建立資料庫連線](#3-建立資料庫連線)
4. [SqlCommand 與查詢執行](#4-sqlcommand-與查詢執行)
5. [SqlDataReader 資料讀取](#5-sqldatareader-資料讀取)
6. [資料插入、更新、刪除](#6-資料插入更新刪除)
7. [參數化查詢](#7-參數化查詢)
8. [DataSet 與 DataAdapter](#8-dataset-與-dataadapter)
9. [交易處理 (Transaction)](#9-交易處理-transaction)
10. [預存程序 (Stored Procedure)](#10-預存程序-stored-procedure)
11. [重點整理](#-重點整理)
12. [練習題](#-練習題)

---

## 1. ADO.NET 架構介紹

### 📝 說明
**ADO.NET** (ActiveX Data Objects .NET) 是 .NET Framework 中用於資料存取的核心技術。它提供了一組類別，讓我們能夠連接資料庫、執行命令，並取得結果。

### 🏗️ ADO.NET 核心元件

| 元件 | 說明 | 主要類別 |
|------|------|----------|
| **Connection** | 建立與資料庫的連線 | `SqlConnection` |
| **Command** | 執行 SQL 命令 | `SqlCommand` |
| **DataReader** | 只讀、向前的資料流 | `SqlDataReader` |
| **DataAdapter** | 連接資料庫與 DataSet | `SqlDataAdapter` |
| **DataSet** | 離線資料容器 | `DataSet`, `DataTable` |

### 📦 命名空間
```csharp
using System.Data;              // 核心介面和類別
using System.Data.SqlClient;    // SQL Server 專用類別
```

### 💡 重點提醒
- ADO.NET 支援**連線模式**（DataReader）和**離線模式**（DataSet）
- 不同的資料庫使用不同的提供者（Provider）
  - SQL Server: `System.Data.SqlClient`
  - MySQL: `MySql.Data.MySqlClient`
  - SQLite: `System.Data.SQLite`

---

## 2. 連線字串 (Connection String)

### 📝 說明
**連線字串**是一個包含資料庫連線資訊的文字字串，告訴程式如何連接到資料庫。

### 🔑 連線字串格式

#### Windows 驗證（推薦開發環境使用）
```csharp
string connectionString = "Server=localhost;Database=MyDB;Integrated Security=true;";
// 或使用電腦名稱
string connectionString = "Server=.;Database=MyDB;Integrated Security=true;";
```

#### SQL Server 驗證
```csharp
string connectionString = "Server=localhost;Database=MyDB;User Id=sa;Password=yourpassword;";
```

#### 連線字串參數說明

| 參數 | 說明 | 範例 |
|------|------|------|
| `Server` | 資料庫伺服器名稱或 IP | `localhost`, `.`, `127.0.0.1` |
| `Database` | 資料庫名稱 | `MyDB`, `SchoolDB` |
| `Integrated Security` | 使用 Windows 驗證 | `true` 或 `SSPI` |
| `User Id` | SQL Server 使用者名稱 | `sa` |
| `Password` | 密碼 | `yourpassword` |
| `Trusted_Connection` | 同 Integrated Security | `true` |

### 💻 安全存放連線字串（appsettings.json）

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SchoolDB;Integrated Security=true;"
  }
}
```

```csharp
// 讀取連線字串（需要 Microsoft.Extensions.Configuration）
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString = configuration.GetConnectionString("DefaultConnection");
```

### 💡 重點提醒
- **絕對不要**將連線字串硬編碼在程式中
- **絕對不要**將包含密碼的連線字串上傳到 Git
- 使用設定檔或環境變數存放敏感資訊
- 開發環境可使用 Windows 驗證，避免密碼問題

---

## 3. 建立資料庫連線

### 📝 說明
使用 `SqlConnection` 類別建立與 SQL Server 的連線。**重要：一定要確保連線被正確關閉！**

### 💻 基本連線範例

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=MyDB;Integrated Security=true;";
        
        // 建立連線物件
        SqlConnection connection = new SqlConnection(connectionString);
        
        try
        {
            // 開啟連線
            connection.Open();
            Console.WriteLine("資料庫連線成功！");
            Console.WriteLine($"資料庫版本: {connection.ServerVersion}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"連線失敗: {ex.Message}");
        }
        finally
        {
            // 關閉連線（重要！）
            connection.Close();
            Console.WriteLine("連線已關閉");
        }
    }
}
```

### 🎯 使用 using 語句（推薦方式）

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=MyDB;Integrated Security=true;";
        
        // using 語句會自動關閉連線
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            Console.WriteLine("資料庫連線成功！");
            Console.WriteLine($"資料庫: {connection.Database}");
            Console.WriteLine($"狀態: {connection.State}");
        } // 離開 using 區塊時自動關閉連線
        
        Console.WriteLine("程式執行完畢");
    }
}
```

### 🔍 連線狀態檢查

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    Console.WriteLine($"初始狀態: {connection.State}"); // Closed
    
    connection.Open();
    Console.WriteLine($"開啟後狀態: {connection.State}"); // Open
    
    if (connection.State == System.Data.ConnectionState.Open)
    {
        Console.WriteLine("連線已開啟，可以執行命令");
    }
}
```

### 💡 重點提醒
- **務必使用 `using` 語句**，確保連線被正確釋放
- 連線是寶貴的資源，用完立即關閉
- 每次執行命令前確認連線狀態為 `Open`
- 處理可能的例外狀況（伺服器無回應、密碼錯誤等）

---

## 4. SqlCommand 與查詢執行

### 📝 說明
`SqlCommand` 用於在資料庫上執行 SQL 命令，包括查詢、插入、更新、刪除等操作。

### 🔧 SqlCommand 的三個主要方法

| 方法 | 用途 | 回傳值 | 適用情境 |
|------|------|--------|----------|
| `ExecuteReader()` | 執行查詢，回傳多筆資料 | `SqlDataReader` | SELECT 查詢 |
| `ExecuteScalar()` | 執行查詢，回傳單一值 | `object` | COUNT, MAX, MIN 等 |
| `ExecuteNonQuery()` | 執行不回傳資料的命令 | `int`（影響行數） | INSERT, UPDATE, DELETE |

### 💻 ExecuteScalar 範例

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            // 計算學生總數
            string query = "SELECT COUNT(*) FROM Students";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                // ExecuteScalar 回傳第一行第一列的值
                int studentCount = (int)command.ExecuteScalar();
                Console.WriteLine($"學生總數: {studentCount}");
            }
            
            // 取得最高年齡
            string maxAgeQuery = "SELECT MAX(Age) FROM Students";
            using (SqlCommand command = new SqlCommand(maxAgeQuery, connection))
            {
                object result = command.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    int maxAge = (int)result;
                    Console.WriteLine($"最高年齡: {maxAge}");
                }
            }
        }
    }
}
```

### 💻 ExecuteNonQuery 範例

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    // 插入資料
    string insertQuery = "INSERT INTO Students (Name, Age) VALUES ('張三', 20)";
    using (SqlCommand command = new SqlCommand(insertQuery, connection))
    {
        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"已插入 {rowsAffected} 筆資料");
    }
    
    // 更新資料
    string updateQuery = "UPDATE Students SET Age = 21 WHERE Name = '張三'";
    using (SqlCommand command = new SqlCommand(updateQuery, connection))
    {
        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"已更新 {rowsAffected} 筆資料");
    }
}
```

### 💡 重點提醒
- 選擇正確的執行方法很重要
- `ExecuteScalar()` 適合取得統計值
- `ExecuteNonQuery()` 回傳受影響的行數
- 使用 `using` 語句確保 Command 物件被釋放

---

## 5. SqlDataReader 資料讀取

### 📝 說明
`SqlDataReader` 提供只讀、向前的資料流，效能優異，適合讀取大量資料。

### 💻 基本查詢範例

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            string query = "SELECT Id, Name, Age, Department FROM Students";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    // 顯示欄位名稱
                    Console.WriteLine("ID\t姓名\t\t年齡\t系所");
                    Console.WriteLine("=".PadRight(50, '='));
                    
                    // 逐行讀取資料
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);        // 第一欄（索引 0）
                        string name = reader.GetString(1);   // 第二欄
                        int age = reader.GetInt32(2);
                        string dept = reader.GetString(3);
                        
                        Console.WriteLine($"{id}\t{name}\t\t{age}\t{dept}");
                    }
                }
            }
        }
    }
}
```

### 🔧 使用欄位名稱存取

```csharp
using (SqlDataReader reader = command.ExecuteReader())
{
    while (reader.Read())
    {
        // 使用欄位名稱（推薦，較易讀）
        int id = (int)reader["Id"];
        string name = reader["Name"].ToString();
        int age = (int)reader["Age"];
        
        Console.WriteLine($"ID: {id}, 姓名: {name}, 年齡: {age}");
    }
}
```

### 🎯 型別安全的存取方法

```csharp
using (SqlDataReader reader = command.ExecuteReader())
{
    while (reader.Read())
    {
        // 使用型別安全的方法（推薦）
        int id = reader.GetInt32(reader.GetOrdinal("Id"));
        string name = reader.GetString(reader.GetOrdinal("Name"));
        int age = reader.GetInt32(reader.GetOrdinal("Age"));
        
        // 處理可能為 NULL 的欄位
        string email = reader.IsDBNull(reader.GetOrdinal("Email")) 
            ? "未提供" 
            : reader.GetString(reader.GetOrdinal("Email"));
        
        Console.WriteLine($"{name} ({age}歲) - {email}");
    }
}
```

### 📊 常用的 Get 方法

| 方法 | 對應 SQL 型別 | C# 型別 |
|------|---------------|---------|
| `GetInt32()` | `INT` | `int` |
| `GetString()` | `VARCHAR`, `NVARCHAR` | `string` |
| `GetDateTime()` | `DATETIME` | `DateTime` |
| `GetDecimal()` | `DECIMAL`, `MONEY` | `decimal` |
| `GetBoolean()` | `BIT` | `bool` |
| `GetDouble()` | `FLOAT` | `double` |
| `GetGuid()` | `UNIQUEIDENTIFIER` | `Guid` |

### 🔍 檢查欄位資訊

```csharp
using (SqlDataReader reader = command.ExecuteReader())
{
    // 顯示欄位資訊
    Console.WriteLine($"欄位數量: {reader.FieldCount}");
    
    for (int i = 0; i < reader.FieldCount; i++)
    {
        Console.WriteLine($"欄位 {i}: {reader.GetName(i)} ({reader.GetDataTypeName(i)})");
    }
    
    // 讀取資料
    while (reader.Read())
    {
        // ...
    }
}
```

### 💡 重點提醒
- DataReader 是**只讀、向前**的，無法回頭讀取
- 使用 DataReader 期間，連線會保持開啟
- 務必使用 `using` 語句或手動呼叫 `Close()`
- 處理 NULL 值時使用 `IsDBNull()` 檢查
- 型別安全的方法可避免執行時期錯誤

---

## 6. 資料插入、更新、刪除

### 📝 說明
使用 `ExecuteNonQuery()` 方法執行 INSERT、UPDATE、DELETE 命令。

### 💻 INSERT 插入資料

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            // 插入單筆資料
            string insertQuery = @"
                INSERT INTO Students (Name, Age, Department, Email) 
                VALUES ('王小明', 22, '資訊工程', 'wang@example.com')";
            
            using (SqlCommand command = new SqlCommand(insertQuery, connection))
            {
                int rowsAffected = command.ExecuteNonQuery();
                
                if (rowsAffected > 0)
                {
                    Console.WriteLine($"成功插入 {rowsAffected} 筆資料");
                }
                else
                {
                    Console.WriteLine("插入失敗");
                }
            }
        }
    }
}
```

### 💻 取得新增資料的 ID

```csharp
string insertQuery = @"
    INSERT INTO Students (Name, Age, Department) 
    VALUES ('李小華', 21, '電機工程');
    SELECT SCOPE_IDENTITY();";  // 取得剛插入的 ID

using (SqlCommand command = new SqlCommand(insertQuery, connection))
{
    int newId = Convert.ToInt32(command.ExecuteScalar());
    Console.WriteLine($"新增成功，學生 ID: {newId}");
}
```

### 💻 UPDATE 更新資料

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    // 更新特定學生的年齡
    string updateQuery = "UPDATE Students SET Age = 23 WHERE Name = '王小明'";
    
    using (SqlCommand command = new SqlCommand(updateQuery, connection))
    {
        int rowsAffected = command.ExecuteNonQuery();
        Console.WriteLine($"已更新 {rowsAffected} 筆資料");
    }
    
    // 更新多個欄位
    string updateMultipleQuery = @"
        UPDATE Students 
        SET Age = 24, Email = 'wang.new@example.com' 
        WHERE Id = 1";
    
    using (SqlCommand command = new SqlCommand(updateMultipleQuery, connection))
    {
        int rowsAffected = command.ExecuteNonQuery();
        
        if (rowsAffected == 0)
        {
            Console.WriteLine("找不到要更新的資料");
        }
    }
}
```

### 💻 DELETE 刪除資料

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    // 刪除特定學生
    string deleteQuery = "DELETE FROM Students WHERE Id = 5";
    
    using (SqlCommand command = new SqlCommand(deleteQuery, connection))
    {
        int rowsAffected = command.ExecuteNonQuery();
        
        if (rowsAffected > 0)
        {
            Console.WriteLine($"已刪除 {rowsAffected} 筆資料");
        }
        else
        {
            Console.WriteLine("找不到要刪除的資料");
        }
    }
}
```

### ⚠️ 危險操作警告

```csharp
// ❌ 危險！刪除所有資料
string deleteAllQuery = "DELETE FROM Students";  // 沒有 WHERE 條件

// ✅ 建議：總是加上 WHERE 條件
string deleteSafeQuery = "DELETE FROM Students WHERE Age > 30";

// ✅ 更好：加上確認機制
Console.Write("確定要刪除嗎？(Y/N): ");
string confirm = Console.ReadLine();

if (confirm.ToUpper() == "Y")
{
    // 執行刪除
}
```

### 💡 重點提醒
- **永遠不要**使用字串串接來建立 SQL 命令（容易 SQL Injection）
- 檢查 `rowsAffected` 確認操作是否成功
- DELETE 和 UPDATE 一定要有 WHERE 條件（除非真的要影響所有資料）
- 重要操作前先進行確認

---

## 7. 參數化查詢

### 📝 說明
**參數化查詢**是防止 SQL Injection 攻擊的最重要手段，也能提升效能和程式碼可讀性。

### ⚠️ SQL Injection 風險示範

```csharp
// ❌ 危險！容易受到 SQL Injection 攻擊
string userName = Console.ReadLine();  // 使用者輸入
string unsafeQuery = "SELECT * FROM Users WHERE Username = '" + userName + "'";

// 如果使用者輸入: admin' OR '1'='1
// 實際執行的 SQL: SELECT * FROM Users WHERE Username = 'admin' OR '1'='1'
// 結果：可以繞過驗證！
```

### ✅ 使用參數化查詢（正確方式）

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        Console.Write("請輸入姓名: ");
        string name = Console.ReadLine();
        
        Console.Write("請輸入年齡: ");
        int age = int.Parse(Console.ReadLine());
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            // ✅ 使用參數化查詢
            string query = "INSERT INTO Students (Name, Age, Department) VALUES (@Name, @Age, @Department)";
            
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                // 加入參數
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Age", age);
                command.Parameters.AddWithValue("@Department", "資訊工程");
                
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"成功插入 {rowsAffected} 筆資料");
            }
        }
    }
}
```

### 🔧 使用 SqlParameter（推薦方式）

```csharp
string query = "INSERT INTO Students (Name, Age, Email) VALUES (@Name, @Age, @Email)";

using (SqlCommand command = new SqlCommand(query, connection))
{
    // 明確指定參數型別和大小
    command.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 50));
    command.Parameters["@Name"].Value = "陳小美";
    
    command.Parameters.Add("@Age", System.Data.SqlDbType.Int).Value = 20;
    command.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 100).Value = "chen@example.com";
    
    command.ExecuteNonQuery();
}
```

### 💻 SELECT 查詢使用參數

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    string query = "SELECT * FROM Students WHERE Department = @Dept AND Age >= @MinAge";
    
    using (SqlCommand command = new SqlCommand(query, connection))
    {
        command.Parameters.AddWithValue("@Dept", "資訊工程");
        command.Parameters.AddWithValue("@MinAge", 20);
        
        using (SqlDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                Console.WriteLine($"{reader["Name"]} - {reader["Age"]}歲");
            }
        }
    }
}
```

### 💻 UPDATE 使用參數

```csharp
public static void UpdateStudent(int studentId, string newEmail)
{
    string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
    
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();
        
        string query = "UPDATE Students SET Email = @Email WHERE Id = @Id";
        
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Email", newEmail);
            command.Parameters.AddWithValue("@Id", studentId);
            
            int rows = command.ExecuteNonQuery();
            
            if (rows > 0)
                Console.WriteLine("Email 更新成功");
            else
                Console.WriteLine("找不到該學生");
        }
    }
}
```

### 🎯 處理 NULL 值

```csharp
string email = null;  // 可能為 null

command.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 100);

if (email == null)
{
    command.Parameters["@Email"].Value = DBNull.Value;  // 資料庫 NULL
}
else
{
    command.Parameters["@Email"].Value = email;
}

// 或使用簡潔寫法
command.Parameters["@Email"].Value = (object)email ?? DBNull.Value;
```

### 📊 AddWithValue vs Add 比較

| 方法 | 優點 | 缺點 |
|------|------|------|
| `AddWithValue()` | 簡潔、自動推斷型別 | 可能推斷錯誤型別，效能稍差 |
| `Add()` | 明確型別、效能較好 | 程式碼較長 |

### 💡 重點提醒
- **絕對不要**使用字串串接建立 SQL
- **總是使用**參數化查詢
- 參數名稱以 `@` 開頭
- `AddWithValue` 方便但要注意型別推斷
- `Add` 方法可明確指定型別和大小

---

## 8. DataSet 與 DataAdapter

### 📝 說明
**DataSet** 是一個離線資料容器，可以儲存多個 DataTable。**SqlDataAdapter** 則是連接資料庫與 DataSet 的橋樑。

### 🏗️ DataSet 架構

```
DataSet
  └── DataTable (Students)
        ├── DataRow (學生1)
        ├── DataRow (學生2)
        └── DataColumn (Id, Name, Age...)
```

### 💻 基本 DataAdapter 使用

```csharp
using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // 建立 DataAdapter
            string query = "SELECT * FROM Students";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            
            // 建立 DataSet 並填充資料
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "Students");  // 自動開啟和關閉連線
            
            // 取得 DataTable
            DataTable studentsTable = dataSet.Tables["Students"];
            
            Console.WriteLine($"共有 {studentsTable.Rows.Count} 筆資料");
            
            // 逐行讀取
            foreach (DataRow row in studentsTable.Rows)
            {
                Console.WriteLine($"ID: {row["Id"]}, 姓名: {row["Name"]}, 年齡: {row["Age"]}");
            }
        }
    }
}
```

### 💻 使用 DataTable

```csharp
string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
string query = "SELECT * FROM Students WHERE Age >= 20";

using (SqlConnection connection = new SqlConnection(connectionString))
{
    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
    DataTable dataTable = new DataTable();
    
    // 填充 DataTable
    adapter.Fill(dataTable);
    
    // 顯示欄位資訊
    Console.WriteLine("欄位:");
    foreach (DataColumn column in dataTable.Columns)
    {
        Console.WriteLine($"- {column.ColumnName} ({column.DataType.Name})");
    }
    
    Console.WriteLine($"\n共 {dataTable.Rows.Count} 筆資料:");
    
    // 使用 LINQ 查詢 DataTable
    var youngStudents = from row in dataTable.AsEnumerable()
                        where (int)row["Age"] < 25
                        select row;
    
    foreach (var row in youngStudents)
    {
        Console.WriteLine($"{row["Name"]} - {row["Age"]}歲");
    }
}
```

### 💻 DataAdapter CRUD 操作

```csharp
using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // 查詢資料
            string query = "SELECT * FROM Students";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            
            // 使用 CommandBuilder 自動產生 INSERT, UPDATE, DELETE 命令
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            
            DataSet dataSet = new DataSet();
            adapter.Fill(dataSet, "Students");
            
            DataTable table = dataSet.Tables["Students"];
            
            // 新增資料
            DataRow newRow = table.NewRow();
            newRow["Name"] = "劉小芬";
            newRow["Age"] = 22;
            newRow["Department"] = "機械工程";
            table.Rows.Add(newRow);
            
            // 修改資料
            DataRow existingRow = table.Rows[0];
            existingRow["Age"] = 25;
            
            // 刪除資料
            // table.Rows[1].Delete();
            
            // 將變更寫回資料庫
            int rowsAffected = adapter.Update(dataSet, "Students");
            Console.WriteLine($"已更新 {rowsAffected} 筆資料");
        }
    }
}
```

### 🔍 DataRow 狀態追蹤

```csharp
DataTable table = dataSet.Tables["Students"];

foreach (DataRow row in table.Rows)
{
    switch (row.RowState)
    {
        case DataRowState.Unchanged:
            Console.WriteLine($"{row["Name"]}: 未變更");
            break;
        case DataRowState.Added:
            Console.WriteLine($"{row["Name"]}: 新增");
            break;
        case DataRowState.Modified:
            Console.WriteLine($"{row["Name"]}: 已修改");
            break;
        case DataRowState.Deleted:
            Console.WriteLine("已刪除的資料");
            break;
    }
}

// 接受所有變更（變更狀態變為 Unchanged）
table.AcceptChanges();

// 拒絕所有變更（回復原始狀態）
// table.RejectChanges();
```

### 📊 DataSet vs DataReader

| 特性 | DataSet | DataReader |
|------|---------|------------|
| 連線模式 | 離線（Disconnected） | 連線（Connected） |
| 記憶體使用 | 較多 | 較少 |
| 讀取方式 | 可前後讀取 | 只能向前 |
| 適用場景 | 需要離線操作、資料繫結 | 大量資料讀取 |
| 效能 | 較慢 | 較快 |

### 💡 重點提醒
- DataSet 適合需要離線操作的場景
- SqlCommandBuilder 方便但效能較差
- DataTable 可以用 LINQ 查詢
- 注意記憶體使用，大量資料建議用 DataReader

---

## 9. 交易處理 (Transaction)

### 📝 說明
**交易**確保一組資料庫操作要麼全部成功，要麼全部失敗，維持資料一致性。

### 🎯 ACID 特性

| 特性 | 說明 | 範例 |
|------|------|------|
| **A**tomicity（原子性） | 全部成功或全部失敗 | 轉帳：扣款和入帳必須同時成功 |
| **C**onsistency（一致性） | 交易前後資料保持一致 | 總金額不變 |
| **I**solation（隔離性） | 交易之間互不影響 | A 轉帳時，B 看不到中間狀態 |
| **D**urability（持久性） | 提交後永久保存 | 斷電後資料不會遺失 |

### 💻 基本交易範例

```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            // 開始交易
            SqlTransaction transaction = connection.BeginTransaction();
            
            try
            {
                // 操作 1：新增學生
                string insertQuery = "INSERT INTO Students (Name, Age) VALUES ('測試學生', 20)";
                using (SqlCommand command = new SqlCommand(insertQuery, connection, transaction))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("學生新增成功");
                }
                
                // 操作 2：更新統計
                string updateQuery = "UPDATE Statistics SET TotalStudents = TotalStudents + 1";
                using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("統計更新成功");
                }
                
                // 所有操作成功，提交交易
                transaction.Commit();
                Console.WriteLine("交易提交成功");
            }
            catch (Exception ex)
            {
                // 發生錯誤，回復交易
                Console.WriteLine($"發生錯誤: {ex.Message}");
                transaction.Rollback();
                Console.WriteLine("交易已回復");
            }
        }
    }
}
```

### 💰 轉帳範例（交易的經典應用）

```csharp
using System;
using System.Data.SqlClient;

class BankSystem
{
    public static void Transfer(string fromAccount, string toAccount, decimal amount)
    {
        string connectionString = "Server=localhost;Database=BankDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlTransaction transaction = connection.BeginTransaction();
            
            try
            {
                // 步驟 1：檢查來源帳戶餘額
                string checkQuery = "SELECT Balance FROM Accounts WHERE AccountNumber = @Account";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection, transaction))
                {
                    checkCmd.Parameters.AddWithValue("@Account", fromAccount);
                    decimal balance = (decimal)checkCmd.ExecuteScalar();
                    
                    if (balance < amount)
                    {
                        throw new Exception("餘額不足");
                    }
                }
                
                // 步驟 2：從來源帳戶扣款
                string debitQuery = "UPDATE Accounts SET Balance = Balance - @Amount WHERE AccountNumber = @Account";
                using (SqlCommand debitCmd = new SqlCommand(debitQuery, connection, transaction))
                {
                    debitCmd.Parameters.AddWithValue("@Amount", amount);
                    debitCmd.Parameters.AddWithValue("@Account", fromAccount);
                    debitCmd.ExecuteNonQuery();
                    Console.WriteLine($"從 {fromAccount} 扣款 {amount:C}");
                }
                
                // 步驟 3：將款項存入目標帳戶
                string creditQuery = "UPDATE Accounts SET Balance = Balance + @Amount WHERE AccountNumber = @Account";
                using (SqlCommand creditCmd = new SqlCommand(creditQuery, connection, transaction))
                {
                    creditCmd.Parameters.AddWithValue("@Amount", amount);
                    creditCmd.Parameters.AddWithValue("@Account", toAccount);
                    int rows = creditCmd.ExecuteNonQuery();
                    
                    if (rows == 0)
                    {
                        throw new Exception("目標帳戶不存在");
                    }
                    
                    Console.WriteLine($"存入 {toAccount} {amount:C}");
                }
                
                // 步驟 4：記錄交易日誌
                string logQuery = @"INSERT INTO TransactionLog (FromAccount, ToAccount, Amount, TransactionDate) 
                                    VALUES (@From, @To, @Amount, GETDATE())";
                using (SqlCommand logCmd = new SqlCommand(logQuery, connection, transaction))
                {
                    logCmd.Parameters.AddWithValue("@From", fromAccount);
                    logCmd.Parameters.AddWithValue("@To", toAccount);
                    logCmd.Parameters.AddWithValue("@Amount", amount);
                    logCmd.ExecuteNonQuery();
                }
                
                // 所有步驟成功，提交交易
                transaction.Commit();
                Console.WriteLine("轉帳成功！");
            }
            catch (Exception ex)
            {
                // 任何步驟失敗，回復所有變更
                transaction.Rollback();
                Console.WriteLine($"轉帳失敗: {ex.Message}");
                throw;
            }
        }
    }
    
    static void Main()
    {
        try
        {
            Transfer("A001", "B002", 1000);
        }
        catch
        {
            Console.WriteLine("交易處理失敗");
        }
    }
}
```

### 🔧 交易隔離層級

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    // 指定隔離層級
    SqlTransaction transaction = connection.BeginTransaction(
        System.Data.IsolationLevel.ReadCommitted);
    
    try
    {
        // 執行命令...
        transaction.Commit();
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}
```

| 隔離層級 | 說明 | 髒讀 | 不可重複讀 | 幻讀 |
|----------|------|------|-----------|------|
| ReadUncommitted | 最低，可能讀到未提交的資料 | ✓ | ✓ | ✓ |
| ReadCommitted | 只讀已提交的資料（預設） | ✗ | ✓ | ✓ |
| RepeatableRead | 交易中重複讀取相同 | ✗ | ✗ | ✓ |
| Serializable | 最高，完全隔離 | ✗ | ✗ | ✗ |

### 💡 重點提醒
- 交易務必在 `try-catch` 中使用
- 發生例外必須呼叫 `Rollback()`
- 交易中的所有命令都要指定 `transaction` 參數
- 交易要盡可能短，避免鎖定資源過久
- 轉帳、訂單處理等多步驟操作必須使用交易

---

## 10. 預存程序 (Stored Procedure)

### 📝 說明
**預存程序**是儲存在資料庫中的 SQL 程式碼，可以接受參數、執行邏輯，並回傳結果。

### 🎯 預存程序的優勢

| 優勢 | 說明 |
|------|------|
| **效能** | 預先編譯，執行更快 |
| **安全性** | 限制直接存取資料表 |
| **重複使用** | 多個應用程式可共用 |
| **維護性** | 集中管理邏輯 |
| **網路流量** | 減少傳輸量 |

### 📄 建立預存程序（SQL）

```sql
-- 簡單的查詢預存程序
CREATE PROCEDURE sp_GetAllStudents
AS
BEGIN
    SELECT Id, Name, Age, Department 
    FROM Students
    ORDER BY Name;
END
GO

-- 帶參數的預存程序
CREATE PROCEDURE sp_GetStudentById
    @StudentId INT
AS
BEGIN
    SELECT Id, Name, Age, Department, Email
    FROM Students
    WHERE Id = @StudentId;
END
GO

-- 帶多個參數的預存程序
CREATE PROCEDURE sp_SearchStudents
    @Department NVARCHAR(50) = NULL,
    @MinAge INT = 0
AS
BEGIN
    SELECT Id, Name, Age, Department
    FROM Students
    WHERE (@Department IS NULL OR Department = @Department)
      AND Age >= @MinAge
    ORDER BY Age;
END
GO
```

### 💻 呼叫預存程序（無參數）

```csharp
using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost;Database=SchoolDB;Integrated Security=true;";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            
            using (SqlCommand command = new SqlCommand("sp_GetAllStudents", connection))
            {
                // 指定為預存程序
                command.CommandType = CommandType.StoredProcedure;
                
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["Name"]} - {reader["Department"]}");
                    }
                }
            }
        }
    }
}
```

### 💻 呼叫預存程序（輸入參數）

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    using (SqlCommand command = new SqlCommand("sp_GetStudentById", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        
        // 加入輸入參數
        command.Parameters.AddWithValue("@StudentId", 1);
        
        using (SqlDataReader reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                Console.WriteLine($"姓名: {reader["Name"]}");
                Console.WriteLine($"年齡: {reader["Age"]}");
                Console.WriteLine($"系所: {reader["Department"]}");
            }
            else
            {
                Console.WriteLine("找不到學生");
            }
        }
    }
}
```

### 💻 輸出參數範例

```sql
-- 建立帶輸出參數的預存程序
CREATE PROCEDURE sp_AddStudent
    @Name NVARCHAR(50),
    @Age INT,
    @Department NVARCHAR(50),
    @NewStudentId INT OUTPUT  -- 輸出參數
AS
BEGIN
    INSERT INTO Students (Name, Age, Department)
    VALUES (@Name, @Age, @Department);
    
    SET @NewStudentId = SCOPE_IDENTITY();  -- 取得新增的 ID
END
GO
```

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    using (SqlCommand command = new SqlCommand("sp_AddStudent", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        
        // 輸入參數
        command.Parameters.AddWithValue("@Name", "陳大明");
        command.Parameters.AddWithValue("@Age", 23);
        command.Parameters.AddWithValue("@Department", "資訊工程");
        
        // 輸出參數
        SqlParameter outputParam = new SqlParameter("@NewStudentId", SqlDbType.Int);
        outputParam.Direction = ParameterDirection.Output;
        command.Parameters.Add(outputParam);
        
        // 執行預存程序
        command.ExecuteNonQuery();
        
        // 取得輸出參數的值
        int newId = (int)outputParam.Value;
        Console.WriteLine($"新學生 ID: {newId}");
    }
}
```

### 💻 回傳值範例

```sql
-- 建立帶回傳值的預存程序
CREATE PROCEDURE sp_DeleteStudent
    @StudentId INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = @StudentId)
    BEGIN
        RETURN -1;  -- 學生不存在
    END
    
    DELETE FROM Students WHERE Id = @StudentId;
    
    RETURN 0;  -- 刪除成功
END
GO
```

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    using (SqlCommand command = new SqlCommand("sp_DeleteStudent", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        
        command.Parameters.AddWithValue("@StudentId", 10);
        
        // 加入回傳值參數
        SqlParameter returnValue = new SqlParameter();
        returnValue.Direction = ParameterDirection.ReturnValue;
        command.Parameters.Add(returnValue);
        
        command.ExecuteNonQuery();
        
        // 取得回傳值
        int result = (int)returnValue.Value;
        
        if (result == 0)
            Console.WriteLine("刪除成功");
        else if (result == -1)
            Console.WriteLine("學生不存在");
    }
}
```

### 💻 複雜預存程序範例

```sql
-- 學生成績統計預存程序
CREATE PROCEDURE sp_GetStudentStatistics
    @StudentId INT,
    @TotalCourses INT OUTPUT,
    @AverageScore DECIMAL(5,2) OUTPUT,
    @HighestScore INT OUTPUT
AS
BEGIN
    SELECT 
        @TotalCourses = COUNT(*),
        @AverageScore = AVG(CAST(Score AS DECIMAL(5,2))),
        @HighestScore = MAX(Score)
    FROM Enrollments
    WHERE StudentId = @StudentId;
    
    -- 同時回傳詳細資料
    SELECT c.CourseName, e.Score
    FROM Enrollments e
    INNER JOIN Courses c ON e.CourseId = c.Id
    WHERE e.StudentId = @StudentId
    ORDER BY e.Score DESC;
END
GO
```

```csharp
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    
    using (SqlCommand command = new SqlCommand("sp_GetStudentStatistics", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        
        // 輸入參數
        command.Parameters.AddWithValue("@StudentId", 1);
        
        // 輸出參數
        SqlParameter totalParam = new SqlParameter("@TotalCourses", SqlDbType.Int);
        totalParam.Direction = ParameterDirection.Output;
        command.Parameters.Add(totalParam);
        
        SqlParameter avgParam = new SqlParameter("@AverageScore", SqlDbType.Decimal);
        avgParam.Precision = 5;
        avgParam.Scale = 2;
        avgParam.Direction = ParameterDirection.Output;
        command.Parameters.Add(avgParam);
        
        SqlParameter maxParam = new SqlParameter("@HighestScore", SqlDbType.Int);
        maxParam.Direction = ParameterDirection.Output;
        command.Parameters.Add(maxParam);
        
        // 讀取結果集
        using (SqlDataReader reader = command.ExecuteReader())
        {
            Console.WriteLine("課程成績:");
            while (reader.Read())
            {
                Console.WriteLine($"{reader["CourseName"]}: {reader["Score"]}分");
            }
        }
        
        // 讀取輸出參數
        int totalCourses = (int)totalParam.Value;
        decimal avgScore = (decimal)avgParam.Value;
        int highestScore = (int)maxParam.Value;
        
        Console.WriteLine($"\n統計資訊:");
        Console.WriteLine($"修課數: {totalCourses}");
        Console.WriteLine($"平均分數: {avgScore:F2}");
        Console.WriteLine($"最高分: {highestScore}");
    }
}
```

### 💡 重點提醒
- 必須設定 `CommandType = CommandType.StoredProcedure`
- 輸出參數的 `Direction` 要設為 `ParameterDirection.Output`
- 回傳值的 `Direction` 要設為 `ParameterDirection.ReturnValue`
- 預存程序名稱建議以 `sp_` 開頭
- 複雜邏輯適合用預存程序實作

---

## 📋 重點整理

### ✅ 核心概念
1. **ADO.NET** 是 .NET 資料存取的基礎
2. **連線字串**包含連接資料庫所需的資訊
3. **SqlConnection** 管理資料庫連線
4. **SqlCommand** 執行 SQL 命令
5. **SqlDataReader** 高效能讀取資料
6. **DataSet/DataAdapter** 提供離線資料操作

### ✅ 最佳實踐
- ✅ 總是使用 `using` 語句確保資源釋放
- ✅ 總是使用**參數化查詢**防止 SQL Injection
- ✅ 連線字串不要硬編碼，使用設定檔
- ✅ 重要操作使用**交易**確保一致性
- ✅ 檢查 `ExecuteNonQuery()` 的回傳值
- ✅ 處理 NULL 值時使用 `DBNull.Value` 和 `IsDBNull()`

### ❌ 常見錯誤
- ❌ 忘記關閉連線（記憶體洩漏）
- ❌ 使用字串串接建立 SQL（SQL Injection）
- ❌ 不檢查操作結果
- ❌ 交易中忘記處理例外
- ❌ DELETE/UPDATE 沒有 WHERE 條件

### 📊 方法選擇指南

| 需求 | 使用方法 |
|------|----------|
| 查詢大量資料 | `ExecuteReader()` |
| 取得單一值（COUNT, MAX等） | `ExecuteScalar()` |
| INSERT, UPDATE, DELETE | `ExecuteNonQuery()` |
| 離線操作、資料繫結 | `DataAdapter` + `DataSet` |
| 複雜業務邏輯 | 預存程序 |
| 多步驟操作 | 交易 |

---

## 🎯 練習題

### 📝 練習 1：基本連線與查詢
建立一個程式，連接到資料庫並顯示所有學生的姓名和年齡。

### 📝 練習 2：參數化插入
建立一個程式，讓使用者輸入學生資料（姓名、年齡、系所），並使用參數化查詢插入資料庫。

### 📝 練習 3：更新與刪除
建立一個程式，能夠：
1. 根據學生 ID 更新學生的 Email
2. 根據學生 ID 刪除學生（刪除前要確認）

### 📝 練習 4：DataSet 操作
使用 DataAdapter 載入學生資料到 DataSet，進行以下操作：
1. 新增一筆學生資料
2. 修改第一筆學生的年齡
3. 顯示所有變更的資料
4. 將變更寫回資料庫

### 📝 練習 5：轉帳系統
建立一個簡單的銀行轉帳系統：
1. 建立 Accounts 資料表（AccountNumber, Balance）
2. 實作轉帳功能（使用交易）
3. 轉帳前檢查餘額
4. 記錄交易日誌

### 📝 練習 6：預存程序
1. 建立一個預存程序，根據系所查詢學生
2. 建立一個預存程序，新增學生並回傳新 ID
3. 在 C# 中呼叫這些預存程序

### 🏆 挑戰題：學生管理系統
建立一個完整的主控台學生管理系統：
- 功能選單（新增、查詢、更新、刪除學生）
- 使用參數化查詢
- 適當的錯誤處理
- 顯示操作結果統計

---

## 📚 延伸學習

### 下一步學習方向
1. **非同步資料庫操作** - `async/await`
2. **Entity Framework Core** - 現代 ORM 框架
3. **Dapper** - 輕量級 ORM
4. **資料庫效能調校** - 索引、查詢優化
5. **Connection Pooling** - 連線池管理

### 推薦資源
- [Microsoft ADO.NET 文件](https://docs.microsoft.com/dotnet/framework/data/adonet/)
- [SQL Server 教學](https://www.w3schools.com/sql/)
- [Entity Framework Core 文件](https://docs.microsoft.com/ef/core/)

---

## 💬 常見問題

### Q: 什麼時候用 DataReader，什麼時候用 DataSet？
**A**: DataReader 適合大量資料的快速讀取；DataSet 適合需要離線操作、資料繫結到 UI 元件的場景。

### Q: 為什麼一定要用參數化查詢？
**A**: 防止 SQL Injection 攻擊，這是資安的基本要求。字串串接建立的 SQL 非常危險。

### Q: 交易一定要用嗎？
**A**: 當多個操作需要保持一致性時必須使用（如轉帳、訂單處理）。單一操作通常不需要。

### Q: using 語句的作用是什麼？
**A**: 確保物件在使用完畢後自動呼叫 `Dispose()` 方法，釋放資源（如關閉連線）。

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 建立資料庫連線
- ✅ 執行 CRUD 操作
- ✅ 使用參數化查詢防止 SQL Injection
- ✅ 使用交易確保資料一致性
- ✅ 呼叫預存程序
- ✅ 選擇適當的資料存取方式

繼續加油！💪 下一步可以學習 Entity Framework Core，體驗更現代化的資料存取方式。
