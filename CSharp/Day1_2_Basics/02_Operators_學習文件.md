# C# 運算子 - 初學者學習文件

## 📚 課程概述
本文件將引導您學習 C# 程式設計中的各種運算子，包括算術、比較、邏輯、賦值等運算子。透過實際範例，您將了解如何使用這些運算子來進行計算和邏輯判斷。

---

## 📖 目錄
1. [算術運算子 (Arithmetic Operators)](#1-算術運算子)
2. [比較運算子 (Comparison Operators)](#2-比較運算子)
3. [邏輯運算子 (Logical Operators)](#3-邏輯運算子)
4. [賦值運算子 (Assignment Operators)](#4-賦值運算子)
5. [三元運算子 (Ternary Operator)](#5-三元運算子)
6. [Null 合併運算子 (Null-Coalescing Operators)](#6-null-合併運算子)
7. [位元運算子 (Bitwise Operators)](#7-位元運算子)
8. [運算子優先順序](#8-運算子優先順序)
9. [重點整理](#-重點整理)
10. [練習題](#-練習題)

---

## 1. 算術運算子

### 📝 說明
算術運算子用於執行數學運算，包括加減乘除等基本運算。

### 📊 運算子列表

| 運算子 | 名稱 | 範例 | 結果 |
|--------|------|------|------|
| `+` | 加法 | `10 + 3` | `13` |
| `-` | 減法 | `10 - 3` | `7` |
| `*` | 乘法 | `10 * 3` | `30` |
| `/` | 除法 | `10 / 3` | `3` (整數除法) |
| `%` | 餘數（模數） | `10 % 3` | `1` |
| `++` | 遞增 | `a++` 或 `++a` | 加 1 |
| `--` | 遞減 | `a--` 或 `--a` | 減 1 |

### 💻 基本運算範例

```csharp
int a = 10, b = 3;

Console.WriteLine($"加法: {a} + {b} = {a + b}");    // 13
Console.WriteLine($"減法: {a} - {b} = {a - b}");    // 7
Console.WriteLine($"乘法: {a} * {b} = {a * b}");    // 30
Console.WriteLine($"除法: {a} / {b} = {a / b}");    // 3
Console.WriteLine($"餘數: {a} % {b} = {a % b}");    // 1
```

### 🎯 整數除法 vs 浮點數除法

```csharp
// 整數除法（小數部分被捨棄）
int result1 = 10 / 3;           // 3
Console.WriteLine(result1);

// 浮點數除法（保留小數）
double result2 = 10.0 / 3;      // 3.333...
Console.WriteLine(result2);

// 將整數轉為浮點數再除
double result3 = (double)10 / 3; // 3.333...
Console.WriteLine(result3);
```

### 📐 遞增與遞減運算子

```csharp
int num = 5;

// 前置遞增（先加再用）
int preIncrement = ++num;   // num 變成 6，preIncrement = 6
Console.WriteLine($"++num: num={num}, result={preIncrement}");

num = 5;
// 後置遞增（先用再加）
int postIncrement = num++;  // postIncrement = 5，num 變成 6
Console.WriteLine($"num++: num={num}, result={postIncrement}");

num = 5;
// 前置遞減
int preDecrement = --num;   // num 變成 4，preDecrement = 4
Console.WriteLine($"--num: num={num}, result={preDecrement}");

num = 5;
// 後置遞減
int postDecrement = num--;  // postDecrement = 5，num 變成 4
Console.WriteLine($"num--: num={num}, result={postDecrement}");
```

### 💡 重點提醒
- 整數除以整數結果是整數（小數部分被捨棄）
- 餘數運算 `%` 常用於判斷奇偶數、週期性問題
- `++a` 和 `a++` 的差異在於何時改變值
- 負數的餘數運算結果符號與被除數相同

### 🎯 實用範例

```csharp
// 判斷奇偶數
int number = 7;
if (number % 2 == 0)
    Console.WriteLine("偶數");
else
    Console.WriteLine("奇數");

// 計算平均分數
int total = 85 + 90 + 78;
double average = total / 3.0;  // 注意使用浮點數除法
Console.WriteLine($"平均: {average:F2}");

// 找出倍數
for (int i = 1; i <= 20; i++)
{
    if (i % 5 == 0)  // 5 的倍數
        Console.WriteLine(i);
}
```

---

## 2. 比較運算子

### 📝 說明
比較運算子用於比較兩個值，結果為布林值（`true` 或 `false`）。

### 📊 運算子列表

| 運算子 | 名稱 | 範例 | 結果 |
|--------|------|------|------|
| `==` | 等於 | `5 == 8` | `false` |
| `!=` | 不等於 | `5 != 8` | `true` |
| `>` | 大於 | `5 > 8` | `false` |
| `<` | 小於 | `5 < 8` | `true` |
| `>=` | 大於等於 | `5 >= 5` | `true` |
| `<=` | 小於等於 | `5 <= 8` | `true` |

### 💻 基本範例

```csharp
int x = 5, y = 8;

Console.WriteLine($"{x} == {y}: {x == y}");  // false
Console.WriteLine($"{x} != {y}: {x != y}");  // true
Console.WriteLine($"{x} > {y}: {x > y}");    // false
Console.WriteLine($"{x} < {y}: {x < y}");    // true
Console.WriteLine($"{x} >= {y}: {x >= y}");  // false
Console.WriteLine($"{x} <= {y}: {x <= y}");  // true
```

### 🎯 實用範例

```csharp
// 檢查成績是否及格
int score = 75;
bool isPassed = score >= 60;
Console.WriteLine($"及格: {isPassed}");  // true

// 檢查年齡範圍
int age = 25;
bool isAdult = age >= 18;
bool isSenior = age >= 65;

if (isAdult && !isSenior)
{
    Console.WriteLine("成年人");
}

// 字串比較
string password = "12345";
bool isCorrect = password == "12345";
Console.WriteLine($"密碼正確: {isCorrect}");
```

### ⚠️ 注意事項

```csharp
// 等於 vs 賦值
int a = 5;
bool result = (a == 5);   // ✅ 比較（雙等號）
// a = 5;                 // ✅ 賦值（單等號）

// 浮點數比較要小心
double d1 = 0.1 + 0.2;
double d2 = 0.3;
Console.WriteLine(d1 == d2);  // 可能是 false（精度問題）

// 較安全的浮點數比較
double epsilon = 0.00001;
bool areEqual = Math.Abs(d1 - d2) < epsilon;

// 字串比較（區分大小寫）
string str1 = "Hello";
string str2 = "hello";
Console.WriteLine(str1 == str2);  // false

// 不區分大小寫的比較
bool sameIgnoreCase = str1.Equals(str2, StringComparison.OrdinalIgnoreCase);
Console.WriteLine(sameIgnoreCase);  // true
```

---

## 3. 邏輯運算子

### 📝 說明
邏輯運算子用於組合多個布林值條件，常用於 if 判斷式中。

### 📊 運算子列表

| 運算子 | 名稱 | 說明 | 範例 |
|--------|------|------|------|
| `&&` | 邏輯 AND | 兩者皆為 true 才是 true | `true && false` → `false` |
| `\|\|` | 邏輯 OR | 其中一個為 true 就是 true | `true \|\| false` → `true` |
| `!` | 邏輯 NOT | 反轉布林值 | `!true` → `false` |

### 📐 真值表

#### AND (&&) 運算
| A | B | A && B |
|---|---|--------|
| true | true | **true** |
| true | false | false |
| false | true | false |
| false | false | false |

#### OR (||) 運算
| A | B | A \|\| B |
|---|---|---------|
| true | true | **true** |
| true | false | **true** |
| false | true | **true** |
| false | false | false |

#### NOT (!) 運算
| A | !A |
|---|-----|
| true | **false** |
| false | **true** |

### 💻 基本範例

```csharp
bool isAdult = true;
bool hasTicket = false;

// AND：兩個條件都要滿足
bool canEnter = isAdult && hasTicket;
Console.WriteLine($"可以進場: {canEnter}");  // false

// OR：至少一個條件滿足
bool canWatch = isAdult || hasTicket;
Console.WriteLine($"可以觀看: {canWatch}");  // true

// NOT：反轉條件
bool isChild = !isAdult;
Console.WriteLine($"是小孩: {isChild}");  // false
```

### 🎯 實用範例

```csharp
// 檢查範圍
int age = 25;
if (age >= 18 && age < 65)
{
    Console.WriteLine("成年人（非老年）");
}

// 多重條件
int score = 85;
char grade = 'B';
if (score >= 90 || grade == 'A')
{
    Console.WriteLine("優秀成績");
}

// 複雜邏輯
bool isWeekend = true;
bool isHoliday = false;
bool hasWork = !(isWeekend || isHoliday);
Console.WriteLine($"需要工作: {hasWork}");  // false

// 登入驗證
string username = "admin";
string password = "12345";
bool isValidUser = username == "admin" && password == "12345";
if (isValidUser)
{
    Console.WriteLine("登入成功");
}
```

### ⚡ 短路求值 (Short-Circuit Evaluation)
在電腦科學中，"short-circuit" 指的是短路求值（Short-circuit evaluation），也叫最小化求值，是一種邏輯運算符的評估策略，只有在需要時才評估後續的運算元，例如 AND 運算符，如果第一個條件為 false，則結果確定為 false，無需檢查第二個條件；OR 運運符如果第一個條件為 true，則結果確定為 true，無需檢查第二個條件。 
```csharp
// && 短路：如果左邊是 false，右邊不執行
int a = 5;
if (a > 10 && ++a > 6)  // a > 10 為 false，所以 ++a 不執行
{
    Console.WriteLine("條件成立");
}
Console.WriteLine($"a = {a}");  // a = 5（未被遞增）

// || 短路：如果左邊是 true，右邊不執行
int b = 5;
if (b < 10 || ++b > 6)  // b < 10 為 true，所以 ++b 不執行
{
    Console.WriteLine("條件成立");
}
Console.WriteLine($"b = {b}");  // b = 5（未被遞增）
```

### 💡 德摩根定律

```csharp
// !(A && B) 等同於 (!A || !B)
// !(A || B) 等同於 (!A && !B)

bool a = true, b = false;

// 範例 1
bool result1 = !(a && b);      // true
bool result2 = !a || !b;       // true (相同)

// 範例 2
bool result3 = !(a || b);      // false
bool result4 = !a && !b;       // false (相同)
```

---

## 4. 賦值運算子

### 📝 說明
賦值運算子用於將值指派給變數，包括基本賦值和複合賦值。

### 📊 運算子列表

| 運算子 | 範例 | 等同於 |
|--------|------|--------|
| `=` | `a = 5` | 基本賦值 |
| `+=` | `a += 3` | `a = a + 3` |
| `-=` | `a -= 3` | `a = a - 3` |
| `*=` | `a *= 3` | `a = a * 3` |
| `/=` | `a /= 3` | `a = a / 3` |
| `%=` | `a %= 3` | `a = a % 3` |
| `&=` | `a &= 3` | `a = a & 3` |
| `\|=` | `a \|= 3` | `a = a \| 3` |
| `^=` | `a ^= 3` | `a = a ^ 3` |

### 💻 基本範例

```csharp
int num = 10;
Console.WriteLine($"初始值: {num}");

num += 5;   // num = num + 5
Console.WriteLine($"num += 5: {num}");   // 15

num -= 3;   // num = num - 3
Console.WriteLine($"num -= 3: {num}");   // 12

num *= 2;   // num = num * 2
Console.WriteLine($"num *= 2: {num}");   // 24

num /= 4;   // num = num / 4
Console.WriteLine($"num /= 4: {num}");   // 6

num %= 4;   // num = num % 4
Console.WriteLine($"num %= 4: {num}");   // 2
```

### 🎯 實用範例

```csharp
// 累加分數
int totalScore = 0;
totalScore += 85;  // 第一科
totalScore += 90;  // 第二科
totalScore += 78;  // 第三科
Console.WriteLine($"總分: {totalScore}");

// 計數器
int counter = 0;
counter++;  // 或 counter += 1
counter++;
counter++;
Console.WriteLine($"計數: {counter}");

// 字串串接
string message = "Hello";
message += " ";
message += "World";
Console.WriteLine(message);  // "Hello World"

// 折扣計算
double price = 1000;
price *= 0.8;  // 打八折
Console.WriteLine($"折扣價: {price}");
```

### 💡 鏈式賦值

```csharp
// 多重賦值（由右至左）
int a, b, c;
a = b = c = 10;
Console.WriteLine($"a={a}, b={b}, c={c}");  // 都是 10

// 等同於
c = 10;
b = c;
a = b;
```

---

## 5. 三元運算子

### 📝 說明
三元運算子（條件運算子）是 if-else 的簡化寫法，語法為：`條件 ? 值1 : 值2`

### 📐 語法結構

```csharp
// 語法
變數 = (條件) ? 條件為true時的值 : 條件為false時的值;

// 等同於 if-else
if (條件)
    變數 = 值1;
else
    變數 = 值2;
```

### 💻 基本範例

```csharp
// 判斷及格
int score = 75;
string result = (score >= 60) ? "及格" : "不及格";
Console.WriteLine($"分數 {score}: {result}");  // 及格

// 找出較大值
int a = 10, b = 20;
int max = (a > b) ? a : b;
Console.WriteLine($"較大值: {max}");  // 20

// 判斷奇偶
int num = 7;
string type = (num % 2 == 0) ? "偶數" : "奇數";
Console.WriteLine($"{num} 是 {type}");  // 奇數
```

### 🎯 實用範例

```csharp
// 設定預設值
string username = null;
string displayName = (username != null) ? username : "訪客";
Console.WriteLine(displayName);  // 訪客

// 等級判斷
int level = 15;
string rank = (level >= 10) ? "高級" : "初級";
Console.WriteLine($"等級 {level}: {rank}");

// 價格顯示
double price = 0;
string priceText = (price > 0) ? $"${price}" : "免費";
Console.WriteLine(priceText);

// 巢狀三元運算子（不建議過度使用）
int score2 = 85;
string grade = (score2 >= 90) ? "A" :
               (score2 >= 80) ? "B" :
               (score2 >= 70) ? "C" :
               (score2 >= 60) ? "D" : "F";
Console.WriteLine($"成績等級: {grade}");  // B
```

### ⚠️ 注意事項

```csharp
// ✅ 簡單條件適合用三元運算子
int age = 20;
string category = (age >= 18) ? "成人" : "未成年";

// ❌ 複雜邏輯不建議用三元運算子（可讀性差）
// 建議改用 if-else
string status = (age >= 18 && age < 65 && hasLicense && !isBanned) 
    ? "可以駕駛" 
    : "不可駕駛";
```

---

## 6. Null 合併運算子

### 📝 說明
Null 合併運算子用於處理可能為 null 的值，提供預設值。

### 📊 運算子列表

| 運算子 | 名稱 | 說明 | 範例 |
|--------|------|------|------|
| `??` | Null 合併 | 如果左邊是 null，使用右邊的值 | `a ?? b` |
| `??=` | Null 合併賦值 | 如果左邊是 null，賦值右邊的值 | `a ??= b` |

### 💻 Null 合併運算子 (??)

```csharp
// 基本用法
string name = null;
string displayName = name ?? "訪客";
Console.WriteLine(displayName);  // 訪客

// 如果不是 null
string name2 = "張三";
string displayName2 = name2 ?? "訪客";
Console.WriteLine(displayName2);  // 張三

// 鏈式使用
string value1 = null;
string value2 = null;
string value3 = "預設值";
string result = value1 ?? value2 ?? value3;
Console.WriteLine(result);  // 預設值
```

### 💻 Null 合併賦值運算子 (??=)

```csharp
// C# 8.0+ 新功能
string username = null;
username ??= "訪客";  // 如果是 null 才賦值
Console.WriteLine(username);  // 訪客

username ??= "其他";  // 不是 null，不賦值
Console.WriteLine(username);  // 訪客（不變）

// 等同於
if (username == null)
{
    username = "訪客";
}
```

### 🎯 實用範例

```csharp
// 設定設定檔預設值
class Config
{
    public string Theme { get; set; }
    public int? Timeout { get; set; }
}

Config config = new Config();
string theme = config.Theme ?? "Light";  // 預設淺色主題
int timeout = config.Timeout ?? 30;      // 預設 30 秒

Console.WriteLine($"主題: {theme}");
Console.WriteLine($"逾時: {timeout}");

// 從多個來源取值
string GetName()
{
    string userInput = null;
    string savedName = null;
    string defaultName = "使用者";
    
    return userInput ?? savedName ?? defaultName;
}

// 快取機制
Dictionary<string, string> cache = new Dictionary<string, string>();
string key = "data";
cache[key] ??= LoadDataFromDatabase();  // 只在沒有快取時載入

string LoadDataFromDatabase()
{
    return "從資料庫載入的資料";
}
```

### 🔗 與三元運算子的比較

```csharp
string name = null;

// 使用 ??（簡潔）
string result1 = name ?? "預設";

// 使用三元運算子（較囉嗦）
string result2 = (name != null) ? name : "預設";

// 兩者結果相同
Console.WriteLine(result1);  // 預設
Console.WriteLine(result2);  // 預設
```

### 💡 Null 條件運算子 (?.)

```csharp
// C# 6.0+ 新功能
class Person
{
    public string Name { get; set; }
    public Address HomeAddress { get; set; }
}

class Address
{
    public string City { get; set; }
}

Person person = null;

// 傳統寫法（可能 NullReferenceException）
// string city = person.HomeAddress.City;  // ❌ 錯誤

// 安全寫法
string city = person?.HomeAddress?.City;  // null（不會拋例外）

// 結合 ?? 使用
string cityName = person?.HomeAddress?.City ?? "未知";
Console.WriteLine(cityName);  // 未知
```

---

## 7. 位元運算子

### 📝 說明
位元運算子直接操作數字的二進位表示，常用於低階程式設計、旗標處理等。

### 📊 運算子列表

| 運算子 | 名稱 | 說明 | 範例 |
|--------|------|------|------|
| `&` | 位元 AND | 兩位元都是 1 才是 1 | `5 & 3` → `1` |
| `\|` | 位元 OR | 任一位元是 1 就是 1 | `5 \| 3` → `7` |
| `^` | 位元 XOR | 兩位元不同才是 1 | `5 ^ 3` → `6` |
| `~` | 位元 NOT | 反轉所有位元 | `~5` → `-6` |
| `<<` | 左移 | 位元左移 | `5 << 1` → `10` |
| `>>` | 右移 | 位元右移 | `5 >> 1` → `2` |

### 💻 基本範例

```csharp
int a = 5;   // 二進位: 0101
int b = 3;   // 二進位: 0011

Console.WriteLine($"a & b = {a & b}");   // 1  (0001)
Console.WriteLine($"a | b = {a | b}");   // 7  (0111)
Console.WriteLine($"a ^ b = {a ^ b}");   // 6  (0110)
Console.WriteLine($"~a = {~a}");         // -6
Console.WriteLine($"a << 1 = {a << 1}"); // 10 (1010)
Console.WriteLine($"a >> 1 = {a >> 1}"); // 2  (0010)
```

### 🎯 實用範例：旗標 (Flags)

```csharp
// 定義權限旗標
[Flags]
enum Permission
{
    None = 0,      // 0000
    Read = 1,      // 0001
    Write = 2,     // 0010
    Execute = 4,   // 0100
    Delete = 8     // 1000
}

// 設定多個權限
Permission userPermission = Permission.Read | Permission.Write;
Console.WriteLine(userPermission);  // Read, Write

// 檢查是否有某權限
bool canRead = (userPermission & Permission.Read) != 0;
Console.WriteLine($"可讀取: {canRead}");  // true

bool canDelete = (userPermission & Permission.Delete) != 0;
Console.WriteLine($"可刪除: {canDelete}");  // false

// 新增權限
userPermission |= Permission.Execute;
Console.WriteLine(userPermission);  // Read, Write, Execute

// 移除權限
userPermission &= ~Permission.Write;
Console.WriteLine(userPermission);  // Read, Execute
```

---

## 8. 運算子優先順序

### 📝 說明
當一個運算式包含多個運算子時，優先順序決定了運算順序。

### 📊 優先順序表（由高到低）

| 優先級 | 運算子 | 說明 |
|--------|--------|------|
| 1 | `()` `[]` `.` `?.` | 括號、陣列索引、成員存取 |
| 2 | `!` `~` `++` `--` `+` `-` | 一元運算子 |
| 3 | `*` `/` `%` | 乘除、餘數 |
| 4 | `+` `-` | 加減 |
| 5 | `<<` `>>` | 位元移位 |
| 6 | `<` `>` `<=` `>=` | 關係運算子 |
| 7 | `==` `!=` | 相等性運算子 |
| 8 | `&` | 位元 AND |
| 9 | `^` | 位元 XOR |
| 10 | `\|` | 位元 OR |
| 11 | `&&` | 邏輯 AND |
| 12 | `\|\|` | 邏輯 OR |
| 13 | `??` | Null 合併 |
| 14 | `?:` | 三元運算子 |
| 15 | `=` `+=` `-=` 等 | 賦值運算子 |

### 💻 範例

```csharp
// 範例 1：乘法優先於加法
int result1 = 2 + 3 * 4;
Console.WriteLine(result1);  // 14 (不是 20)

// 範例 2：使用括號改變順序
int result2 = (2 + 3) * 4;
Console.WriteLine(result2);  // 20

// 範例 3：多重運算
int result3 = 10 + 5 * 2 - 3;
Console.WriteLine(result3);  // 17
// 計算順序：5 * 2 = 10, 10 + 10 = 20, 20 - 3 = 17

// 範例 4：邏輯運算
bool result4 = true || false && false;
Console.WriteLine(result4);  // true
// && 優先於 ||，所以是 true || (false && false) = true

// 範例 5：使用括號增加可讀性
bool isValid = (age >= 18) && (hasLicense || hasPermit);
```

### 💡 最佳實踐

```csharp
// ✅ 使用括號提高可讀性
int total = (price * quantity) + shipping;

// ✅ 複雜運算式拆分
bool canAccess = user.IsAdmin || (user.IsActive && user.HasPermission);

// ❌ 過於複雜（難以理解）
int x = a + b * c / d - e % f;

// ✅ 拆分成多行
int temp1 = b * c;
int temp2 = temp1 / d;
int temp3 = e % f;
int x2 = a + temp2 - temp3;
```

---

## 🎯 重點整理

### 運算子分類速查

| 類別 | 運算子 | 主要用途 |
|------|--------|----------|
| **算術** | `+` `-` `*` `/` `%` `++` `--` | 數學運算 |
| **比較** | `==` `!=` `>` `<` `>=` `<=` | 值的比較 |
| **邏輯** | `&&` `\|\|` `!` | 布林邏輯 |
| **賦值** | `=` `+=` `-=` `*=` `/=` `%=` | 變數賦值 |
| **三元** | `?:` | 簡化的條件判斷 |
| **Null** | `??` `??=` `?.` | Null 處理 |
| **位元** | `&` `\|` `^` `~` `<<` `>>` | 位元操作 |

### 常見用途

```csharp
// 1. 計算
int sum = a + b;
int average = total / count;

// 2. 條件判斷
if (score >= 60 && score <= 100)

// 3. 設定預設值
string name = input ?? "預設名稱";

// 4. 簡化判斷
string result = (isPassed) ? "及格" : "不及格";

// 5. 累加計數
total += value;
counter++;

// 6. 旗標處理
permission |= Permission.Write;
```

---

## 📝 練習題

### 練習 1：基本運算
計算以下運算式的結果：
```csharp
int a = 10, b = 3;
// 1. a + b * 2
// 2. (a + b) * 2
// 3. a % b + 1
// 4. ++a + b--
```

<details>
<summary>💡 參考答案</summary>

```csharp
int a = 10, b = 3;

int result1 = a + b * 2;        // 16 (3*2=6, 10+6=16)
int result2 = (a + b) * 2;      // 26 ((10+3)*2=26)
int result3 = a % b + 1;        // 2 (10%3=1, 1+1=2)

a = 10; b = 3;
int result4 = ++a + b--;        // 14 (a變11, b先用3後變2, 11+3=14)
Console.WriteLine($"a={a}, b={b}");  // a=11, b=2
```
</details>

### 練習 2：邏輯判斷
判斷一個人是否可以看 R 級電影（18 歲以上或有家長陪同）：

<details>
<summary>💡 參考答案</summary>

```csharp
bool CanWatchRatedMovie(int age, bool hasParentConsent)
{
    return age >= 18 || hasParentConsent;
}

// 測試
Console.WriteLine(CanWatchRatedMovie(20, false));  // true (成年)
Console.WriteLine(CanWatchRatedMovie(15, true));   // true (有家長同意)
Console.WriteLine(CanWatchRatedMovie(15, false));  // false
```
</details>

### 練習 3：成績等級
使用三元運算子或 if-else 將分數轉換為等級：
- 90 以上：A
- 80-89：B
- 70-79：C
- 60-69：D
- 60 以下：F

<details>
<summary>💡 參考答案</summary>

```csharp
string GetGrade(int score)
{
    return score >= 90 ? "A" :
           score >= 80 ? "B" :
           score >= 70 ? "C" :
           score >= 60 ? "D" : "F";
}

// 或使用 if-else（更清晰）
string GetGrade2(int score)
{
    if (score >= 90) return "A";
    if (score >= 80) return "B";
    if (score >= 70) return "C";
    if (score >= 60) return "D";
    return "F";
}

// 測試
Console.WriteLine(GetGrade(85));   // B
Console.WriteLine(GetGrade(72));   // C
Console.WriteLine(GetGrade(55));   // F
```
</details>

### 練習 4：BMI 計算機
建立一個 BMI 計算程式，並判斷體重狀態：
- BMI < 18.5：體重過輕
- 18.5 ≤ BMI < 24：正常範圍
- 24 ≤ BMI < 27：過重
- BMI ≥ 27：肥胖

<details>
<summary>💡 參考答案</summary>

```csharp
void CalculateBMI(double weight, double height)
{
    // BMI = 體重(kg) / 身高(m)^2
    double bmi = weight / (height * height);
    
    string status;
    if (bmi < 18.5)
        status = "體重過輕";
    else if (bmi < 24)
        status = "正常範圍";
    else if (bmi < 27)
        status = "過重";
    else
        status = "肥胖";
    
    Console.WriteLine($"BMI: {bmi:F2}");
    Console.WriteLine($"狀態: {status}");
}

// 測試
CalculateBMI(70, 1.75);  // BMI: 22.86, 狀態: 正常範圍
```
</details>

### 練習 5：折扣計算
商品原價 1000 元，根據會員等級給予折扣：
- VIP：8 折
- 一般會員：9 折
- 非會員：原價

<details>
<summary>💡 參考答案</summary>

```csharp
double CalculatePrice(double originalPrice, string memberType)
{
    double discount = memberType switch
    {
        "VIP" => 0.8,
        "Member" => 0.9,
        _ => 1.0
    };
    
    return originalPrice * discount;
}

// 或使用三元運算子
double CalculatePrice2(double originalPrice, string memberType)
{
    return originalPrice * (memberType == "VIP" ? 0.8 :
                           memberType == "Member" ? 0.9 : 1.0);
}

// 測試
Console.WriteLine($"VIP: ${CalculatePrice(1000, "VIP")}");        // 800
Console.WriteLine($"會員: ${CalculatePrice(1000, "Member")}");     // 900
Console.WriteLine($"非會員: ${CalculatePrice(1000, "Guest")}");    // 1000
```
</details>

### 練習 6：判斷閏年
判斷某一年是否為閏年：
- 能被 4 整除但不能被 100 整除，或
- 能被 400 整除

<details>
<summary>💡 參考答案</summary>

```csharp
bool IsLeapYear(int year)
{
    return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
}

// 測試
Console.WriteLine($"2024: {IsLeapYear(2024)}");  // true
Console.WriteLine($"2100: {IsLeapYear(2100)}");  // false
Console.WriteLine($"2000: {IsLeapYear(2000)}");  // true
Console.WriteLine($"2023: {IsLeapYear(2023)}");  // false
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ C# 的各種運算子用法
✅ 運算子優先順序
✅ 邏輯運算與條件判斷
✅ Null 處理技巧

**建議接下來學習：**
- [03_ControlFlow.cs](03_ControlFlow.cs) - 控制流程（if、switch）
- [04_Loops.cs](04_Loops.cs) - 迴圈結構

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 運算子](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/operators/)
- [Microsoft C# 文件 - 運算子優先順序](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/operators/#operator-precedence)

---

**📌 提示**：建議實際執行 [02_Operators.cs](02_Operators.cs) 並嘗試修改數值，觀察不同運算子的效果！
