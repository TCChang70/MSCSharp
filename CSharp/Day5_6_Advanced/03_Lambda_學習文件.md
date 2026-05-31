# C# Lambda 表達式 學習文件

## 📚 目錄
1. [什麼是 Lambda 表達式](#什麼是-lambda-表達式)
2. [Lambda 的語法](#lambda-的語法)
3. [委派與 Lambda](#委派與-lambda)
4. [Func 和 Action](#func-和-action)
5. [Lambda 的各種形式](#lambda-的各種形式)
6. [Lambda 與 LINQ](#lambda-與-linq)
7. [Lambda 與集合操作](#lambda-與集合操作)
8. [Lambda 閉包 (Closure)](#lambda-閉包-closure)
9. [最佳實踐](#最佳實踐)
10. [常見應用場景](#常見應用場景)

---

## 什麼是 Lambda 表達式

### 定義
**Lambda 表達式**是一種簡潔的**匿名函式**寫法，用於建立委派或表達式樹。

### Lambda 的由來
- 名稱來自數學中的 **λ 演算 (Lambda Calculus)**
- C# 3.0 引入
- 簡化委派的語法

### 為什麼需要 Lambda？

**傳統委派方式**：
```csharp
// 1. 定義委派型別
delegate int MathOperation(int a, int b);

// 2. 定義方法
static int Add(int a, int b)
{
    return a + b;
}

// 3. 使用委派
MathOperation add = Add;
Console.WriteLine(add(5, 3));  // 8
```

**使用 Lambda 表達式**：
```csharp
// 一行搞定！
MathOperation add = (a, b) => a + b;
Console.WriteLine(add(5, 3));  // 8
```

**優勢**：
- ✅ **簡潔**：不需要定義額外的方法
- ✅ **靈活**：可以在任何地方使用
- ✅ **可讀性**：直觀表達邏輯
- ✅ **內聯**：程式碼集中在一處

---

## Lambda 的語法

### 基本結構

```
(參數列表) => 表達式或程式碼區塊
    ↓         ↓        ↓
  輸入    Lambda運算子   輸出
```

### Lambda 運算子
- **`=>`** 讀作 "goes to" 或 "變成"
- 左邊：參數
- 右邊：表達式或程式碼區塊

### 語法格式

#### 1. 單一表達式（最常見）
```csharp
(a, b) => a + b
```

#### 2. 多行程式碼區塊
```csharp
(a, b) => 
{
    int result = a + b;
    return result;
}
```

#### 3. 單一參數（可省略括號）
```csharp
x => x * x
```

#### 4. 無參數
```csharp
() => "Hello"
```

---

## 委派與 Lambda

### 傳統委派

```csharp
// 定義委派型別
delegate int MathOperation(int a, int b);

// 傳統方法
static int Add(int a, int b)
{
    return a + b;
}

// 使用
MathOperation add = Add;
Console.WriteLine(add(5, 3));  // 8
```

### Lambda 表達式

```csharp
// 定義委派型別
delegate int MathOperation(int a, int b);

// Lambda 表達式
MathOperation add = (a, b) => a + b;
MathOperation subtract = (a, b) => a - b;
MathOperation multiply = (a, b) => a * b;
MathOperation divide = (a, b) => a / b;

Console.WriteLine($"10 + 5 = {add(10, 5)}");        // 15
Console.WriteLine($"10 - 5 = {subtract(10, 5)}");   // 5
Console.WriteLine($"10 * 5 = {multiply(10, 5)}");   // 50
Console.WriteLine($"10 / 5 = {divide(10, 5)}");     // 2
```

### 匿名方法 vs Lambda

**匿名方法 (C# 2.0)**：
```csharp
MathOperation add = delegate(int a, int b) 
{ 
    return a + b; 
};
```

**Lambda 表達式 (C# 3.0+)**：
```csharp
MathOperation add = (a, b) => a + b;
```

**建議**：優先使用 Lambda 表達式，更簡潔。

---

## Func 和 Action

### Func<T, TResult> - 有回傳值

**語法**：
```csharp
Func<輸入1, 輸入2, ..., 輸出>
```

**範例**：
```csharp
// Func<int, int> - 接受 int，回傳 int
Func<int, int> square = x => x * x;
Console.WriteLine(square(5));  // 25

// Func<int, bool> - 接受 int，回傳 bool
Func<int, bool> isEven = n => n % 2 == 0;
Console.WriteLine(isEven(10));  // True

// Func<int, int, int> - 接受兩個 int，回傳 int
Func<int, int, int> add = (a, b) => a + b;
Console.WriteLine(add(3, 4));  // 7

// Func<string, int> - 接受 string，回傳 int
Func<string, int> getLength = str => str.Length;
Console.WriteLine(getLength("Hello"));  // 5
```

**Func 的泛型參數**：
```csharp
Func<T1, TResult>           // 1 個輸入參數
Func<T1, T2, TResult>       // 2 個輸入參數
Func<T1, T2, T3, TResult>   // 3 個輸入參數
// ... 最多 16 個輸入參數
```

### Action<T> - 無回傳值

**語法**：
```csharp
Action<輸入1, 輸入2, ...>
```

**範例**：
```csharp
// Action<string> - 接受 string，無回傳值
Action<string> printUpper = str => Console.WriteLine(str.ToUpper());
printUpper("hello world");  // HELLO WORLD

// Action<int, int> - 接受兩個 int，無回傳值
Action<int, int> printSum = (a, b) => Console.WriteLine($"{a} + {b} = {a + b}");
printSum(5, 3);  // 5 + 3 = 8

// Action (無參數)
Action greet = () => Console.WriteLine("Hello!");
greet();  // Hello!
```

### Func vs Action 比較

| 特性 | Func | Action |
|------|------|--------|
| 回傳值 | ✅ 有 | ❌ 無 (void) |
| 最後一個泛型參數 | 回傳型別 | 不是回傳型別 |
| 使用時機 | 需要計算結果 | 執行動作（如列印） |

```csharp
// Func - 有回傳值
Func<int, int, int> add = (a, b) => a + b;
int result = add(5, 3);  // 可以接收回傳值

// Action - 無回傳值
Action<int, int> printSum = (a, b) => Console.WriteLine(a + b);
printSum(5, 3);  // 只執行，沒有回傳值
```

---

## Lambda 的各種形式

### 1. 無參數

```csharp
Func<string> getMessage = () => "Hello Lambda!";
Console.WriteLine(getMessage());  // Hello Lambda!

Action sayHello = () => Console.WriteLine("Hello!");
sayHello();  // Hello!
```

### 2. 單一參數（可省略括號）

```csharp
// 有括號
Func<int, int> square1 = (x) => x * x;

// 省略括號（推薦）
Func<int, int> square2 = x => x * x;

Console.WriteLine(square2(5));  // 25
```

### 3. 多個參數

```csharp
Func<int, int, int> add = (a, b) => a + b;
Func<int, int, int, int> sum = (a, b, c) => a + b + c;

Console.WriteLine(add(3, 4));      // 7
Console.WriteLine(sum(1, 2, 3));   // 6
```

### 4. 單一表達式

```csharp
Func<int, bool> isPositive = x => x > 0;
Func<string, string> toUpper = str => str.ToUpper();
```

### 5. 多行程式碼區塊

```csharp
Func<int, int, string> compare = (a, b) =>
{
    if (a > b) 
        return $"{a} 大於 {b}";
    else if (a < b) 
        return $"{a} 小於 {b}";
    else 
        return $"{a} 等於 {b}";
};

Console.WriteLine(compare(10, 5));  // 10 大於 5
Console.WriteLine(compare(3, 8));   // 3 小於 8
Console.WriteLine(compare(7, 7));   // 7 等於 7
```

**注意**：多行 Lambda 必須使用 `return` 關鍵字。

### 6. 明確指定型別

```csharp
// 型別推斷（編譯器自動推斷）
Func<int, int> square1 = x => x * x;

// 明確指定型別
Func<int, int> square2 = (int x) => x * x;
```

---

## Lambda 與 LINQ

### Where - 篩選

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Lambda 篩選偶數
var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
Console.WriteLine(string.Join(", ", evenNumbers));  // 2, 4, 6, 8, 10

// Lambda 篩選大於 5 的數字
var greaterThan5 = numbers.Where(n => n > 5).ToList();
Console.WriteLine(string.Join(", ", greaterThan5));  // 6, 7, 8, 9, 10
```

### Select - 投影

```csharp
// 計算平方
var squares = numbers.Select(n => n * n).ToList();
Console.WriteLine(string.Join(", ", squares));  
// 1, 4, 9, 16, 25, 36, 49, 64, 81, 100

// 轉換成字串
var strings = numbers.Select(n => $"數字: {n}").ToList();
Console.WriteLine(string.Join(", ", strings));
// 數字: 1, 數字: 2, ...
```

### OrderBy - 排序

```csharp
// 降序排序
var descending = numbers.OrderByDescending(n => n).ToList();
Console.WriteLine(string.Join(", ", descending));
// 10, 9, 8, 7, 6, 5, 4, 3, 2, 1

// 按絕對值與 5 的距離排序
var byDistance = numbers.OrderBy(n => Math.Abs(n - 5)).ToList();
// 5, 4, 6, 3, 7, 2, 8, 1, 9, 10
```

### 鏈接多個 Lambda

```csharp
var result = numbers
    .Where(n => n % 2 == 0)      // 篩選偶數
    .Select(n => n * n)          // 計算平方
    .OrderByDescending(n => n)   // 降序排序
    .Take(3)                     // 取前 3 個
    .ToList();

Console.WriteLine(string.Join(", ", result));  // 100, 64, 36
```

---

## Lambda 與集合操作

### List 的 Lambda 方法

#### FindAll - 找出所有符合條件的元素

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

var evenNumbers = numbers.FindAll(n => n % 2 == 0);
// 結果: [2, 4, 6, 8, 10]
```

#### Find - 找出第一個符合條件的元素

```csharp
var firstEven = numbers.Find(n => n % 2 == 0);
// 結果: 2

var firstGreaterThan5 = numbers.Find(n => n > 5);
// 結果: 6
```

#### Exists - 檢查是否存在符合條件的元素

```csharp
bool hasEven = numbers.Exists(n => n % 2 == 0);
// 結果: true

bool hasNegative = numbers.Exists(n => n < 0);
// 結果: false
```

### 字串集合操作

```csharp
List<string> fruits = new List<string> 
{ 
    "Apple", "Banana", "Cherry", "Date", "Elderberry" 
};

// 篩選長度 > 5 的水果
var longFruits = fruits.Where(f => f.Length > 5).ToList();
// 結果: ["Banana", "Cherry", "Elderberry"]

// 轉換成大寫
var upperFruits = fruits.Select(f => f.ToUpper()).ToList();
// 結果: ["APPLE", "BANANA", "CHERRY", "DATE", "ELDERBERRY"]

// 排序
var sorted = fruits.OrderBy(f => f).ToList();
// 結果: ["Apple", "Banana", "Cherry", "Date", "Elderberry"]
```

### 自訂物件操作

```csharp
class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

List<Product> products = new List<Product>
{
    new Product { Name = "筆記型電腦", Price = 30000, Stock = 5 },
    new Product { Name = "滑鼠", Price = 500, Stock = 20 },
    new Product { Name = "鍵盤", Price = 1500, Stock = 15 },
    new Product { Name = "螢幕", Price = 8000, Stock = 8 }
};

// 篩選價格 > 1000 的產品
var expensiveProducts = products.Where(p => p.Price > 1000);
foreach (var p in expensiveProducts)
{
    Console.WriteLine($"{p.Name}: ${p.Price}");
}
// 輸出:
// 筆記型電腦: $30000
// 鍵盤: $1500
// 螢幕: $8000

// 按價格排序
var sortedByPrice = products.OrderBy(p => p.Price);
foreach (var p in sortedByPrice)
{
    Console.WriteLine($"{p.Name}: ${p.Price}");
}
// 輸出:
// 滑鼠: $500
// 鍵盤: $1500
// 螢幕: $8000
// 筆記型電腦: $30000

// 計算總庫存價值
var totalValue = products.Sum(p => p.Price * p.Stock);
Console.WriteLine($"總庫存價值: ${totalValue:N0}");
// 輸出: 總庫存價值: $201,500
```

---

## Lambda 閉包 (Closure)

### 什麼是閉包？

**閉包**是指 Lambda 表達式可以**捕捉外部變數**，即使在外部作用域結束後仍可使用。

### 基本範例

```csharp
int multiplier = 5;
Func<int, int> multiply = x => x * multiplier;

Console.WriteLine(multiply(3));  // 15 (3 * 5)

// 修改外部變數
multiplier = 10;
Console.WriteLine(multiply(3));  // 30 (3 * 10)
```

**說明**：
- Lambda `x => x * multiplier` 捕捉了外部變數 `multiplier`
- 當 `multiplier` 改變時，Lambda 的行為也改變

### 閉包的實際應用

```csharp
// 建立一個產生器
Func<int, Func<int, int>> CreateMultiplier = factor =>
{
    return x => x * factor;  // 捕捉 factor
};

var multiplyBy2 = CreateMultiplier(2);
var multiplyBy5 = CreateMultiplier(5);

Console.WriteLine(multiplyBy2(10));  // 20
Console.WriteLine(multiplyBy5(10));  // 50
```

### 閉包的陷阱

❌ **常見錯誤**：
```csharp
List<Func<int>> functions = new List<Func<int>>();

for (int i = 0; i < 5; i++)
{
    functions.Add(() => i);  // 所有 Lambda 都捕捉同一個 i
}

foreach (var func in functions)
{
    Console.WriteLine(func());  // 全部輸出 5！
}
```

✅ **正確做法**：
```csharp
List<Func<int>> functions = new List<Func<int>>();

for (int i = 0; i < 5; i++)
{
    int temp = i;  // 建立區域變數
    functions.Add(() => temp);
}

foreach (var func in functions)
{
    Console.WriteLine(func());  // 輸出 0, 1, 2, 3, 4
}
```

---

## 最佳實踐

### 1. 保持簡潔

✅ **好的 Lambda**：
```csharp
var adults = people.Where(p => p.Age >= 18);
var names = people.Select(p => p.Name);
```

❌ **過於複雜的 Lambda**：
```csharp
var result = people.Where(p => 
{
    if (p.Age >= 18 && p.Age <= 65)
    {
        if (p.Country == "Taiwan" || p.Country == "Japan")
        {
            return p.Income > 50000;
        }
    }
    return false;
});
```

✅ **改進：抽出方法**：
```csharp
bool IsValidPerson(Person p)
{
    if (p.Age < 18 || p.Age > 65) return false;
    if (p.Country != "Taiwan" && p.Country != "Japan") return false;
    return p.Income > 50000;
}

var result = people.Where(IsValidPerson);
```

### 2. 使用有意義的參數名稱

❌ **不好**：
```csharp
var result = students.Where(x => x.Score >= 80);
```

✅ **好**：
```csharp
var result = students.Where(student => student.Score >= 80);
// 或更簡潔
var result = students.Where(s => s.Score >= 80);
```

### 3. 單一表達式優先於多行

✅ **優先使用**：
```csharp
Func<int, int> square = x => x * x;
```

❌ **避免不必要的多行**：
```csharp
Func<int, int> square = x => 
{
    return x * x;
};
```

### 4. 適當使用 Func 和 Action

```csharp
// ✅ 需要回傳值 → Func
Func<int, bool> isEven = n => n % 2 == 0;

// ✅ 不需要回傳值 → Action
Action<string> log = msg => Console.WriteLine(msg);
```

### 5. 避免副作用

❌ **不好（有副作用）**：
```csharp
int count = 0;
var result = numbers.Where(n => 
{
    count++;  // 副作用：修改外部變數
    return n > 5;
});
```

✅ **好（無副作用）**：
```csharp
var result = numbers.Where(n => n > 5);
int count = result.Count();
```

### 6. 傳遞 Lambda 給方法

```csharp
static void ProcessNumbers(List<int> numbers, Func<int, int> operation, string description)
{
    Console.WriteLine($"{description}:");
    var results = numbers.Select(operation).ToList();
    Console.WriteLine(string.Join(", ", results));
}

// 使用
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
ProcessNumbers(numbers, n => n * 2, "雙倍");
ProcessNumbers(numbers, n => n * n, "平方");
```

**輸出**：
```
雙倍:
2, 4, 6, 8, 10
平方:
1, 4, 9, 16, 25
```

---

## 常見應用場景

### 1. 事件處理

```csharp
button.Click += (sender, e) => 
{
    Console.WriteLine("按鈕被點擊了！");
};
```

### 2. LINQ 查詢

```csharp
var highScorers = students
    .Where(s => s.Score >= 80)
    .OrderByDescending(s => s.Score)
    .Select(s => new { s.Name, s.Score });
```

### 3. 非同步程式設計

```csharp
Task.Run(() => 
{
    // 背景執行的工作
    Console.WriteLine("背景工作執行中...");
});
```

### 4. 委派與回呼

```csharp
void ProcessData(Action<string> callback)
{
    // 處理資料...
    callback("處理完成");
}

ProcessData(message => Console.WriteLine(message));
```

### 5. 動態排序

```csharp
List<Product> SortProducts(List<Product> products, string sortBy)
{
    return sortBy switch
    {
        "name" => products.OrderBy(p => p.Name).ToList(),
        "price" => products.OrderBy(p => p.Price).ToList(),
        "stock" => products.OrderBy(p => p.Stock).ToList(),
        _ => products
    };
}
```

### 6. 資料轉換

```csharp
// DTO 轉換
var userDtos = users.Select(u => new UserDto
{
    FullName = $"{u.FirstName} {u.LastName}",
    EmailAddress = u.Email,
    MemberSince = u.CreatedDate.Year
});
```

### 7. 條件篩選

```csharp
IEnumerable<Product> FilterProducts(
    List<Product> products,
    decimal? minPrice = null,
    decimal? maxPrice = null,
    string category = null)
{
    var query = products.AsEnumerable();

    if (minPrice.HasValue)
        query = query.Where(p => p.Price >= minPrice.Value);

    if (maxPrice.HasValue)
        query = query.Where(p => p.Price <= maxPrice.Value);

    if (!string.IsNullOrEmpty(category))
        query = query.Where(p => p.Category == category);

    return query;
}
```

---

## 💡 重點整理

### Lambda 表達式核心概念

1. **語法**：`(參數) => 表達式或程式碼區塊`
2. **本質**：匿名函式，簡化委派的寫法
3. **優勢**：簡潔、靈活、可讀性高

### Func vs Action

| 特性 | Func | Action |
|------|------|--------|
| 回傳值 | 有 | 無 |
| 語法 | `Func<輸入, 輸出>` | `Action<輸入>` |
| 範例 | `Func<int, bool> isEven = n => n % 2 == 0;` | `Action<string> print = s => Console.WriteLine(s);` |

### Lambda 形式

```csharp
// 無參數
() => expression

// 單一參數（可省略括號）
x => expression

// 多個參數
(x, y) => expression

// 多行程式碼
(x, y) => 
{
    // 多行程式碼
    return result;
}
```

### 最佳實踐

- ✅ 保持簡潔，單一職責
- ✅ 使用有意義的參數名稱
- ✅ 優先使用單一表達式
- ✅ 避免副作用
- ✅ 複雜邏輯抽出成方法

---

## 📝 練習題

### 基礎題

1. **基本 Lambda**
   ```csharp
   // 建立一個 Lambda 計算兩數的最大值
   Func<int, int, int> max = ?
   
   Console.WriteLine(max(10, 5));  // 應輸出 10
   ```

2. **字串處理**
   ```csharp
   // 建立一個 Lambda 判斷字串是否為迴文
   Func<string, bool> isPalindrome = ?
   
   Console.WriteLine(isPalindrome("radar"));  // true
   Console.WriteLine(isPalindrome("hello"));  // false
   ```

3. **集合篩選**
   ```csharp
   List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
   
   // 使用 Lambda 找出所有 3 的倍數
   var multiplesOf3 = ?
   ```

### 進階題

4. **物件操作**
   ```csharp
   class Book
   {
       public string Title { get; set; }
       public string Author { get; set; }
       public int Year { get; set; }
       public decimal Price { get; set; }
   }
   
   List<Book> books = new List<Book> { /* ... */ };
   
   // a. 找出 2020 年後出版且價格 < 500 的書
   // b. 按作者名稱排序
   // c. 計算所有書的平均價格
   // d. 找出最貴的書
   ```

5. **複雜查詢**
   ```csharp
   // 建立一個方法，接受 List<int> 和兩個 Lambda
   // 先用第一個 Lambda 篩選，再用第二個 Lambda 轉換
   static List<TResult> FilterAndMap<T, TResult>(
       List<T> source,
       Func<T, bool> filter,
       Func<T, TResult> map)
   {
       // 你的實作
   }
   ```

### 挑戰題

6. **閉包應用**
   ```csharp
   // 建立一個計數器產生器
   // 每次呼叫回傳的函式，計數器加 1
   Func<Func<int>> CreateCounter = () =>
   {
       // 你的實作
   };
   
   var counter1 = CreateCounter();
   Console.WriteLine(counter1());  // 1
   Console.WriteLine(counter1());  // 2
   
   var counter2 = CreateCounter();
   Console.WriteLine(counter2());  // 1（獨立的計數器）
   ```

7. **動態委派**
   ```csharp
   // 建立一個方法，根據運算子字串回傳對應的 Lambda
   Func<int, int, int> GetOperation(string op)
   {
       // 你的實作
       // 支援 "+", "-", "*", "/"
   }
   
   var add = GetOperation("+");
   Console.WriteLine(add(10, 5));  // 15
   ```

8. **鏈式計算**
   ```csharp
   // 建立一個計算器類別，支援鏈式呼叫
   class Calculator
   {
       private int value;
       
       public Calculator(int initial) => value = initial;
       
       public Calculator Apply(Func<int, int> operation)
       {
           // 你的實作
       }
       
       public int Result() => value;
   }
   
   var result = new Calculator(10)
       .Apply(x => x + 5)
       .Apply(x => x * 2)
       .Apply(x => x - 3)
       .Result();
   
   Console.WriteLine(result);  // 27 ((10 + 5) * 2 - 3)
   ```

---

## 🎯 實戰範例：資料處理系統

```csharp
class DataProcessor
{
    // 泛型資料轉換
    public static List<TResult> Transform<TSource, TResult>(
        List<TSource> source,
        Func<TSource, TResult> selector)
    {
        return source.Select(selector).ToList();
    }

    // 條件式資料篩選
    public static List<T> Filter<T>(
        List<T> source,
        params Func<T, bool>[] predicates)
    {
        var result = source.AsEnumerable();
        foreach (var predicate in predicates)
        {
            result = result.Where(predicate);
        }
        return result.ToList();
    }

    // 聚合計算
    public static TResult Aggregate<TSource, TResult>(
        List<TSource> source,
        TResult seed,
        Func<TResult, TSource, TResult> accumulator)
    {
        TResult result = seed;
        foreach (var item in source)
        {
            result = accumulator(result, item);
        }
        return result;
    }

    // 分組統計
    public static Dictionary<TKey, List<TValue>> GroupAndProject<TSource, TKey, TValue>(
        List<TSource> source,
        Func<TSource, TKey> keySelector,
        Func<TSource, TValue> valueSelector)
    {
        return source
            .GroupBy(keySelector)
            .ToDictionary(
                g => g.Key,
                g => g.Select(valueSelector).ToList()
            );
    }
}

// 使用範例
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// 轉換：數字 → 平方
var squares = DataProcessor.Transform(numbers, n => n * n);

// 篩選：偶數 且 > 20
var filtered = DataProcessor.Filter(squares, 
    n => n % 2 == 0,
    n => n > 20
);

// 聚合：計算總和
var sum = DataProcessor.Aggregate(numbers, 0, (total, n) => total + n);

// 分組：奇數/偶數
var grouped = DataProcessor.GroupAndProject(
    numbers,
    n => n % 2 == 0 ? "偶數" : "奇數",
    n => n * n
);
```

---

## 📚 延伸學習

- **表達式樹 (Expression Trees)**：Lambda 的底層表示
- **委派進階**：多播委派、委派鏈
- **Predicate<T>**：特殊的委派型別
- **Comparison<T>**：用於排序的委派
- **非同步 Lambda**：`async`/`await` 與 Lambda
- **區域函式 (Local Functions)**：C# 7.0+ 的替代方案
