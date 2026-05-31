# C# 檔案讀寫 (File I/O) 學習文件

## 📚 目錄
1. [什麼是檔案 I/O](#什麼是檔案-io)
2. [File 類別的靜態方法](#file-類別的靜態方法)
3. [StreamWriter 和 StreamReader](#streamwriter-和-streamreader)
4. [檔案資訊 (FileInfo)](#檔案資訊-fileinfo)
5. [目錄操作 (Directory)](#目錄操作-directory)
6. [路徑操作 (Path)](#路徑操作-path)
7. [CSV 檔案處理](#csv-檔案處理)
8. [檔案操作進階](#檔案操作進階)
9. [錯誤處理](#錯誤處理)
10. [最佳實踐](#最佳實踐)

---

## 什麼是檔案 I/O

### 定義
**檔案 I/O (Input/Output)** 是指程式與檔案系統之間的資料讀取和寫入操作。

### 核心命名空間
```csharp
using System.IO;         // 檔案和目錄操作
using System.Text;       // 編碼處理
```

### 主要類別

| 類別 | 用途 |
|------|------|
| `File` | 靜態方法，用於簡單的檔案操作 |
| `FileInfo` | 實例方法，提供檔案資訊和操作 |
| `Directory` | 靜態方法，用於目錄操作 |
| `DirectoryInfo` | 實例方法，提供目錄資訊 |
| `Path` | 路徑字串處理 |
| `StreamWriter` | 文字寫入串流 |
| `StreamReader` | 文字讀取串流 |

---

## File 類別的靜態方法

### 1. WriteAllText - 寫入所有文字

**語法**：
```csharp
File.WriteAllText(string path, string contents, Encoding encoding);
```

**範例**：
```csharp
string filePath = "test.txt";
string content = "這是第一行\n這是第二行\n這是第三行";
File.WriteAllText(filePath, content, Encoding.UTF8);
Console.WriteLine($"已寫入 {filePath}");
```

**注意事項**：
- 如果檔案已存在，會**覆寫**整個檔案
- 建議使用 `Encoding.UTF8` 支援中文

### 2. ReadAllText - 讀取所有文字

**語法**：
```csharp
string content = File.ReadAllText(string path, Encoding encoding);
```

**範例**：
```csharp
if (File.Exists(filePath))
{
    string readContent = File.ReadAllText(filePath, Encoding.UTF8);
    Console.WriteLine("檔案內容:");
    Console.WriteLine(readContent);
}
```

**執行結果**：
```
檔案內容:
這是第一行
這是第二行
這是第三行
```

### 3. WriteAllLines - 寫入多行文字

**語法**：
```csharp
File.WriteAllLines(string path, string[] contents, Encoding encoding);
```

**範例**：
```csharp
string[] lines = {
    "Apple",
    "Banana",
    "Cherry",
    "Date"
};
File.WriteAllLines("fruits.txt", lines, Encoding.UTF8);
Console.WriteLine("已寫入 fruits.txt");
```

**優勢**：自動在每行後面加上換行符號。

### 4. ReadAllLines - 讀取多行文字

**語法**：
```csharp
string[] lines = File.ReadAllLines(string path, Encoding encoding);
```

**範例**：
```csharp
string[] readLines = File.ReadAllLines("fruits.txt", Encoding.UTF8);
Console.WriteLine("水果清單:");
for (int i = 0; i < readLines.Length; i++)
{
    Console.WriteLine($"{i + 1}. {readLines[i]}");
}
```

**執行結果**：
```
水果清單:
1. Apple
2. Banana
3. Cherry
4. Date
```

### 5. AppendAllText - 附加文字

**語法**：
```csharp
File.AppendAllText(string path, string contents, Encoding encoding);
```

**範例**：
```csharp
File.AppendAllText(filePath, "\n這是附加的第四行", Encoding.UTF8);
Console.WriteLine($"已附加內容到 {filePath}");
```

**差異**：
- `WriteAllText`：**覆寫**整個檔案
- `AppendAllText`：**附加**到檔案末尾

### 6. AppendAllLines - 附加多行

```csharp
string[] newLines = { "Elderberry", "Fig" };
File.AppendAllLines("fruits.txt", newLines, Encoding.UTF8);
```

### File 類別方法總覽

| 方法 | 用途 | 是否覆寫 |
|------|------|---------|
| `WriteAllText` | 寫入所有文字 | ✅ 覆寫 |
| `WriteAllLines` | 寫入多行 | ✅ 覆寫 |
| `AppendAllText` | 附加文字 | ❌ 附加 |
| `AppendAllLines` | 附加多行 | ❌ 附加 |
| `ReadAllText` | 讀取所有文字 | - |
| `ReadAllLines` | 讀取多行為陣列 | - |
| `ReadAllBytes` | 讀取二進位 | - |

---

## StreamWriter 和 StreamReader

### 為什麼需要 Stream？

**File 方法的限制**：
- 一次性讀取/寫入整個檔案
- 大檔案會占用大量記憶體

**Stream 的優勢**：
- **逐行處理**，節省記憶體
- 更靈活的控制
- 支援緩衝區

### StreamWriter - 寫入串流

**基本用法**：
```csharp
using (StreamWriter writer = new StreamWriter(filePath, append, encoding))
{
    writer.WriteLine("第一行");
    writer.WriteLine("第二行");
    writer.Write("沒有換行");
}  // 自動關閉檔案
```

**參數說明**：
- `filePath`：檔案路徑
- `append`：`true` = 附加，`false` = 覆寫
- `encoding`：編碼方式（建議 `Encoding.UTF8`）

**完整範例**：
```csharp
string logPath = "application.log";

using (StreamWriter writer = new StreamWriter(logPath, false, Encoding.UTF8))
{
    writer.WriteLine($"[{DateTime.Now}] 應用程式啟動");
    writer.WriteLine($"[{DateTime.Now}] 初始化完成");
    writer.WriteLine($"[{DateTime.Now}] 準備處理資料");
}
Console.WriteLine($"日誌已寫入 {logPath}");
```

**執行結果**（application.log 內容）：
```
[2025/12/25 上午 10:30:15] 應用程式啟動
[2025/12/25 上午 10:30:15] 初始化完成
[2025/12/25 上午 10:30:15] 準備處理資料
```

### StreamReader - 讀取串流

**基本用法**：
```csharp
using (StreamReader reader = new StreamReader(filePath, encoding))
{
    string line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}
```

**完整範例**：
```csharp
using (StreamReader reader = new StreamReader(logPath, Encoding.UTF8))
{
    Console.WriteLine("日誌內容:");
    string line;
    while ((line = reader.ReadLine()) != null)
    {
        Console.WriteLine(line);
    }
}
```

### StreamWriter 常用方法

| 方法 | 說明 | 範例 |
|------|------|------|
| `WriteLine(string)` | 寫入一行（含換行） | `writer.WriteLine("Hello");` |
| `Write(string)` | 寫入（不換行） | `writer.Write("World");` |
| `Flush()` | 清空緩衝區 | `writer.Flush();` |
| `Close()` | 關閉串流 | `writer.Close();` |

### StreamReader 常用方法

| 方法 | 說明 | 範例 |
|------|------|------|
| `ReadLine()` | 讀取一行 | `string line = reader.ReadLine();` |
| `ReadToEnd()` | 讀取到結尾 | `string all = reader.ReadToEnd();` |
| `Read()` | 讀取一個字元 | `int c = reader.Read();` |
| `Peek()` | 查看下一個字元 | `int next = reader.Peek();` |

### using 語句的重要性

❌ **不使用 using（危險）**：
```csharp
StreamWriter writer = new StreamWriter("test.txt");
writer.WriteLine("Hello");
writer.Close();  // 如果發生例外，檔案不會關閉！
```

✅ **使用 using（推薦）**：
```csharp
using (StreamWriter writer = new StreamWriter("test.txt"))
{
    writer.WriteLine("Hello");
}  // 自動關閉，即使發生例外
```

✅ **C# 8.0+ 簡化語法**：
```csharp
using StreamWriter writer = new StreamWriter("test.txt");
writer.WriteLine("Hello");
// 在作用域結束時自動關閉
```

---

## 檔案資訊 (FileInfo)

### FileInfo vs File

| 特性 | File | FileInfo |
|------|------|----------|
| 方法類型 | 靜態方法 | 實例方法 |
| 使用時機 | 單次操作 | 多次操作同一檔案 |
| 效能 | 每次檢查安全性 | 一次檢查 |

### 取得檔案資訊

```csharp
string filePath = "test.txt";

if (File.Exists(filePath))
{
    FileInfo fileInfo = new FileInfo(filePath);
    
    Console.WriteLine($"檔案名稱: {fileInfo.Name}");
    Console.WriteLine($"完整路徑: {fileInfo.FullName}");
    Console.WriteLine($"檔案大小: {fileInfo.Length} bytes");
    Console.WriteLine($"建立時間: {fileInfo.CreationTime}");
    Console.WriteLine($"最後修改: {fileInfo.LastWriteTime}");
    Console.WriteLine($"最後存取: {fileInfo.LastAccessTime}");
    Console.WriteLine($"是否唯讀: {fileInfo.IsReadOnly}");
    Console.WriteLine($"副檔名: {fileInfo.Extension}");
}
```

**執行結果**：
```
檔案名稱: test.txt
完整路徑: C:\Users\...\test.txt
檔案大小: 123 bytes
建立時間: 2025/12/25 上午 10:00:00
最後修改: 2025/12/25 上午 10:30:00
最後存取: 2025/12/25 上午 10:30:00
是否唯讀: False
副檔名: .txt
```

### FileInfo 常用屬性

| 屬性 | 說明 | 型別 |
|------|------|------|
| `Name` | 檔案名稱 | string |
| `FullName` | 完整路徑 | string |
| `Extension` | 副檔名 | string |
| `Length` | 檔案大小（bytes） | long |
| `CreationTime` | 建立時間 | DateTime |
| `LastWriteTime` | 最後修改時間 | DateTime |
| `LastAccessTime` | 最後存取時間 | DateTime |
| `IsReadOnly` | 是否唯讀 | bool |
| `Exists` | 檔案是否存在 | bool |

### FileInfo 常用方法

```csharp
FileInfo fileInfo = new FileInfo("test.txt");

// 複製
fileInfo.CopyTo("backup.txt");

// 移動
fileInfo.MoveTo("newpath.txt");

// 刪除
fileInfo.Delete();

// 建立
FileInfo newFile = new FileInfo("new.txt");
using (StreamWriter writer = newFile.CreateText())
{
    writer.WriteLine("新檔案內容");
}
```

---

## 目錄操作 (Directory)

### 建立目錄

```csharp
string dirPath = "MyData";

if (!Directory.Exists(dirPath))
{
    Directory.CreateDirectory(dirPath);
    Console.WriteLine($"已建立目錄: {dirPath}");
}
else
{
    Console.WriteLine("目錄已存在");
}
```

### 列出檔案

```csharp
// 列出當前目錄的所有 .txt 檔案
string[] txtFiles = Directory.GetFiles(".", "*.txt");
Console.WriteLine("文字檔:");
foreach (string file in txtFiles)
{
    Console.WriteLine($"  {Path.GetFileName(file)}");
}

// 列出所有檔案
string[] allFiles = Directory.GetFiles(".");

// 列出特定副檔名
string[] csvFiles = Directory.GetFiles(".", "*.csv");
```

### 列出子目錄

```csharp
string[] directories = Directory.GetDirectories(".");
Console.WriteLine("子目錄:");
foreach (string dir in directories)
{
    Console.WriteLine($"  {Path.GetFileName(dir)}");
}
```

### 遞迴列出所有檔案

```csharp
// 包含所有子目錄
string[] allFiles = Directory.GetFiles(".", "*.*", SearchOption.AllDirectories);

foreach (string file in allFiles)
{
    Console.WriteLine(file);
}
```

### 刪除目錄

```csharp
string dirPath = "MyData";

if (Directory.Exists(dirPath))
{
    // 刪除空目錄
    Directory.Delete(dirPath);
    
    // 刪除目錄及其內容
    Directory.Delete(dirPath, true);  // recursive = true
}
```

### Directory 常用方法

| 方法 | 說明 |
|------|------|
| `CreateDirectory(path)` | 建立目錄 |
| `Delete(path)` | 刪除空目錄 |
| `Delete(path, true)` | 刪除目錄及內容 |
| `Exists(path)` | 檢查目錄是否存在 |
| `GetFiles(path)` | 取得檔案清單 |
| `GetFiles(path, pattern)` | 取得符合模式的檔案 |
| `GetDirectories(path)` | 取得子目錄清單 |
| `Move(source, dest)` | 移動目錄 |

---

## 路徑操作 (Path)

### Path.Combine - 組合路徑

```csharp
string dirPath = "MyData";
string fileName = "data.txt";

// ❌ 手動組合（不建議）
string path1 = dirPath + "\\" + fileName;  // Windows
string path2 = dirPath + "/" + fileName;   // Linux/Mac

// ✅ 使用 Path.Combine（跨平台）
string path = Path.Combine(dirPath, fileName);
Console.WriteLine($"組合路徑: {path}");
// 輸出: MyData\data.txt (Windows) 或 MyData/data.txt (Linux)
```

### 路徑資訊提取

```csharp
string path = Path.Combine("MyData", "data.txt");

Console.WriteLine($"檔案名稱: {Path.GetFileName(path)}");
// 輸出: data.txt

Console.WriteLine($"目錄名稱: {Path.GetDirectoryName(path)}");
// 輸出: MyData

Console.WriteLine($"副檔名: {Path.GetExtension(path)}");
// 輸出: .txt

Console.WriteLine($"無副檔名: {Path.GetFileNameWithoutExtension(path)}");
// 輸出: data

Console.WriteLine($"完整路徑: {Path.GetFullPath(path)}");
// 輸出: C:\Users\...\MyData\data.txt
```

### 其他實用方法

```csharp
// 變更副檔名
string newPath = Path.ChangeExtension("data.txt", ".csv");
// 結果: data.csv

// 取得暫存檔路徑
string tempPath = Path.GetTempPath();
// 結果: C:\Users\...\AppData\Local\Temp\

// 取得暫存檔名稱
string tempFile = Path.GetTempFileName();
// 結果: C:\Users\...\AppData\Local\Temp\tmp1234.tmp

// 取得隨機檔名
string randomName = Path.GetRandomFileName();
// 結果: a1b2c3d4.e5f
```

### Path 常用方法總覽

| 方法 | 說明 | 範例 |
|------|------|------|
| `Combine(path1, path2)` | 組合路徑 | `Path.Combine("dir", "file.txt")` |
| `GetFileName(path)` | 取得檔案名稱 | `"file.txt"` |
| `GetDirectoryName(path)` | 取得目錄名稱 | `"C:\\MyData"` |
| `GetExtension(path)` | 取得副檔名 | `".txt"` |
| `GetFileNameWithoutExtension(path)` | 無副檔名的檔名 | `"file"` |
| `GetFullPath(path)` | 取得完整路徑 | `"C:\\...\\file.txt"` |
| `ChangeExtension(path, ext)` | 變更副檔名 | `"file.csv"` |

---

## CSV 檔案處理

### 寫入 CSV 檔案

```csharp
static void WriteCSV(string path)
{
    using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
    {
        // 標題行
        writer.WriteLine("學號,姓名,科系,分數");
        
        // 資料行
        writer.WriteLine("S001,張小明,資訊工程,85");
        writer.WriteLine("S002,李小華,電機工程,92");
        writer.WriteLine("S003,王大偉,企業管理,78");
        writer.WriteLine("S004,陳小美,資訊工程,88");
    }
    Console.WriteLine($"CSV 檔案已寫入: {path}");
}
```

**檔案內容**（students.csv）：
```
學號,姓名,科系,分數
S001,張小明,資訊工程,85
S002,李小華,電機工程,92
S003,王大偉,企業管理,78
S004,陳小美,資訊工程,88
```

### 讀取 CSV 檔案

```csharp
static void ReadCSV(string path)
{
    Console.WriteLine($"\n讀取 CSV: {path}");
    Console.WriteLine(new string('-', 60));
    
    using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
    {
        string line;
        bool isFirstLine = true;
        
        while ((line = reader.ReadLine()) != null)
        {
            if (isFirstLine)
            {
                // 顯示標題
                Console.WriteLine(line);
                Console.WriteLine(new string('-', 60));
                isFirstLine = false;
            }
            else
            {
                // 分割資料
                string[] fields = line.Split(',');
                Console.WriteLine($"{fields[0],-8} {fields[1],-10} {fields[2],-12} {fields[3],3}");
            }
        }
    }
}
```

**執行結果**：
```
讀取 CSV: students.csv
------------------------------------------------------------
學號,姓名,科系,分數
------------------------------------------------------------
S001     張小明        資訊工程          85
S002     李小華        電機工程          92
S003     王大偉        企業管理          78
S004     陳小美        資訊工程          88
```

### CSV 處理進階

**使用類別存儲資料**：
```csharp
class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public int Score { get; set; }
}

static List<Student> ReadCSVToList(string path)
{
    List<Student> students = new List<Student>();
    
    using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
    {
        reader.ReadLine(); // 跳過標題行
        
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            string[] fields = line.Split(',');
            students.Add(new Student
            {
                Id = fields[0],
                Name = fields[1],
                Department = fields[2],
                Score = int.Parse(fields[3])
            });
        }
    }
    
    return students;
}
```

---

## 檔案操作進階

### 複製檔案

```csharp
string source = "test.txt";
string destination = "test_copy.txt";

if (File.Exists(source))
{
    // 複製檔案（不覆寫）
    File.Copy(source, destination);
    
    // 複製檔案（覆寫）
    File.Copy(source, destination, true);
    
    Console.WriteLine($"已複製 {source} 到 {destination}");
}
```

### 移動檔案

```csharp
string source = "test.txt";
string destination = "backup\\test.txt";

if (File.Exists(source))
{
    File.Move(source, destination);
    Console.WriteLine($"已移動 {source} 到 {destination}");
}
```

### 刪除檔案

```csharp
string filePath = "test_copy.txt";

if (File.Exists(filePath))
{
    File.Delete(filePath);
    Console.WriteLine($"已刪除 {filePath}");
}
```

### 檢查檔案/目錄是否存在

```csharp
// 檢查檔案
if (File.Exists("test.txt"))
{
    Console.WriteLine("檔案存在");
}

// 檢查目錄
if (Directory.Exists("MyData"))
{
    Console.WriteLine("目錄存在");
}
```

### 取得檔案屬性

```csharp
FileAttributes attr = File.GetAttributes("test.txt");

// 檢查是否為目錄
bool isDirectory = (attr & FileAttributes.Directory) == FileAttributes.Directory;

// 檢查是否唯讀
bool isReadOnly = (attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly;

// 檢查是否隱藏
bool isHidden = (attr & FileAttributes.Hidden) == FileAttributes.Hidden;
```

### 設定檔案屬性

```csharp
// 設為唯讀
File.SetAttributes("test.txt", FileAttributes.ReadOnly);

// 移除唯讀
File.SetAttributes("test.txt", FileAttributes.Normal);

// 設為隱藏
File.SetAttributes("test.txt", FileAttributes.Hidden);
```

---

## 錯誤處理

### 常見的檔案例外

| 例外類型 | 說明 | 常見原因 |
|---------|------|---------|
| `FileNotFoundException` | 檔案不存在 | 讀取不存在的檔案 |
| `DirectoryNotFoundException` | 目錄不存在 | 路徑中的目錄不存在 |
| `IOException` | I/O 錯誤 | 檔案被占用、磁碟空間不足 |
| `UnauthorizedAccessException` | 存取被拒 | 權限不足、檔案唯讀 |
| `PathTooLongException` | 路徑過長 | 路徑超過系統限制 |

### 完整的錯誤處理

```csharp
try
{
    string content = File.ReadAllText("not_exist.txt");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"檔案不存在: {ex.Message}");
}
catch (DirectoryNotFoundException ex)
{
    Console.WriteLine($"目錄不存在: {ex.Message}");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"存取被拒: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"IO 錯誤: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"未預期的錯誤: {ex.Message}");
}
```

### 安全的檔案操作範例

```csharp
static bool TryReadFile(string path, out string content)
{
    content = null;
    
    try
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("檔案不存在");
            return false;
        }
        
        content = File.ReadAllText(path, Encoding.UTF8);
        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"讀取檔案失敗: {ex.Message}");
        return false;
    }
}

// 使用
if (TryReadFile("test.txt", out string content))
{
    Console.WriteLine(content);
}
```

---

## 最佳實踐

### 1. 使用 using 語句

✅ **推薦**：
```csharp
using (StreamWriter writer = new StreamWriter("test.txt"))
{
    writer.WriteLine("Hello");
}  // 自動關閉
```

❌ **不推薦**：
```csharp
StreamWriter writer = new StreamWriter("test.txt");
writer.WriteLine("Hello");
writer.Close();  // 可能忘記關閉
```

### 2. 指定編碼

```csharp
// ✅ 明確指定 UTF-8（支援中文）
File.WriteAllText("test.txt", "中文內容", Encoding.UTF8);
File.ReadAllText("test.txt", Encoding.UTF8);

// ❌ 使用預設編碼（可能亂碼）
File.WriteAllText("test.txt", "中文內容");
```

### 3. 使用 Path.Combine

```csharp
// ✅ 跨平台
string path = Path.Combine("MyData", "file.txt");

// ❌ 只適用於 Windows
string path = "MyData\\file.txt";
```

### 4. 檢查檔案是否存在

```csharp
// ✅ 先檢查
if (File.Exists(path))
{
    string content = File.ReadAllText(path);
}

// ❌ 直接讀取（可能拋出例外）
string content = File.ReadAllText(path);
```

### 5. 適當的錯誤處理

```csharp
try
{
    // 檔案操作
}
catch (FileNotFoundException)
{
    // 處理檔案不存在
}
catch (IOException)
{
    // 處理 I/O 錯誤
}
```

### 6. 大檔案使用 Stream

```csharp
// ❌ 小檔案：一次讀取
string content = File.ReadAllText("small.txt");

// ✅ 大檔案：使用 Stream
using (StreamReader reader = new StreamReader("large.txt"))
{
    string line;
    while ((line = reader.ReadLine()) != null)
    {
        // 逐行處理
    }
}
```

### 7. 使用相對路徑或組態

```csharp
// ✅ 使用相對路徑
string path = Path.Combine("Data", "config.txt");

// ❌ 硬編碼絕對路徑
string path = "C:\\MyApp\\Data\\config.txt";
```

---

## 💡 重點整理

### 檔案讀寫方法選擇

| 需求 | 推薦方法 |
|------|---------|
| 小檔案一次寫入 | `File.WriteAllText()` |
| 小檔案一次讀取 | `File.ReadAllText()` |
| 多行寫入 | `File.WriteAllLines()` |
| 多行讀取 | `File.ReadAllLines()` |
| 附加內容 | `File.AppendAllText()` |
| 大檔案寫入 | `StreamWriter` |
| 大檔案讀取 | `StreamReader` |
| 逐行處理 | `StreamReader` |

### 核心類別功能

- **File**：靜態方法，簡單快速
- **FileInfo**：實例方法，檔案資訊
- **Directory**：目錄操作
- **Path**：路徑處理
- **StreamWriter**：文字寫入
- **StreamReader**：文字讀取

### 記住的要點

1. ✅ 使用 `using` 確保資源釋放
2. ✅ 使用 `Encoding.UTF8` 支援中文
3. ✅ 使用 `Path.Combine` 跨平台
4. ✅ 檢查檔案是否存在
5. ✅ 適當的例外處理
6. ✅ 大檔案使用 Stream

---

## 📝 練習題

### 基礎題

1. **文字檔讀寫**
   ```csharp
   // 建立一個程式：
   // 1. 寫入你的自我介紹到 intro.txt
   // 2. 讀取並顯示內容
   ```

2. **附加日誌**
   ```csharp
   // 建立一個日誌系統：
   // 每次執行程式時，附加一行時間戳記到 log.txt
   ```

3. **列出檔案**
   ```csharp
   // 列出當前目錄所有 .txt 檔案
   // 顯示檔案名稱和大小
   ```

### 進階題

4. **學生成績系統**
   ```csharp
   // 建立一個學生成績管理系統：
   // 1. 可以新增學生資料（學號、姓名、分數）到 CSV
   // 2. 可以讀取並顯示所有學生
   // 3. 可以計算平均分數
   ```

5. **檔案備份工具**
   ```csharp
   // 建立一個備份工具：
   // 1. 複製指定目錄的所有 .txt 檔案到 backup 資料夾
   // 2. 在檔名後加上時間戳記
   ```

6. **文字搜尋工具**
   ```csharp
   // 在指定檔案中搜尋關鍵字：
   // 1. 顯示包含關鍵字的行號和內容
   // 2. 計算出現次數
   ```

### 挑戰題

7. **檔案比較工具**
   ```csharp
   // 比較兩個文字檔案：
   // 1. 逐行比較
   // 2. 顯示不同的行
   ```

8. **CSV 資料分析**
   ```csharp
   // 讀取 students.csv：
   // 1. 計算各科系的平均分數
   // 2. 找出最高分和最低分
   // 3. 將結果寫入 report.txt
   ```

9. **目錄同步工具**
   ```csharp
   // 建立一個簡易同步工具：
   // 1. 比較兩個目錄
   // 2. 將新增/修改的檔案同步到目標目錄
   ```

---

## 🎯 實戰範例：學生成績管理系統

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

class StudentGradeSystem
{
    private const string FilePath = "students.csv";

    class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public int Score { get; set; }

        public override string ToString()
        {
            return $"{Id},{Name},{Department},{Score}";
        }
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n=== 學生成績管理系統 ===");
            Console.WriteLine("1. 新增學生");
            Console.WriteLine("2. 顯示所有學生");
            Console.WriteLine("3. 查詢學生");
            Console.WriteLine("4. 統計資訊");
            Console.WriteLine("5. 刪除學生");
            Console.WriteLine("0. 離開");
            Console.Write("\n請選擇功能: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    DisplayAllStudents();
                    break;
                case "3":
                    SearchStudent();
                    break;
                case "4":
                    ShowStatistics();
                    break;
                case "5":
                    DeleteStudent();
                    break;
                case "0":
                    return;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("學號: ");
        string id = Console.ReadLine();
        Console.Write("姓名: ");
        string name = Console.ReadLine();
        Console.Write("科系: ");
        string dept = Console.ReadLine();
        Console.Write("分數: ");
        int score = int.Parse(Console.ReadLine());

        Student student = new Student
        {
            Id = id,
            Name = name,
            Department = dept,
            Score = score
        };

        // 附加到檔案
        using (StreamWriter writer = new StreamWriter(FilePath, true, Encoding.UTF8))
        {
            writer.WriteLine(student.ToString());
        }

        Console.WriteLine("✓ 學生已新增");
    }

    static void DisplayAllStudents()
    {
        if (!File.Exists(FilePath))
        {
            Console.WriteLine("尚無學生資料");
            return;
        }

        List<Student> students = LoadStudents();

        Console.WriteLine("\n所有學生:");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"學號",-10} {"姓名",-10} {"科系",-15} {"分數",5}");
        Console.WriteLine(new string('-', 70));

        foreach (var student in students)
        {
            Console.WriteLine($"{student.Id,-10} {student.Name,-10} {student.Department,-15} {student.Score,5}");
        }
    }

    static void SearchStudent()
    {
        Console.Write("請輸入學號: ");
        string id = Console.ReadLine();

        List<Student> students = LoadStudents();
        Student student = students.FirstOrDefault(s => s.Id == id);

        if (student != null)
        {
            Console.WriteLine($"\n學號: {student.Id}");
            Console.WriteLine($"姓名: {student.Name}");
            Console.WriteLine($"科系: {student.Department}");
            Console.WriteLine($"分數: {student.Score}");
        }
        else
        {
            Console.WriteLine("找不到該學生");
        }
    }

    static void ShowStatistics()
    {
        List<Student> students = LoadStudents();

        if (students.Count == 0)
        {
            Console.WriteLine("尚無學生資料");
            return;
        }

        Console.WriteLine("\n統計資訊:");
        Console.WriteLine($"總學生數: {students.Count}");
        Console.WriteLine($"平均分數: {students.Average(s => s.Score):F2}");
        Console.WriteLine($"最高分: {students.Max(s => s.Score)}");
        Console.WriteLine($"最低分: {students.Min(s => s.Score)}");
        Console.WriteLine($"及格人數: {students.Count(s => s.Score >= 60)}");

        // 各科系統計
        var deptStats = students.GroupBy(s => s.Department)
            .Select(g => new
            {
                Department = g.Key,
                Count = g.Count(),
                Average = g.Average(s => s.Score)
            });

        Console.WriteLine("\n各科系統計:");
        foreach (var stat in deptStats)
        {
            Console.WriteLine($"{stat.Department}: {stat.Count} 人, 平均 {stat.Average:F2}");
        }
    }

    static void DeleteStudent()
    {
        Console.Write("請輸入要刪除的學號: ");
        string id = Console.ReadLine();

        List<Student> students = LoadStudents();
        int removed = students.RemoveAll(s => s.Id == id);

        if (removed > 0)
        {
            SaveStudents(students);
            Console.WriteLine("✓ 學生已刪除");
        }
        else
        {
            Console.WriteLine("找不到該學生");
        }
    }

    static List<Student> LoadStudents()
    {
        List<Student> students = new List<Student>();

        if (!File.Exists(FilePath))
            return students;

        using (StreamReader reader = new StreamReader(FilePath, Encoding.UTF8))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] fields = line.Split(',');
                students.Add(new Student
                {
                    Id = fields[0],
                    Name = fields[1],
                    Department = fields[2],
                    Score = int.Parse(fields[3])
                });
            }
        }

        return students;
    }

    static void SaveStudents(List<Student> students)
    {
        using (StreamWriter writer = new StreamWriter(FilePath, false, Encoding.UTF8))
        {
            foreach (var student in students)
            {
                writer.WriteLine(student.ToString());
            }
        }
    }
}
```

---

## 📚 延伸學習

- **二進位檔案讀寫**：`BinaryReader`、`BinaryWriter`
- **檔案壓縮**：`GZipStream`、`DeflateStream`
- **檔案監控**：`FileSystemWatcher`
- **非同步檔案操作**：`async`/`await` with File I/O
- **記憶體對映檔案**：`MemoryMappedFile`
- **JSON 檔案處理**：`System.Text.Json`
- **XML 檔案處理**：`XmlReader`、`XmlWriter`
