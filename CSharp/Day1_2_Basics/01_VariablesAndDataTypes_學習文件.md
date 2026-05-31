# C# 變數與資料型別 - 初學者學習文件

## 📚 課程概述
本文件將引導您學習 C# 程式設計中最基礎且重要的概念：**變數與資料型別**。透過實際範例，您將了解如何儲存和操作不同類型的資料。

---

## 📖 目錄
1. [整數型別 (Integer Types)](#1-整數型別)
2. [浮點數型別 (Floating-Point Types)](#2-浮點數型別)
3. [字元與字串 (Characters and Strings)](#3-字元與字串)
4. [布林值 (Boolean)](#4-布林值)
5. [型別推斷 (Type Inference)](#5-型別推斷---var-關鍵字)
6. [常數 (Constants)](#6-常數)
7. [型別轉換 (Type Conversion)](#7-型別轉換)
8. [重點整理](#-重點整理)
9. [練習題](#-練習題)

---

## 1. 整數型別

### 📝 說明
整數型別用於儲存**沒有小數點的數字**，C# 提供了不同大小的整數型別：

| 型別 | 大小 | 範圍 | 用途 |
|------|------|------|------|
| `short` | 16 位元 | -32,768 到 32,767 | 小數字 |
| `int` | 32 位元 | -2,147,483,648 到 2,147,483,647 | 一般用途（最常用） |
| `long` | 64 位元 | -9,223,372,036,854,775,808 到 9,223,372,036,854,775,807 | 大數字 |

### 💻 程式碼範例
```csharp
int age = 25;                    // 一般整數
long population = 7800000000L;   // 大數字，後面加 L
short smallNumber = 100;         // 小數字
```

### 💡 重點提醒
- `int` 是最常用的整數型別
- `long` 型別的數字後面要加上 `L` 後綴
- 選擇適當的型別可以節省記憶體空間

---

## 2. 浮點數型別

### 📝 說明
浮點數型別用於儲存**有小數點的數字**：

| 型別 | 精度 | 大小 | 後綴 | 用途 |
|------|------|------|------|------|
| `float` | 7 位數 | 32 位元 | `f` 或 `F` | 一般小數 |
| `double` | 15-16 位數 | 64 位元 | 可省略 | 科學計算（預設） |
| `decimal` | 28-29 位數 | 128 位元 | `m` 或 `M` | 金融計算 |

### 💻 程式碼範例
```csharp
float price = 19.99f;           // 後面加 f
double pi = 3.14159265359;      // 預設型別
decimal money = 1000.50m;       // 金融用，後面加 m
```

### 💡 重點提醒
- `float` 和 `decimal` 必須加上後綴（`f` 或 `m`）
- 處理**金錢**時使用 `decimal` 以避免精度問題
- 一般科學計算使用 `double`

---

## 3. 字元與字串

### 📝 說明
- **`char`**：儲存**單一字元**，使用**單引號** `' '`
- **`string`**：儲存**多個字元（文字）**，使用**雙引號** `" "`

### 💻 程式碼範例
```csharp
char grade = 'A';              // 單一字元，用單引號
string name = "張小明";         // 文字字串，用雙引號
```

### 💡 重點提醒
- `char` 只能儲存**一個**字元
- `string` 可以儲存任意長度的文字
- 注意單引號和雙引號的區別

---

## 4. 布林值

### 📝 說明
`bool` 型別只有兩個值：`true`（真）或 `false`（假），常用於條件判斷。

### 💻 程式碼範例
```csharp
bool isStudent = true;          // 真
bool hasLicense = false;        // 假
```

### 💡 使用情境
- 檢查條件是否成立
- 記錄狀態（開/關、是/否）
- 流程控制（if 判斷式）

---

## 5. 型別推斷 - var 關鍵字

### 📝 說明
使用 `var` 關鍵字可以讓編譯器**自動推斷**變數型別，但變數型別一旦確定就無法改變。

### 💻 程式碼範例
```csharp
var autoInt = 100;              // 推斷為 int
var autoString = "Hello";       // 推斷為 string
var autoDouble = 3.14;          // 推斷為 double
```

### 💡 重點提醒
- 使用 `var` 時**必須立即賦值**
- 編譯器會根據右邊的值推斷型別
- 推斷後型別就固定，不可改變
- 可以用 `.GetType()` 查看實際型別

---

## 6. 常數

### 📝 說明
使用 `const` 宣告的變數為**常數**，一旦賦值後就**無法更改**。

### 💻 程式碼範例
```csharp
const double TAX_RATE = 0.05;   // 稅率固定為 5%
```

### 💡 重點提醒
- 常數命名習慣使用**全大寫**加底線
- 常數在編譯時就確定值
- 適用於不會改變的值（如圓周率、稅率等）

---

## 7. 型別轉換

### 📝 說明
型別轉換分為兩種：

#### 7.1 隱式轉換（自動轉換）
- 從**小型別**轉換到**大型別**
- 不會損失資料
- 編譯器自動處理

```csharp
int num1 = 10;
double num2 = num1;             // int → double (安全)
```

#### 7.2 明示轉換（強制轉換）
- 從**大型別**轉換到**小型別**
- 可能損失資料（小數部分會被截掉）
- 需要使用 `(型別)` 語法

```csharp
double num3 = 9.8;
int num4 = (int)num3;           // double → int (結果為 9)
```

#### 7.3 字串轉數字
使用 `Parse()` 或 `TryParse()` 方法：

```csharp
string numStr = "123";
int parsedNum = int.Parse(numStr);  // "123" → 123
```

### 💡 重點提醒
- 隱式轉換是**安全**的
- 明示轉換可能**損失資料**
- 字串轉換要注意格式正確，否則會拋出例外

---

## 🎯 重點整理

### 常用資料型別速查表

| 類別 | 型別 | 範例 | 注意事項 |
|------|------|------|----------|
| **整數** | `int` | `int age = 25;` | 最常用 |
| **整數** | `long` | `long num = 100L;` | 加 `L` 後綴 |
| **小數** | `double` | `double pi = 3.14;` | 預設小數型別 |
| **小數** | `decimal` | `decimal price = 9.99m;` | 金融用，加 `m` 後綴 |
| **小數** | `float` | `float x = 1.5f;` | 加 `f` 後綴 |
| **文字** | `string` | `string name = "Tom";` | 雙引號 |
| **字元** | `char` | `char c = 'A';` | 單引號 |
| **布林** | `bool` | `bool flag = true;` | true/false |

### 命名規則
- 變數名稱使用 **camelCase**（小駝峰）：`firstName`, `totalPrice`
- 常數使用 **UPPER_CASE**（全大寫）：`TAX_RATE`, `MAX_VALUE`
- 類別名稱使用 **PascalCase**（大駝峰）：`VariablesAndDataTypes`

---

## 📝 練習題

### 練習 1：基本宣告
宣告以下變數並賦予適當的值：
1. 學生姓名（字串）
2. 學生年齡（整數）
3. 學生成績（小數）
4. 是否及格（布林值）

<details>
<summary>💡 參考答案</summary>

```csharp
string studentName = "王小華";
int studentAge = 18;
double score = 85.5;
bool isPassed = true;
```
</details>

### 練習 2：型別轉換
完成以下轉換：
1. 將字串 `"456"` 轉換為整數
2. 將整數 `100` 轉換為浮點數
3. 將浮點數 `7.9` 轉換為整數

<details>
<summary>💡 參考答案</summary>

```csharp
// 1. 字串轉整數
string str = "456";
int num1 = int.Parse(str);

// 2. 整數轉浮點數
int num2 = 100;
double num3 = num2;  // 隱式轉換

// 3. 浮點數轉整數
double num4 = 7.9;
int num5 = (int)num4;  // 結果為 7
```
</details>

### 練習 3：計算程式
撰寫一個程式計算商品總價：
- 商品單價：99.5 元
- 數量：3 個
- 稅率：5%
- 計算並輸出總價

<details>
<summary>💡 參考答案</summary>

```csharp
decimal unitPrice = 99.5m;
int quantity = 3;
const decimal TAX_RATE = 0.05m;

decimal subtotal = unitPrice * quantity;
decimal tax = subtotal * TAX_RATE;
decimal total = subtotal + tax;

Console.WriteLine($"小計: {subtotal} 元");
Console.WriteLine($"稅金: {tax} 元");
Console.WriteLine($"總計: {total} 元");
```
</details>

### 練習 4：var 關鍵字
使用 `var` 宣告以下變數，並用 `.GetType()` 檢查型別：
1. 數字 `42`
2. 文字 `"Hello C#"`
3. 小數 `3.14159`

<details>
<summary>💡 參考答案</summary>

```csharp
var num = 42;
var text = "Hello C#";
var pi = 3.14159;

Console.WriteLine(num.GetType());    // System.Int32
Console.WriteLine(text.GetType());   // System.String
Console.WriteLine(pi.GetType());     // System.Double
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ C# 的基本資料型別
✅ 如何宣告和使用變數
✅ 型別之間的轉換
✅ 常數的使用

**建議接下來學習：**
- [02_Operators.cs](02_Operators.cs) - 運算子
- [03_ControlFlow.cs](03_ControlFlow.cs) - 控制流程

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 資料型別](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/builtin-types/built-in-types)
- [Microsoft C# 文件 - 型別轉換](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/types/casting-and-type-conversions)

---

**📌 提示**：建議實際執行 [01_VariablesAndDataTypes.cs](01_VariablesAndDataTypes.cs) 並觀察輸出結果，加深理解！
