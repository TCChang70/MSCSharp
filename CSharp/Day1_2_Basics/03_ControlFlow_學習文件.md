# C# 流程控制 - 初學者學習文件

## 📚 課程概述
本文件將引導您學習 C# 中的流程控制結構，包括條件判斷（if-else、switch）和程式執行流程的控制。透過實際範例，您將了解如何根據不同條件執行不同的程式碼。

---

## 📖 目錄
1. [if-else 條件判斷](#1-if-else-條件判斷)
2. [switch 多重選擇](#2-switch-多重選擇)
3. [switch 表達式 (C# 8.0+)](#3-switch-表達式-c-80)
4. [巢狀條件結構](#4-巢狀條件結構)
5. [模式比對 (Pattern Matching)](#5-模式比對-pattern-matching)
6. [跳躍陳述式](#6-跳躍陳述式)
7. [實務應用技巧](#7-實務應用技巧)
8. [重點整理](#-重點整理)
9. [練習題](#-練習題)

---

## 1. if-else 條件判斷

### 📝 基本概念
`if-else` 是最基本的條件判斷結構，根據條件的真假執行不同的程式碼區塊。

### 📐 語法結構

```csharp
// 單一 if
if (條件)
{
    // 條件為 true 時執行
}

// if-else
if (條件)
{
    // 條件為 true 時執行
}
else
{
    // 條件為 false 時執行
}

// if-else if-else
if (條件1)
{
    // 條件1 為 true 時執行
}
else if (條件2)
{
    // 條件1 為 false 且 條件2 為 true 時執行
}
else
{
    // 所有條件都為 false 時執行
}
```

### 💻 基本範例

```csharp
// 簡單 if 判斷
int age = 20;
if (age >= 18)
{
    Console.WriteLine("您已成年");
}

// if-else
int score = 75;
if (score >= 60)
{
    Console.WriteLine("及格");
}
else
{
    Console.WriteLine("不及格");
}

// if-else if-else（多重條件）
int temperature = 28;

if (temperature > 30)
{
    Console.WriteLine("天氣炎熱");
}
else if (temperature > 20)
{
    Console.WriteLine("天氣舒適");
}
else if (temperature > 10)
{
    Console.WriteLine("天氣涼爽");
}
else
{
    Console.WriteLine("天氣寒冷");
}
```

### 🎯 實用範例

#### 成績評等系統
```csharp
int score = 85;
string grade;

if (score >= 90)
{
    grade = "A";
    Console.WriteLine("優秀！");
}
else if (score >= 80)
{
    grade = "B";
    Console.WriteLine("良好！");
}
else if (score >= 70)
{
    grade = "C";
    Console.WriteLine("普通");
}
else if (score >= 60)
{
    grade = "D";
    Console.WriteLine("及格");
}
else
{
    grade = "F";
    Console.WriteLine("不及格，需要加油！");
}

Console.WriteLine($"成績等級: {grade}");
```

#### 登入驗證
```csharp
string username = "admin";
string password = "12345";

if (username == "admin" && password == "12345")
{
    Console.WriteLine("登入成功！");
    Console.WriteLine("歡迎回來，管理員");
}
else if (username == "admin")
{
    Console.WriteLine("密碼錯誤");
}
else
{
    Console.WriteLine("使用者不存在");
}
```

#### BMI 健康判斷
```csharp
double weight = 70;  // 公斤
double height = 1.75; // 公尺
double bmi = weight / (height * height);

Console.WriteLine($"您的 BMI: {bmi:F2}");

if (bmi < 18.5)
{
    Console.WriteLine("體重過輕");
}
else if (bmi < 24)
{
    Console.WriteLine("正常範圍");
}
else if (bmi < 27)
{
    Console.WriteLine("過重");
}
else if (bmi < 30)
{
    Console.WriteLine("輕度肥胖");
}
else if (bmi < 35)
{
    Console.WriteLine("中度肥胖");
}
else
{
    Console.WriteLine("重度肥胖");
}
```

### 💡 單行 if 陳述式

```csharp
// 大括號可省略（只有一行時）
int number = 5;
if (number > 0)
    Console.WriteLine("正數");  // 只有這一行屬於 if

// ⚠️ 建議總是使用大括號（避免錯誤）
if (number > 0)
{
    Console.WriteLine("正數");
}
```

### ⚠️ 常見錯誤

```csharp
// ❌ 錯誤：使用賦值 (=) 而非比較 (==)
int x = 5;
if (x = 10)  // 編譯錯誤！應該是 x == 10
{
    Console.WriteLine("x 等於 10");
}

// ❌ 錯誤：條件必須是布林值
if (x)  // 編譯錯誤！C# 不允許（不像 C/C++）
{
}

// ✅ 正確
if (x != 0)
{
}
```

---

## 2. switch 多重選擇

### 📝 基本概念
`switch` 用於根據一個變數的不同值執行不同的程式碼，比多個 `if-else if` 更清晰。

### 📐 語法結構

```csharp
switch (變數或表達式)
{
    case 值1:
        // 執行程式碼
        break;
    case 值2:
        // 執行程式碼
        break;
    case 值3:
    case 值4:
        // 值3 或 值4 都執行這裡
        break;
    default:
        // 都不符合時執行
        break;
}
```

### 💻 基本範例

```csharp
// 星期幾
int dayOfWeek = 3;
string dayName;

switch (dayOfWeek)
{
    case 1:
        dayName = "星期一";
        break;
    case 2:
        dayName = "星期二";
        break;
    case 3:
        dayName = "星期三";
        break;
    case 4:
        dayName = "星期四";
        break;
    case 5:
        dayName = "星期五";
        break;
    case 6:
        dayName = "星期六";
        break;
    case 7:
        dayName = "星期日";
        break;
    default:
        dayName = "無效的日期";
        break;
}

Console.WriteLine($"今天是: {dayName}");
```

### 🎯 多個 case 共用程式碼

```csharp
// 判斷工作日或週末
int day = 6;

switch (day)
{
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
        Console.WriteLine("工作日");
        break;
    case 6:
    case 7:
        Console.WriteLine("週末");
        break;
    default:
        Console.WriteLine("無效的日期");
        break;
}
```

### 💻 字元與字串的 switch

```csharp
// 字元 switch
char grade = 'B';

switch (grade)
{
    case 'A':
        Console.WriteLine("優秀");
        break;
    case 'B':
        Console.WriteLine("良好");
        break;
    case 'C':
        Console.WriteLine("普通");
        break;
    case 'D':
        Console.WriteLine("及格");
        break;
    case 'F':
        Console.WriteLine("不及格");
        break;
    default:
        Console.WriteLine("無效等級");
        break;
}

// 字串 switch
string command = "start";

switch (command)
{
    case "start":
        Console.WriteLine("啟動系統");
        break;
    case "stop":
        Console.WriteLine("停止系統");
        break;
    case "restart":
        Console.WriteLine("重新啟動系統");
        break;
    case "status":
        Console.WriteLine("檢查狀態");
        break;
    default:
        Console.WriteLine("未知指令");
        break;
}
```

### 🎯 計算機範例

```csharp
double num1 = 10, num2 = 5;
char operation = '+';
double result = 0;

switch (operation)
{
    case '+':
        result = num1 + num2;
        Console.WriteLine($"{num1} + {num2} = {result}");
        break;
    case '-':
        result = num1 - num2;
        Console.WriteLine($"{num1} - {num2} = {result}");
        break;
    case '*':
        result = num1 * num2;
        Console.WriteLine($"{num1} * {num2} = {result}");
        break;
    case '/':
        if (num2 != 0)
        {
            result = num1 / num2;
            Console.WriteLine($"{num1} / {num2} = {result}");
        }
        else
        {
            Console.WriteLine("錯誤：除數不能為零");
        }
        break;
    default:
        Console.WriteLine("不支援的運算子");
        break;
}
```

### ⚠️ break 的重要性

```csharp
// ❌ 忘記 break 會導致編譯錯誤（C# 不允許 fall-through）
int x = 1;
switch (x)
{
    case 1:
        Console.WriteLine("One");
        // 缺少 break，會編譯錯誤
    case 2:
        Console.WriteLine("Two");
        break;
}

// ✅ 正確：每個 case 都要有 break（或 return）
switch (x)
{
    case 1:
        Console.WriteLine("One");
        break;  // 必須
    case 2:
        Console.WriteLine("Two");
        break;
}
```

---

## 3. switch 表達式 (C# 8.0+)

### 📝 基本概念
switch 表達式是 C# 8.0 引入的簡潔語法，可以直接返回值，不需要 break。

### 📐 語法結構

```csharp
變數 = 表達式 switch
{
    模式1 => 值1,
    模式2 => 值2,
    模式3 => 值3,
    _ => 預設值  // _ 代表 default
};
```

### 💻 基本範例

```csharp
// 傳統 switch 陳述式
char grade = 'B';
string comment;

switch (grade)
{
    case 'A':
        comment = "優秀";
        break;
    case 'B':
        comment = "良好";
        break;
    case 'C':
        comment = "普通";
        break;
    case 'D':
        comment = "及格";
        break;
    case 'F':
        comment = "不及格";
        break;
    default:
        comment = "無效等級";
        break;
}

// ✨ switch 表達式（簡潔版）
string comment2 = grade switch
{
    'A' => "優秀",
    'B' => "良好",
    'C' => "普通",
    'D' => "及格",
    'F' => "不及格",
    _ => "無效等級"
};

Console.WriteLine($"成績 {grade}: {comment2}");
```

### 🎯 實用範例

#### 星期幾轉換
```csharp
int dayNumber = 3;

string dayName = dayNumber switch
{
    1 => "星期一",
    2 => "星期二",
    3 => "星期三",
    4 => "星期四",
    5 => "星期五",
    6 => "星期六",
    7 => "星期日",
    _ => "無效"
};

Console.WriteLine(dayName);  // 星期三
```

#### 季節判斷
```csharp
int month = 7;

string season = month switch
{
    12 or 1 or 2 => "冬天",      // or 模式（C# 9.0+）
    3 or 4 or 5 => "春天",
    6 or 7 or 8 => "夏天",
    9 or 10 or 11 => "秋天",
    _ => "無效月份"
};

Console.WriteLine($"{month} 月是 {season}");
```

#### 價格計算
```csharp
string memberType = "VIP";

double discount = memberType switch
{
    "VIP" => 0.7,        // 7 折
    "Gold" => 0.8,       // 8 折
    "Silver" => 0.9,     // 9 折
    "Normal" => 1.0,     // 原價
    _ => 1.0
};

double price = 1000;
double finalPrice = price * discount;
Console.WriteLine($"會員類型: {memberType}");
Console.WriteLine($"折扣: {discount * 100}%");
Console.WriteLine($"最終價格: ${finalPrice}");
```

#### HTTP 狀態碼
```csharp
int statusCode = 404;

string message = statusCode switch
{
    200 => "成功",
    201 => "已建立",
    204 => "無內容",
    400 => "錯誤的請求",
    401 => "未授權",
    403 => "禁止存取",
    404 => "找不到",
    500 => "伺服器錯誤",
    503 => "服務無法使用",
    _ => "未知狀態碼"
};

Console.WriteLine($"{statusCode}: {message}");
```

### 💡 進階模式

```csharp
// 範圍模式（C# 9.0+）
int score = 85;

string grade = score switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    _ => "F"
};

Console.WriteLine($"分數 {score} 等級: {grade}");

// 型別模式
object obj = "Hello";

string description = obj switch
{
    int i => $"整數: {i}",
    string s => $"字串: {s}",
    double d => $"浮點數: {d}",
    bool b => $"布林值: {b}",
    null => "null",
    _ => "未知型別"
};

Console.WriteLine(description);
```

---

## 4. 巢狀條件結構

### 📝 基本概念
巢狀條件是在一個條件判斷內部再包含另一個條件判斷。

### 💻 基本範例

```csharp
int age = 25;
bool hasTicket = true;

if (age >= 18)
{
    Console.WriteLine("年齡符合");
    
    if (hasTicket)
    {
        Console.WriteLine("可以入場");
    }
    else
    {
        Console.WriteLine("請先購票");
    }
}
else
{
    Console.WriteLine("未滿18歲，不得入場");
}
```

### 🎯 實用範例

#### 電影票價計算
```csharp
int age = 65;
bool isStudent = false;
bool isWeekend = true;

double basePrice = 300;
double price = basePrice;

if (age < 12)
{
    Console.WriteLine("兒童票");
    price = basePrice * 0.5;  // 半價
}
else if (age >= 65)
{
    Console.WriteLine("敬老票");
    price = basePrice * 0.7;  // 7 折
}
else if (isStudent)
{
    Console.WriteLine("學生票");
    price = basePrice * 0.8;  // 8 折
}
else
{
    Console.WriteLine("全票");
}

if (isWeekend)
{
    Console.WriteLine("週末加價");
    price *= 1.2;  // 週末加 20%
}

Console.WriteLine($"票價: ${price}");
```

#### 成績與出席率評估
```csharp
int score = 75;
double attendance = 0.85;  // 出席率 85%

if (score >= 60)
{
    Console.WriteLine("分數及格");
    
    if (attendance >= 0.8)
    {
        Console.WriteLine("出席率達標");
        Console.WriteLine("✅ 通過課程");
    }
    else
    {
        Console.WriteLine("⚠️ 出席率不足");
        Console.WriteLine("需要補課");
    }
}
else
{
    Console.WriteLine("分數不及格");
    
    if (attendance >= 0.8)
    {
        Console.WriteLine("出席率良好");
        Console.WriteLine("可參加補考");
    }
    else
    {
        Console.WriteLine("❌ 不通過課程");
    }
}
```

#### 多層級權限檢查
```csharp
string username = "admin";
string password = "12345";
bool isActive = true;

if (username == "admin")
{
    if (password == "12345")
    {
        if (isActive)
        {
            Console.WriteLine("✅ 登入成功");
            Console.WriteLine("歡迎，管理員");
        }
        else
        {
            Console.WriteLine("❌ 帳號已停用");
        }
    }
    else
    {
        Console.WriteLine("❌ 密碼錯誤");
    }
}
else
{
    Console.WriteLine("❌ 使用者不存在");
}
```

### 💡 改善巢狀結構（提早返回）

```csharp
// ❌ 深層巢狀（不易閱讀）
void CheckAccess(string user, string pass, bool active)
{
    if (user == "admin")
    {
        if (pass == "12345")
        {
            if (active)
            {
                Console.WriteLine("登入成功");
            }
            else
            {
                Console.WriteLine("帳號停用");
            }
        }
        else
        {
            Console.WriteLine("密碼錯誤");
        }
    }
    else
    {
        Console.WriteLine("使用者不存在");
    }
}

// ✅ 提早返回（更清晰）
void CheckAccessBetter(string user, string pass, bool active)
{
    if (user != "admin")
    {
        Console.WriteLine("使用者不存在");
        return;
    }
    
    if (pass != "12345")
    {
        Console.WriteLine("密碼錯誤");
        return;
    }
    
    if (!active)
    {
        Console.WriteLine("帳號停用");
        return;
    }
    
    Console.WriteLine("登入成功");
}
```

---

## 5. 模式比對 (Pattern Matching)

### 📝 基本概念
C# 7.0+ 引入的模式比對功能，讓條件判斷更加強大和簡潔。

### 💻 型別模式

```csharp
object data = 123;

// 傳統方式
if (data is int)
{
    int number = (int)data;
    Console.WriteLine($"整數: {number}");
}

// ✨ 模式比對（一次完成檢查和轉換）
if (data is int number)
{
    Console.WriteLine($"整數: {number}");
}

// switch 表達式 + 型別模式
string Describe(object obj)
{
    return obj switch
    {
        int i when i > 0 => $"正整數: {i}",
        int i when i < 0 => $"負整數: {i}",
        int i => $"零",
        string s when s.Length > 0 => $"字串: {s}",
        string s => "空字串",
        bool b => $"布林值: {b}",
        null => "null",
        _ => "其他型別"
    };
}

Console.WriteLine(Describe(42));      // 正整數: 42
Console.WriteLine(Describe("Hi"));    // 字串: Hi
Console.WriteLine(Describe(true));    // 布林值: True
```

### 🎯 屬性模式

```csharp
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

Person person = new Person { Name = "張三", Age = 25 };

// 屬性模式
string category = person switch
{
    { Age: < 18 } => "未成年",
    { Age: >= 18 and < 65 } => "成年人",
    { Age: >= 65 } => "老年人",
    _ => "未知"
};

Console.WriteLine($"{person.Name} 是 {category}");

// 組合條件
string status = person switch
{
    { Age: >= 18, Name: "張三" } => "成年的張三",
    { Age: < 18 } => "未成年",
    { Age: >= 18 } => "成年人",
    _ => "未知"
};
```

### 🎯 關係模式 (C# 9.0+)

```csharp
int temperature = 25;

string weather = temperature switch
{
    < 0 => "極冷",
    >= 0 and < 10 => "寒冷",
    >= 10 and < 20 => "涼爽",
    >= 20 and < 30 => "舒適",
    >= 30 => "炎熱"
};

Console.WriteLine($"{temperature}°C: {weather}");

// BMI 分類
double bmi = 23.5;

string category = bmi switch
{
    < 18.5 => "過輕",
    >= 18.5 and < 24 => "正常",
    >= 24 and < 27 => "過重",
    >= 27 and < 30 => "輕度肥胖",
    >= 30 => "肥胖"
};

Console.WriteLine($"BMI {bmi}: {category}");
```

---

## 6. 跳躍陳述式

### 📝 基本概念
跳躍陳述式用於改變程式的正常執行流程。

### 📊 跳躍陳述式類型

| 陳述式 | 功能 | 使用情境 |
|--------|------|----------|
| `break` | 跳出迴圈或 switch | 提前結束迴圈 |
| `continue` | 跳過本次迴圈 | 跳過特定條件 |
| `return` | 結束函式並返回值 | 函式返回 |
| `goto` | 跳轉到標籤 | 不建議使用 |

### 💻 return 陳述式

```csharp
// 提早返回
string GetGrade(int score)
{
    if (score < 0 || score > 100)
    {
        return "無效分數";  // 提早返回
    }
    
    if (score >= 90) return "A";
    if (score >= 80) return "B";
    if (score >= 70) return "C";
    if (score >= 60) return "D";
    return "F";
}

Console.WriteLine(GetGrade(85));   // B
Console.WriteLine(GetGrade(150));  // 無效分數

// void 函式的 return
void PrintMessage(string msg)
{
    if (string.IsNullOrEmpty(msg))
    {
        Console.WriteLine("訊息為空");
        return;  // 提早結束
    }
    
    Console.WriteLine($"訊息: {msg}");
}
```

---

## 7. 實務應用技巧

### ✅ 最佳實踐

#### 1️⃣ 避免深層巢狀

```csharp
// ❌ 不建議：深層巢狀
void ProcessOrder(Order order)
{
    if (order != null)
    {
        if (order.IsValid)
        {
            if (order.Amount > 0)
            {
                if (order.Customer != null)
                {
                    // 處理訂單
                }
            }
        }
    }
}

// ✅ 建議：提早返回
void ProcessOrderBetter(Order order)
{
    if (order == null) return;
    if (!order.IsValid) return;
    if (order.Amount <= 0) return;
    if (order.Customer == null) return;
    
    // 處理訂單
}
```

#### 2️⃣ 使用衛述句 (Guard Clauses)

```csharp
double CalculateDiscount(double amount, bool isMember, bool isHoliday)
{
    // 衛述句：處理特殊情況
    if (amount <= 0) return 0;
    if (!isMember && !isHoliday) return 0;
    
    // 主要邏輯
    double discount = isMember ? 0.1 : 0;
    if (isHoliday) discount += 0.05;
    
    return amount * discount;
}
```

#### 3️⃣ 選擇合適的控制結構

```csharp
// ✅ 兩個選擇：用 if-else
bool isPassed = score >= 60;

// ✅ 多個選擇：用 switch
string GetDayName(int day)
{
    return day switch
    {
        1 => "Monday",
        2 => "Tuesday",
        3 => "Wednesday",
        4 => "Thursday",
        5 => "Friday",
        6 => "Saturday",
        7 => "Sunday",
        _ => "Invalid"
    };
}

// ✅ 範圍判斷：用 if-else if
string GetAgeGroup(int age)
{
    if (age < 13) return "兒童";
    if (age < 20) return "青少年";
    if (age < 60) return "成人";
    return "老年";
}
```

---

## 🎯 重點整理

### 控制結構比較

| 結構 | 適用情境 | 優點 | 缺點 |
|------|----------|------|------|
| **if-else** | 一般條件判斷 | 靈活、直觀 | 多條件時冗長 |
| **switch 陳述式** | 固定值比對 | 清晰、易讀 | 需要 break |
| **switch 表達式** | 簡潔的值對應 | 簡潔、安全 | C# 8.0+ |
| **三元運算子** | 簡單的二選一 | 精簡 | 複雜時難讀 |

### 選擇指南

```csharp
// 二選一 → if-else 或三元運算子
string result = (age >= 18) ? "成年" : "未成年";

// 多選一（固定值） → switch
string day = dayNumber switch { 1 => "Mon", 2 => "Tue", _ => "Invalid" };

// 多選一（範圍） → if-else if
if (score >= 90) return "A";
else if (score >= 80) return "B";

// 複雜邏輯 → if-else + 提早返回
if (!isValid) return;
if (amount <= 0) return;
// 主要邏輯
```

---

## 📝 練習題

### 練習 1：溫度轉換與評估
撰寫程式將攝氏溫度轉為華氏，並評估天氣狀況。

<details>
<summary>💡 參考答案</summary>

```csharp
void EvaluateTemperature(double celsius)
{
    double fahrenheit = celsius * 9 / 5 + 32;
    
    Console.WriteLine($"攝氏: {celsius}°C");
    Console.WriteLine($"華氏: {fahrenheit}°F");
    
    string status = celsius switch
    {
        < 0 => "結冰",
        >= 0 and < 10 => "寒冷",
        >= 10 and < 20 => "涼爽",
        >= 20 and < 30 => "舒適",
        >= 30 and < 40 => "炎熱",
        >= 40 => "極熱"
    };
    
    Console.WriteLine($"天氣狀況: {status}");
}

EvaluateTemperature(25);
```
</details>

### 練習 2：停車費計算
停車費規則：
- 1小時內：50元
- 1-3小時：每小時30元
- 3小時以上：前3小時110元，之後每小時20元

<details>
<summary>💡 參考答案</summary>

```csharp
int CalculateParkingFee(int hours)
{
    if (hours <= 0)
        return 0;
    
    if (hours <= 1)
        return 50;
    
    if (hours <= 3)
        return 50 + (hours - 1) * 30;
    
    return 110 + (hours - 3) * 20;
}

// 測試
Console.WriteLine($"停車 1 小時: {CalculateParkingFee(1)} 元");   // 50
Console.WriteLine($"停車 2 小時: {CalculateParkingFee(2)} 元");   // 80
Console.WriteLine($"停車 5 小時: {CalculateParkingFee(5)} 元");   // 150
```
</details>

### 練習 3：猜拳遊戲
實作剪刀石頭布遊戲判斷勝負。

<details>
<summary>💡 參考答案</summary>

```csharp
void RockPaperScissors(string player1, string player2)
{
    // 正規化輸入
    player1 = player1.ToLower();
    player2 = player2.ToLower();
    
    // 驗證輸入
    if (!IsValidChoice(player1) || !IsValidChoice(player2))
    {
        Console.WriteLine("無效的選擇！");
        return;
    }
    
    Console.WriteLine($"玩家1: {player1}");
    Console.WriteLine($"玩家2: {player2}");
    
    // 判斷結果
    if (player1 == player2)
    {
        Console.WriteLine("平手！");
        return;
    }
    
    string result = (player1, player2) switch
    {
        ("剪刀", "布") => "玩家1 獲勝！",
        ("石頭", "剪刀") => "玩家1 獲勝！",
        ("布", "石頭") => "玩家1 獲勝！",
        _ => "玩家2 獲勝！"
    };
    
    Console.WriteLine(result);
}

bool IsValidChoice(string choice)
{
    return choice == "剪刀" || choice == "石頭" || choice == "布";
}

// 測試
RockPaperScissors("剪刀", "布");    // 玩家1 獲勝
RockPaperScissors("石頭", "石頭");  // 平手
```
</details>

### 練習 4：會員等級升級系統
根據消費金額和購買次數決定會員等級：
- Bronze：消費 < 1000 或購買次數 < 5
- Silver：消費 1000-5000 且購買次數 >= 5
- Gold：消費 5000-10000 且購買次數 >= 10
- Platinum：消費 > 10000 且購買次數 >= 20

<details>
<summary>💡 參考答案</summary>

```csharp
string GetMemberLevel(double totalSpent, int purchaseCount)
{
    if (totalSpent > 10000 && purchaseCount >= 20)
        return "Platinum";
    
    if (totalSpent > 5000 && purchaseCount >= 10)
        return "Gold";
    
    if (totalSpent >= 1000 && purchaseCount >= 5)
        return "Silver";
    
    return "Bronze";
}

// 測試
Console.WriteLine(GetMemberLevel(500, 3));      // Bronze
Console.WriteLine(GetMemberLevel(3000, 8));     // Silver
Console.WriteLine(GetMemberLevel(7000, 15));    // Gold
Console.WriteLine(GetMemberLevel(15000, 25));   // Platinum
```
</details>

### 練習 5：成績單系統
輸入多科成績，計算平均分並給予評語。

<details>
<summary>💡 參考答案</summary>

```csharp
void GenerateReport(int math, int english, int science)
{
    // 驗證分數
    if (!IsValidScore(math) || !IsValidScore(english) || !IsValidScore(science))
    {
        Console.WriteLine("❌ 分數必須在 0-100 之間");
        return;
    }
    
    double average = (math + english + science) / 3.0;
    
    Console.WriteLine("=== 成績單 ===");
    Console.WriteLine($"數學: {math} 分");
    Console.WriteLine($"英文: {english} 分");
    Console.WriteLine($"自然: {science} 分");
    Console.WriteLine($"平均: {average:F2} 分");
    
    // 判斷等級
    string grade = average switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F"
    };
    
    // 評語
    string comment = average switch
    {
        >= 90 => "表現優異！",
        >= 80 => "表現良好！",
        >= 70 => "表現普通",
        >= 60 => "剛好及格，需要加油",
        _ => "不及格，請努力！"
    };
    
    Console.WriteLine($"等級: {grade}");
    Console.WriteLine($"評語: {comment}");
    
    // 檢查是否有不及格科目
    if (math < 60 || english < 60 || science < 60)
    {
        Console.WriteLine("\n⚠️ 警告：有科目不及格");
        if (math < 60) Console.WriteLine("  - 數學需要補考");
        if (english < 60) Console.WriteLine("  - 英文需要補考");
        if (science < 60) Console.WriteLine("  - 自然需要補考");
    }
}

bool IsValidScore(int score)
{
    return score >= 0 && score <= 100;
}

// 測試
GenerateReport(85, 90, 78);
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ if-else 條件判斷
✅ switch 多重選擇
✅ switch 表達式（C# 8.0+）
✅ 巢狀條件結構
✅ 模式比對基礎
✅ 控制流程最佳實踐

**建議接下來學習：**
- [04_Loops.cs](04_Loops.cs) - 迴圈結構（for、while、foreach）
- [05_ArraysAndCollections.cs](05_ArraysAndCollections.cs) - 陣列與集合

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - if-else](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/statements/selection-statements#the-if-statement)
- [Microsoft C# 文件 - switch](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/statements/selection-statements#the-switch-statement)
- [Microsoft C# 文件 - 模式比對](https://learn.microsoft.com/zh-tw/dotnet/csharp/fundamentals/functional/pattern-matching)

---

**📌 提示**：建議實際執行 [03_ControlFlow.cs](03_ControlFlow.cs) 並嘗試修改條件，觀察不同的執行結果！
