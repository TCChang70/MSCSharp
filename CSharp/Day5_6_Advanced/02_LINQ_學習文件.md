# C# LINQ 基礎 學習文件

## 📚 目錄
1. [什麼是 LINQ](#什麼是-linq)
2. [LINQ 的優勢](#linq-的優勢)
3. [基本語法：方法語法 vs 查詢語法](#基本語法方法語法-vs-查詢語法)
4. [篩選與投影](#篩選與投影)
5. [排序操作](#排序操作)
6. [聚合函數](#聚合函數)
7. [分組操作](#分組操作)
8. [元素操作](#元素操作)
9. [集合操作](#集合操作)
10. [分頁操作](#分頁操作)
11. [條件判斷](#條件判斷)
12. [複雜查詢與方法鏈接](#複雜查詢與方法鏈接)
13. [最佳實踐](#最佳實踐)

---

## 什麼是 LINQ

### 定義
**LINQ (Language Integrated Query)** = **語言整合查詢**

LINQ 是 C# 3.0 引入的功能，讓你可以使用類似 SQL 的語法來查詢和操作各種資料來源。

### 核心概念
```csharp
// 傳統方式：使用 foreach 和 if
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
List<int> evenNumbers = new List<int>();
foreach (int num in numbers)
{
    if (num % 2 == 0)
    {
        evenNumbers.Add(num);
    }
}

// LINQ 方式：簡潔優雅
var evenNumbers = numbers.Where(num => num % 2 == 0);
```

### LINQ 支援的資料來源
- **LINQ to Objects**：記憶體中的集合 (List, Array, IEnumerable)
- **LINQ to SQL**：SQL Server 資料庫
- **LINQ to Entities**：Entity Framework
- **LINQ to XML**：XML 文件

---

## LINQ 的優勢

### ✅ 優點

1. **程式碼簡潔**
   ```csharp
   // 傳統方式：10+ 行
   List<Student> result = new List<Student>();
   foreach (var student in students)
   {
       if (student.Score >= 80)
       {
           result.Add(student);
       }
   }
   
   // LINQ：1 行
   var result = students.Where(s => s.Score >= 80);
   ```

2. **可讀性高**
   ```csharp
   var topStudents = students
       .Where(s => s.Department == "資訊工程")
       .Where(s => s.Score >= 80)
       .OrderByDescending(s => s.Score)
       .Take(5);
   // 清楚表達意圖：篩選 → 排序 → 取前 5 名
   ```

3. **型別安全**
   ```csharp
   var result = students.Where(s => s.Score >= 80);
   // 編譯時期就能檢查錯誤，有 IntelliSense 支援
   ```

4. **延遲執行 (Deferred Execution)**
   ```csharp
   var query = students.Where(s => s.Score >= 80); // 不會立即執行
   
   students.Add(new Student { Score = 90 });       // 新增資料
   
   foreach (var s in query) { }  // 此時才執行查詢，包含新資料
   ```

---

## 基本語法：方法語法 vs 查詢語法

### 1. 方法語法 (Method Syntax) - **推薦**

```csharp
var result = students
    .Where(s => s.Score >= 80)
    .OrderBy(s => s.Name)
    .Select(s => new { s.Name, s.Score });
```

**特點**：
- 使用擴充方法 (Extension Methods)
- 使用 Lambda 表達式
- 可以鏈接多個方法
- 更靈活、更強大

### 2. 查詢語法 (Query Syntax)

```csharp
var result = from s in students
             where s.Score >= 80
             orderby s.Name
             select new { s.Name, s.Score };
```

**特點**：
- 類似 SQL 語法
- 可讀性較高（對熟悉 SQL 的人）
- 功能較受限

### 兩者對比

| 操作 | 方法語法 | 查詢語法 |
|------|---------|---------|
| 篩選 | `.Where(s => s.Score >= 80)` | `where s.Score >= 80` |
| 排序 | `.OrderBy(s => s.Name)` | `orderby s.Name` |
| 投影 | `.Select(s => s.Name)` | `select s.Name` |
| 分組 | `.GroupBy(s => s.Dept)` | `group s by s.Dept` |

### 建議
- **大多數情況使用方法語法**
- 某些複雜的多表連接（Join）可以考慮查詢語法

---

## 篩選與投影

### Where - 篩選資料

**語法**：
```csharp
collection.Where(predicate)
```

**範例**：
```csharp
// 篩選分數 >= 80 的學生
var highScorers = students.Where(s => s.Score >= 80);

// 多條件篩選
var result = students.Where(s => s.Score >= 80 && s.Age < 22);

// 鏈接多個 Where (等同於 &&)
var result = students
    .Where(s => s.Score >= 80)
    .Where(s => s.Age < 22);
```

**執行結果**：
```
[2] 李小華, 22歲, 電機工程, 分數: 92
[4] 陳小美, 20歲, 企業管理, 分數: 88
[5] 林志明, 23歲, 電機工程, 分數: 95
```

### Select - 投影（轉換）

**語法**：
```csharp
collection.Select(selector)
```

**範例**：
```csharp
// 只選取姓名和分數
var nameScores = students.Select(s => new { s.Name, s.Score });

// 投影成新型別
var simplified = students.Select(s => new 
{ 
    StudentName = s.Name,
    IsPassed = s.Score >= 60
});

// 投影成單一屬性
var names = students.Select(s => s.Name);
// 結果: ["張小明", "李小華", "王大偉", ...]

// 投影成計算值
var scores = students.Select(s => s.Score * 0.8);  // 打 8 折
```

**匿名型別 (Anonymous Type)**：
```csharp
var result = students.Select(s => new { s.Name, s.Score });
// new { ... } 建立匿名型別，屬性名稱自動推斷
```

---

## 排序操作

### OrderBy / OrderByDescending

**語法**：
```csharp
collection.OrderBy(keySelector)           // 升冪
collection.OrderByDescending(keySelector) // 降冪
```

**範例**：
```csharp
// 按分數升冪排序
var ascending = students.OrderBy(s => s.Score);

// 按分數降冪排序
var descending = students.OrderByDescending(s => s.Score);

// 按姓名排序
var byName = students.OrderBy(s => s.Name);
```

### ThenBy / ThenByDescending - 次要排序

**範例**：
```csharp
// 先按系所排序，相同系所再按分數排序
var sorted = students
    .OrderBy(s => s.Department)        // 主要排序
    .ThenByDescending(s => s.Score);   // 次要排序

// 多層次排序
var multiSort = students
    .OrderBy(s => s.Department)        // 第一優先：系所
    .ThenBy(s => s.Age)                // 第二優先：年齡
    .ThenByDescending(s => s.Score);   // 第三優先：分數
```

**執行結果**：
```
[5] 林志明, 23歲, 電機工程, 分數: 95
[2] 李小華, 22歲, 電機工程, 分數: 92
[4] 陳小美, 20歲, 企業管理, 分數: 88
[7] 趙大明, 22歲, 企業管理, 分數: 75
...
```

---

## 聚合函數

### 統計函數

```csharp
// 平均值
double avgScore = students.Average(s => s.Score);
// 結果: 83.00

// 總和
int totalScore = students.Sum(s => s.Score);
// 結果: 581

// 最大值
int maxScore = students.Max(s => s.Score);
// 結果: 95

// 最小值
int minScore = students.Min(s => s.Score);
// 結果: 68

// 計數
int count = students.Count();
// 結果: 7

// 帶條件的計數
int passedCount = students.Count(s => s.Score >= 60);
// 結果: 7
```

**完整範例**：
```csharp
Console.WriteLine($"平均分數: {students.Average(s => s.Score):F2}");
Console.WriteLine($"總分: {students.Sum(s => s.Score)}");
Console.WriteLine($"最高分: {students.Max(s => s.Score)}");
Console.WriteLine($"最低分: {students.Min(s => s.Score)}");
Console.WriteLine($"總學生數: {students.Count()}");
Console.WriteLine($"及格人數: {students.Count(s => s.Score >= 60)}");
```

**輸出**：
```
平均分數: 83.00
總分: 581
最高分: 95
最低分: 68
總學生數: 7
及格人數: 7
```

### 注意事項

```csharp
// ❌ 空集合會拋出例外
List<int> empty = new List<int>();
double avg = empty.Average();  // InvalidOperationException

// ✅ 使用 DefaultIfEmpty
double safeAvg = empty.DefaultIfEmpty(0).Average();  // 0

// ✅ 先檢查
if (students.Any())
{
    double avg = students.Average(s => s.Score);
}
```

---

## 分組操作

### GroupBy - 分組

**語法**：
```csharp
collection.GroupBy(keySelector)
```

**範例**：
```csharp
// 按系所分組
var groupedByDept = students.GroupBy(s => s.Department);

foreach (var group in groupedByDept)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()} 人):");
    foreach (var student in group)
    {
        Console.WriteLine($"  {student}");
    }
}
```

**執行結果**：
```
資訊工程 (3 人):
  [1] 張小明, 20歲, 資訊工程, 分數: 85
  [3] 王大偉, 21歲, 資訊工程, 分數: 78
  [6] 黃小芳, 21歲, 資訊工程, 分數: 68

電機工程 (2 人):
  [2] 李小華, 22歲, 電機工程, 分數: 92
  [5] 林志明, 23歲, 電機工程, 分數: 95

企業管理 (2 人):
  [4] 陳小美, 20歲, 企業管理, 分數: 88
  [7] 趙大明, 22歲, 企業管理, 分數: 75
```

### GroupBy 進階應用

```csharp
// 分組並計算每組的平均分數
var deptAverage = students
    .GroupBy(s => s.Department)
    .Select(g => new 
    { 
        Department = g.Key,
        AverageScore = g.Average(s => s.Score),
        Count = g.Count()
    });

foreach (var item in deptAverage)
{
    Console.WriteLine($"{item.Department}: 平均 {item.AverageScore:F2} 分 ({item.Count} 人)");
}
```

**輸出**：
```
資訊工程: 平均 77.00 分 (3 人)
電機工程: 平均 93.50 分 (2 人)
企業管理: 平均 81.50 分 (2 人)
```

**按分數區間分組**：
```csharp
var gradeGroups = students.GroupBy(s => 
{
    if (s.Score >= 90) return "優秀";
    if (s.Score >= 80) return "良好";
    if (s.Score >= 70) return "普通";
    return "待加強";
});
```

---

## 元素操作

### First / FirstOrDefault

**差異**：
- `First()`：找不到會拋出例外
- `FirstOrDefault()`：找不到會回傳預設值 (null 或 0)

```csharp
// First - 第一個元素
var first = students.First();
// 結果: 張小明

// First 帶條件
var firstCS = students.First(s => s.Department == "資訊工程");
// 結果: 張小明

// FirstOrDefault - 安全版本
var firstFailed = students.FirstOrDefault(s => s.Score < 60);
// 結果: null (沒找到)

// First - 會拋出例外
var failed = students.First(s => s.Score < 60);
// 拋出 InvalidOperationException
```

### Last / LastOrDefault

```csharp
// 最後一個元素
var last = students.Last();

// 最後一個符合條件的元素
var lastCS = students.LastOrDefault(s => s.Department == "資訊工程");
```

### Single / SingleOrDefault

**用途**：確保只有一個元素

```csharp
// 確保只有一個元素符合條件
var topStudent = students.Single(s => s.Score == 95);

// 如果有 0 個或 2+ 個符合條件，會拋出例外
var result = students.Single(s => s.Age == 20);  
// 拋出例外（有 2 個學生 20 歲）
```

### ElementAt / ElementAtOrDefault

```csharp
// 取得指定索引的元素
var third = students.ElementAt(2);  // 第 3 個學生

// 索引超出範圍回傳 null
var outOfRange = students.ElementAtOrDefault(100);  // null
```

---

## 集合操作

### Distinct - 去除重複

```csharp
// 取得所有不重複的系所
var departments = students.Select(s => s.Department).Distinct();

foreach (var dept in departments)
{
    Console.WriteLine(dept);
}
```

**輸出**：
```
資訊工程
電機工程
企業管理
```

**自訂比較**：
```csharp
// 去除重複的年齡
var uniqueAges = students.Select(s => s.Age).Distinct();
// 結果: [20, 22, 21, 23]
```

### Union / Intersect / Except

```csharp
List<int> list1 = new List<int> { 1, 2, 3, 4, 5 };
List<int> list2 = new List<int> { 4, 5, 6, 7, 8 };

// 聯集 (去除重複)
var union = list1.Union(list2);
// 結果: [1, 2, 3, 4, 5, 6, 7, 8]

// 交集
var intersect = list1.Intersect(list2);
// 結果: [4, 5]

// 差集 (在 list1 但不在 list2)
var except = list1.Except(list2);
// 結果: [1, 2, 3]
```

### Concat

```csharp
// 串接兩個集合 (不去除重複)
var combined = list1.Concat(list2);
// 結果: [1, 2, 3, 4, 5, 4, 5, 6, 7, 8]
```

---

## 分頁操作

### Skip / Take

**語法**：
```csharp
collection.Skip(count)  // 跳過前 n 個
collection.Take(count)  // 取前 n 個
```

**分頁範例**：
```csharp
int pageSize = 3;
int pageNumber = 1;  // 第 1 頁

// 第 1 頁 (索引 0-2)
var page1 = students
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

// 第 2 頁 (索引 3-5)
var page2 = students
    .Skip(3)
    .Take(3);

// 第 3 頁 (索引 6-8)
var page3 = students
    .Skip(6)
    .Take(3);
```

**執行結果**：
```
第 1 頁:
  [1] 張小明, 20歲, 資訊工程, 分數: 85
  [2] 李小華, 22歲, 電機工程, 分數: 92
  [3] 王大偉, 21歲, 資訊工程, 分數: 78

第 2 頁:
  [4] 陳小美, 20歲, 企業管理, 分數: 88
  [5] 林志明, 23歲, 電機工程, 分數: 95
  [6] 黃小芳, 21歲, 資訊工程, 分數: 68

第 3 頁:
  [7] 趙大明, 22歲, 企業管理, 分數: 75
```

### SkipWhile / TakeWhile

```csharp
int[] numbers = { 1, 3, 5, 2, 4, 6, 8 };

// 跳過所有小於 5 的數字（遇到 >= 5 就停止跳過）
var skipResult = numbers.SkipWhile(n => n < 5);
// 結果: [5, 2, 4, 6, 8]

// 取所有小於 5 的數字（遇到 >= 5 就停止）
var takeResult = numbers.TakeWhile(n => n < 5);
// 結果: [1, 3]
```

---

## 條件判斷

### Any - 是否有任何元素符合條件

```csharp
// 是否有任何元素
bool hasStudents = students.Any();
// 結果: true

// 是否有人滿分
bool hasPerfectScore = students.Any(s => s.Score == 100);
// 結果: false

// 是否有人不及格
bool hasFailure = students.Any(s => s.Score < 60);
// 結果: false

// 是否有資訊工程的學生
bool hasCS = students.Any(s => s.Department == "資訊工程");
// 結果: true
```

### All - 是否所有元素都符合條件

```csharp
// 所有人都及格嗎
bool allPassed = students.All(s => s.Score >= 60);
// 結果: true

// 所有人都是資訊工程嗎
bool allCS = students.All(s => s.Department == "資訊工程");
// 結果: false

// 所有人年齡都 >= 18
bool allAdult = students.All(s => s.Age >= 18);
// 結果: true
```

### Contains - 是否包含特定元素

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

bool hasThree = numbers.Contains(3);
// 結果: true

bool hasTen = numbers.Contains(10);
// 結果: false

// 對物件使用需要實作 Equals 或使用比較器
```

---

## 複雜查詢與方法鏈接

### 方法鏈接 (Method Chaining)

**優勢**：
- 每個方法回傳 IEnumerable，可以繼續鏈接
- 從左到右閱讀，邏輯清晰
- 延遲執行，效能優化

**範例**：
```csharp
// 資訊工程系、分數 >= 70、按分數排序
var complexQuery = students
    .Where(s => s.Department == "資訊工程")  // 第 1 步：篩選系所
    .Where(s => s.Score >= 70)              // 第 2 步：篩選分數
    .OrderByDescending(s => s.Score)        // 第 3 步：排序
    .Select(s => new { s.Name, s.Score });  // 第 4 步：投影

foreach (var item in complexQuery)
{
    Console.WriteLine($"{item.Name}: {item.Score}");
}
```

**執行結果**：
```
張小明: 85
王大偉: 78
```

### 實戰範例：完整的資料查詢

```csharp
// 需求：找出所有系所的前 3 名學生
var topStudentsByDept = students
    .GroupBy(s => s.Department)                    // 按系所分組
    .Select(g => new
    {
        Department = g.Key,
        TopStudents = g.OrderByDescending(s => s.Score)  // 每組按分數排序
                       .Take(3)                          // 取前 3 名
                       .ToList()
    });

foreach (var dept in topStudentsByDept)
{
    Console.WriteLine($"\n{dept.Department} 前三名:");
    foreach (var student in dept.TopStudents)
    {
        Console.WriteLine($"  {student.Name}: {student.Score}");
    }
}
```

### 查詢語法範例

```csharp
// 年齡 >= 21 的學生，按姓名排序
var queryResult = from s in students
                  where s.Age >= 21
                  orderby s.Name
                  select s;

foreach (var student in queryResult)
{
    Console.WriteLine(student);
}
```

**輸出**：
```
[3] 王大偉, 21歲, 資訊工程, 分數: 78
[5] 林志明, 23歲, 電機工程, 分數: 95
[7] 趙大明, 22歲, 企業管理, 分數: 75
[6] 黃小芳, 21歲, 資訊工程, 分數: 68
```

---

## 最佳實踐

### 1. 延遲執行 vs 立即執行

**延遲執行 (Deferred Execution)**：
```csharp
var query = students.Where(s => s.Score >= 80);  // 不會立即執行

students.Add(new Student { Score = 90 });        // 新增資料

foreach (var s in query) { }  // 現在才執行，會包含新資料
```

**立即執行 (Immediate Execution)**：
```csharp
// 使用 ToList(), ToArray(), Count(), First() 等會立即執行
var list = students.Where(s => s.Score >= 80).ToList();  // 立即執行

students.Add(new Student { Score = 90 });  // 不影響 list
```

**何時使用 ToList()**：
```csharp
// ✅ 需要多次迭代
var highScorers = students.Where(s => s.Score >= 80).ToList();
foreach (var s in highScorers) { }  // 第 1 次迭代
foreach (var s in highScorers) { }  // 第 2 次迭代（不會重新查詢）

// ❌ 只迭代一次不需要 ToList()
var highScorers = students.Where(s => s.Score >= 80);
foreach (var s in highScorers) { }  // 只迭代一次
```

### 2. 避免在迴圈中查詢

❌ **不好**：
```csharp
foreach (var dept in departments)
{
    // 每次迭代都查詢一次，效能差
    var count = students.Where(s => s.Department == dept).Count();
}
```

✅ **好**：
```csharp
// 先分組，一次查詢完成
var deptCounts = students.GroupBy(s => s.Department)
                         .ToDictionary(g => g.Key, g => g.Count());
```

### 3. 使用 FirstOrDefault 而非 First

```csharp
// ❌ 可能拋出例外
var student = students.First(s => s.Id == 999);

// ✅ 安全處理
var student = students.FirstOrDefault(s => s.Id == 999);
if (student != null)
{
    // 處理
}
```

### 4. 合理使用 Any 代替 Count

```csharp
// ❌ 效能較差（會計算所有元素）
if (students.Where(s => s.Score >= 80).Count() > 0)
{
}

// ✅ 效能較好（找到第一個就停止）
if (students.Any(s => s.Score >= 80))
{
}
```

### 5. 選擇適當的資料結構

```csharp
// 需要索引存取 → Array 或 List
var array = students.Where(s => s.Score >= 80).ToArray();

// 需要快速查找 → Dictionary
var dict = students.ToDictionary(s => s.Id);

// 需要唯一值 → HashSet
var departments = students.Select(s => s.Department).ToHashSet();
```

### 6. 避免過長的鏈接

❌ **難以閱讀**：
```csharp
var result = students.Where(s => s.Age >= 20).Where(s => s.Score >= 80).OrderBy(s => s.Name).Select(s => new { s.Name, s.Score }).Take(10).ToList();
```

✅ **良好格式**：
```csharp
var result = students
    .Where(s => s.Age >= 20)
    .Where(s => s.Score >= 80)
    .OrderBy(s => s.Name)
    .Select(s => new { s.Name, s.Score })
    .Take(10)
    .ToList();
```

### 7. 使用具名變數提升可讀性

```csharp
// ✅ 中間結果使用變數
var adultStudents = students.Where(s => s.Age >= 18);
var topStudents = adultStudents.Where(s => s.Score >= 80);
var sortedStudents = topStudents.OrderByDescending(s => s.Score);
```

---

## 💡 重點整理

### 常用方法速查表

| 方法 | 用途 | 回傳型別 | 立即執行 |
|------|------|---------|---------|
| `Where` | 篩選 | IEnumerable | ❌ |
| `Select` | 投影 | IEnumerable | ❌ |
| `OrderBy` | 排序 | IOrderedEnumerable | ❌ |
| `GroupBy` | 分組 | IEnumerable<IGrouping> | ❌ |
| `First` | 取第一個 | T | ✅ |
| `FirstOrDefault` | 取第一個（安全） | T | ✅ |
| `Count` | 計數 | int | ✅ |
| `Any` | 是否存在 | bool | ✅ |
| `All` | 是否全部符合 | bool | ✅ |
| `Sum` | 總和 | numeric | ✅ |
| `Average` | 平均 | double | ✅ |
| `Max` | 最大值 | T | ✅ |
| `Min` | 最小值 | T | ✅ |
| `Take` | 取前 n 個 | IEnumerable | ❌ |
| `Skip` | 跳過前 n 個 | IEnumerable | ❌ |
| `Distinct` | 去除重複 | IEnumerable | ❌ |
| `ToList` | 轉成 List | List<T> | ✅ |
| `ToArray` | 轉成陣列 | T[] | ✅ |

### 核心概念
1. **LINQ = 查詢各種資料來源的統一語法**
2. **方法語法 > 查詢語法**（更靈活）
3. **延遲執行**：查詢定義時不執行，迭代時才執行
4. **方法鏈接**：每個方法回傳 IEnumerable，可繼續串接
5. **Lambda 表達式**：`s => s.Score >= 80`

---

## 📝 練習題

### 基礎題

1. **篩選與排序**
   ```csharp
   // 找出所有 20 歲以上的學生，按分數降冪排序
   var result = students.?
   ```

2. **聚合計算**
   ```csharp
   // 計算資訊工程系的平均分數
   double avgScore = students.?
   ```

3. **投影**
   ```csharp
   // 取得所有學生的姓名列表
   var names = students.?
   ```

### 進階題

4. **複雜篩選**
   ```csharp
   // 找出分數前 3 名且年齡 <= 21 的學生
   var topYoung = students.?
   ```

5. **分組統計**
   ```csharp
   // 統計每個系所的學生人數和平均分數
   var deptStats = students.?
   ```

6. **分頁實作**
   ```csharp
   // 實作一個通用的分頁方法
   public static IEnumerable<T> GetPage<T>(
       IEnumerable<T> source, 
       int pageNumber, 
       int pageSize)
   {
       // 你的程式碼
   }
   ```

### 挑戰題

7. **多條件排序**
   ```csharp
   // 先按系所排序，同系所按分數降冪，同分數按年齡升冪
   var sorted = students.?
   ```

8. **成績等級統計**
   ```csharp
   // 統計各等級人數：優秀(>=90)、良好(80-89)、普通(70-79)、待加強(<70)
   var gradeStats = students.?
   ```

9. **找出每個系所的最高分學生**
   ```csharp
   var topByDept = students.?
   ```

---

## 🎯 實戰範例：學生管理系統查詢

```csharp
class StudentQuerySystem
{
    private List<Student> students;

    // 1. 搜尋學生
    public IEnumerable<Student> SearchByName(string keyword)
    {
        return students.Where(s => s.Name.Contains(keyword));
    }

    // 2. 取得排行榜
    public IEnumerable<Student> GetTopStudents(int count)
    {
        return students
            .OrderByDescending(s => s.Score)
            .Take(count);
    }

    // 3. 系所統計
    public Dictionary<string, double> GetDepartmentStats()
    {
        return students
            .GroupBy(s => s.Department)
            .ToDictionary(
                g => g.Key,
                g => g.Average(s => s.Score)
            );
    }

    // 4. 成績分析
    public object GetScoreAnalysis()
    {
        return new
        {
            Total = students.Count(),
            Average = students.Average(s => s.Score),
            Highest = students.Max(s => s.Score),
            Lowest = students.Min(s => s.Score),
            PassRate = students.Count(s => s.Score >= 60) * 100.0 / students.Count()
        };
    }

    // 5. 分頁查詢
    public IEnumerable<Student> GetPage(int pageNumber, int pageSize)
    {
        return students
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);
    }

    // 6. 條件篩選
    public IEnumerable<Student> AdvancedSearch(
        string department = null,
        int? minScore = null,
        int? maxAge = null)
    {
        var query = students.AsEnumerable();

        if (department != null)
            query = query.Where(s => s.Department == department);

        if (minScore.HasValue)
            query = query.Where(s => s.Score >= minScore.Value);

        if (maxAge.HasValue)
            query = query.Where(s => s.Age <= maxAge.Value);

        return query;
    }
}
```

---

## 📚 延伸學習

- **LINQ to SQL**：查詢資料庫
- **LINQ to XML**：處理 XML 文件
- **LINQ 效能優化**：IQueryable vs IEnumerable
- **平行 LINQ (PLINQ)**：多執行緒查詢
- **Expression Trees**：LINQ 的底層實作
- **自訂 LINQ 擴充方法**
