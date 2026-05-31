# C# 迴圈 - 初學者學習文件

## 📚 課程概述
本文件將引導您學習 C# 中的各種迴圈結構，包括 for、while、do-while 和 foreach 迴圈。透過實際範例，您將了解如何使用迴圈來重複執行程式碼，以及如何控制迴圈的執行流程。

---

## 📖 目錄
1. [for 迴圈](#1-for-迴圈)
2. [while 迴圈](#2-while-迴圈)
3. [do-while 迴圈](#3-do-while-迴圈)
4. [foreach 迴圈](#4-foreach-迴圈)
5. [break 和 continue](#5-break-和-continue)
6. [巢狀迴圈](#6-巢狀迴圈)
7. [迴圈比較與選擇](#7-迴圈比較與選擇)
8. [常見模式與技巧](#8-常見模式與技巧)
9. [重點整理](#-重點整理)
10. [練習題](#-練習題)

---

## 1. for 迴圈

### 📝 基本概念
`for` 迴圈用於**已知次數**的重複執行，是最常用的迴圈結構。

### 📐 語法結構

```csharp
for (初始化; 條件; 更新)
{
    // 重複執行的程式碼
}
```

**執行順序：**
1. 執行**初始化**（只執行一次）
2. 檢查**條件**（true 繼續，false 結束）
3. 執行迴圈內的程式碼
4. 執行**更新**
5. 回到步驟 2

### 💻 基本範例

```csharp
// 印出 1 到 5
for (int i = 1; i <= 5; i++)
{
    Console.Write($"{i} ");
}
// 輸出: 1 2 3 4 5

// 倒數
for (int i = 5; i >= 1; i--)
{
    Console.Write($"{i} ");
}
// 輸出: 5 4 3 2 1

// 每次增加 2
for (int i = 0; i <= 10; i += 2)
{
    Console.Write($"{i} ");
}
// 輸出: 0 2 4 6 8 10
```

### 🎯 實用範例

#### 計算總和
```csharp
// 計算 1 到 100 的總和
int sum = 0;
for (int i = 1; i <= 100; i++)
{
    sum += i;
}
Console.WriteLine($"1 到 100 的總和: {sum}");  // 5050
```

#### 印出陣列內容
```csharp
string[] names = { "Alice", "Bob", "Charlie", "David" };

for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine($"{i + 1}. {names[i]}");
}
// 輸出:
// 1. Alice
// 2. Bob
// 3. Charlie
// 4. David
```

#### 階乘計算
```csharp
// 計算 5! = 5 × 4 × 3 × 2 × 1
int n = 5;
int factorial = 1;

for (int i = 1; i <= n; i++)
{
    factorial *= i;
}

Console.WriteLine($"{n}! = {factorial}");  // 120
```

#### 星號圖案
```csharp
// 印出直角三角形
for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
// 輸出:
// *
// **
// ***
// ****
// *****
```

#### 找出質數
```csharp
// 找出 2 到 20 之間的質數
Console.WriteLine("2 到 20 之間的質數:");

for (int num = 2; num <= 20; num++)
{
    bool isPrime = true;
    
    for (int i = 2; i <= Math.Sqrt(num); i++)
    {
        if (num % i == 0)
        {
            isPrime = false;
            break;
        }
    }
    
    if (isPrime)
    {
        Console.Write($"{num} ");
    }
}
// 輸出: 2 3 5 7 11 13 17 19
```

### 💡 變化形式

```csharp
// 多個變數
for (int i = 0, j = 10; i < j; i++, j--)
{
    Console.WriteLine($"i={i}, j={j}");
}

// 無限迴圈（小心使用）
for (;;)
{
    Console.WriteLine("無限迴圈");
    break;  // 需要 break 跳出
}

// 省略初始化
int x = 0;
for (; x < 5; x++)
{
    Console.WriteLine(x);
}
```

### ⚠️ 常見錯誤

```csharp
// ❌ 錯誤：條件永遠為 true（無限迴圈）
for (int i = 1; i > 0; i++)
{
    Console.WriteLine(i);  // 永不停止
}

// ❌ 錯誤：陣列索引越界
int[] arr = { 1, 2, 3 };
for (int i = 0; i <= arr.Length; i++)  // 應該是 <
{
    Console.WriteLine(arr[i]);  // 最後會出錯
}

// ✅ 正確
for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]);
}
```

---

## 2. while 迴圈

### 📝 基本概念
`while` 迴圈在條件為 true 時重複執行，適合**不確定次數**的情況。

### 📐 語法結構

```csharp
while (條件)
{
    // 條件為 true 時執行
}
```

**執行順序：**
1. 檢查**條件**
2. 如果為 true，執行迴圈內的程式碼
3. 回到步驟 1
4. 如果為 false，結束迴圈

### 💻 基本範例

```csharp
// 倒數計時
int count = 5;
while (count > 0)
{
    Console.Write($"{count} ");
    count--;
}
Console.WriteLine("發射!");
// 輸出: 5 4 3 2 1 發射!

// 累加到超過 100
int sum = 0;
int num = 1;
while (sum <= 100)
{
    sum += num;
    num++;
}
Console.WriteLine($"總和: {sum}, 加到: {num - 1}");
```

### 🎯 實用範例

#### 使用者輸入驗證
```csharp
string input;
int age;

while (true)
{
    Console.Write("請輸入年齡 (1-120): ");
    input = Console.ReadLine();
    
    if (int.TryParse(input, out age) && age >= 1 && age <= 120)
    {
        Console.WriteLine($"您的年齡: {age}");
        break;
    }
    
    Console.WriteLine("輸入無效，請重試。");
}
```

#### 猜數字遊戲
```csharp
Random random = new Random();
int secretNumber = random.Next(1, 101);  // 1-100
int guess;
int attempts = 0;

Console.WriteLine("猜數字遊戲 (1-100)");

while (true)
{
    Console.Write("請輸入猜測: ");
    if (int.TryParse(Console.ReadLine(), out guess))
    {
        attempts++;
        
        if (guess == secretNumber)
        {
            Console.WriteLine($"🎉 答對了！猜了 {attempts} 次");
            break;
        }
        else if (guess < secretNumber)
        {
            Console.WriteLine("太小了！");
        }
        else
        {
            Console.WriteLine("太大了！");
        }
    }
}
```

#### 費氏數列
```csharp
// 印出小於 100 的費氏數列
int a = 0, b = 1;

Console.Write("費氏數列: ");
while (a <= 100)
{
    Console.Write($"{a} ");
    int temp = a;
    a = b;
    b = temp + b;
}
// 輸出: 0 1 1 2 3 5 8 13 21 34 55 89
```

#### 位數計算
```csharp
int number = 12345;
int digits = 0;
int temp = number;

while (temp > 0)
{
    digits++;
    temp /= 10;
}

Console.WriteLine($"{number} 有 {digits} 位數");  // 5 位數
```

### 💡 while vs for

```csharp
// 已知次數 → 用 for
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}

// 未知次數 → 用 while
while (!userWantsToQuit)
{
    ProcessUserInput();
}
```

---

## 3. do-while 迴圈

### 📝 基本概念
`do-while` 迴圈**至少執行一次**，然後再檢查條件。

### 📐 語法結構

```csharp
do
{
    // 至少執行一次
} while (條件);
```

**執行順序：**
1. 執行迴圈內的程式碼
2. 檢查**條件**
3. 如果為 true，回到步驟 1
4. 如果為 false，結束迴圈

### 💻 基本範例

```csharp
int number = 1;
do
{
    Console.WriteLine($"執行次數: {number}");
    number++;
} while (number <= 3);
// 輸出:
// 執行次數: 1
// 執行次數: 2
// 執行次數: 3

// 即使條件一開始就是 false，也會執行一次
int x = 10;
do
{
    Console.WriteLine("執行了一次");
} while (x < 5);  // 條件為 false，但已執行一次
```

### 🎯 實用範例

#### 選單系統
```csharp
int choice;
do
{
    Console.WriteLine("\n=== 選單 ===");
    Console.WriteLine("1. 新增資料");
    Console.WriteLine("2. 查詢資料");
    Console.WriteLine("3. 刪除資料");
    Console.WriteLine("0. 離開");
    Console.Write("請選擇: ");
    
    int.TryParse(Console.ReadLine(), out choice);
    
    switch (choice)
    {
        case 1:
            Console.WriteLine("執行新增...");
            break;
        case 2:
            Console.WriteLine("執行查詢...");
            break;
        case 3:
            Console.WriteLine("執行刪除...");
            break;
        case 0:
            Console.WriteLine("再見！");
            break;
        default:
            Console.WriteLine("無效選項！");
            break;
    }
} while (choice != 0);
```

#### 密碼驗證
```csharp
string correctPassword = "12345";
string input;
int maxAttempts = 3;
int attempts = 0;

do
{
    attempts++;
    Console.Write($"請輸入密碼 (剩餘 {maxAttempts - attempts + 1} 次機會): ");
    input = Console.ReadLine();
    
    if (input == correctPassword)
    {
        Console.WriteLine("✅ 登入成功！");
        break;
    }
    else
    {
        Console.WriteLine("❌ 密碼錯誤！");
    }
} while (attempts < maxAttempts);

if (attempts >= maxAttempts && input != correctPassword)
{
    Console.WriteLine("🔒 帳號已鎖定");
}
```

### 🎯 do-while vs while

```csharp
// while：可能一次都不執行
int x = 10;
while (x < 5)
{
    Console.WriteLine("不會執行");
}

// do-while：至少執行一次
do
{
    Console.WriteLine("至少執行一次");
} while (x < 5);
```

---

## 4. foreach 迴圈

### 📝 基本概念
`foreach` 迴圈用於**遍歷集合**中的每個元素，語法簡潔且安全。

### 📐 語法結構

```csharp
foreach (型別 變數名稱 in 集合)
{
    // 處理每個元素
}
```

### 💻 基本範例

```csharp
// 遍歷陣列
string[] fruits = { "蘋果", "香蕉", "橘子", "葡萄" };

foreach (string fruit in fruits)
{
    Console.WriteLine($"- {fruit}");
}
// 輸出:
// - 蘋果
// - 香蕉
// - 橘子
// - 葡萄

// 遍歷數字陣列
int[] numbers = { 1, 2, 3, 4, 5 };
int sum = 0;

foreach (int num in numbers)
{
    sum += num;
}
Console.WriteLine($"總和: {sum}");  // 15
```

### 🎯 實用範例

#### 字串處理
```csharp
string text = "Hello";

Console.Write("每個字元: ");
foreach (char c in text)
{
    Console.Write($"{c} ");
}
// 輸出: H e l l o

// 計算母音數量
int vowelCount = 0;
foreach (char c in text.ToLower())
{
    if ("aeiou".Contains(c))
    {
        vowelCount++;
    }
}
Console.WriteLine($"\n母音數量: {vowelCount}");  // 2 (e, o)
```

#### List 集合
```csharp
using System.Collections.Generic;

List<string> students = new List<string> 
{ 
    "張三", "李四", "王五", "趙六" 
};

Console.WriteLine("學生名單:");
int index = 1;
foreach (string student in students)
{
    Console.WriteLine($"{index}. {student}");
    index++;
}
```

#### Dictionary 字典
```csharp
Dictionary<string, int> scores = new Dictionary<string, int>
{
    { "數學", 85 },
    { "英文", 90 },
    { "自然", 78 }
};

Console.WriteLine("成績:");
foreach (KeyValuePair<string, int> item in scores)
{
    Console.WriteLine($"{item.Key}: {item.Value} 分");
}

// 或使用 var
foreach (var item in scores)
{
    Console.WriteLine($"{item.Key}: {item.Value} 分");
}
```

#### 過濾資料
```csharp
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

Console.Write("偶數: ");
foreach (int num in numbers)
{
    if (num % 2 == 0)
    {
        Console.Write($"{num} ");
    }
}
// 輸出: 2 4 6 8 10

Console.Write("\n大於 5 的數: ");
foreach (int num in numbers)
{
    if (num > 5)
    {
        Console.Write($"{num} ");
    }
}
// 輸出: 6 7 8 9 10
```

### ⚠️ foreach 的限制

```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

// ❌ 不能修改集合元素
foreach (int num in numbers)
{
    // num = num * 2;  // 編譯錯誤！
}

// ✅ 使用 for 迴圈修改
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = numbers[i] * 2;
}

// ❌ 不能在迭代時修改集合大小
List<int> list = new List<int> { 1, 2, 3 };
foreach (int num in list)
{
    // list.Add(4);  // 執行時錯誤！
}

// ✅ 使用 for 迴圈（反向）
for (int i = list.Count - 1; i >= 0; i--)
{
    if (list[i] % 2 == 0)
    {
        list.RemoveAt(i);
    }
}
```

---

## 5. break 和 continue

### 📝 基本概念
- **break**：立即跳出迴圈
- **continue**：跳過本次迴圈，繼續下一次

### 💻 break 範例

```csharp
// 找到第一個大於 5 的數字
for (int i = 1; i <= 10; i++)
{
    if (i > 5)
    {
        Console.WriteLine($"找到: {i}");
        break;  // 跳出迴圈
    }
}
// 輸出: 找到: 6

// 搜尋陣列
string[] names = { "Alice", "Bob", "Charlie", "David" };
string searchName = "Charlie";
bool found = false;

foreach (string name in names)
{
    if (name == searchName)
    {
        Console.WriteLine($"找到 {searchName}！");
        found = true;
        break;
    }
}

if (!found)
{
    Console.WriteLine($"找不到 {searchName}");
}
```

### 💻 continue 範例

```csharp
// 只印出奇數
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0)
    {
        continue;  // 跳過偶數
    }
    Console.Write($"{i} ");
}
// 輸出: 1 3 5 7 9

// 跳過特定值
for (int i = 1; i <= 5; i++)
{
    if (i == 3)
    {
        continue;  // 跳過 3
    }
    Console.Write($"{i} ");
}
// 輸出: 1 2 4 5
```

### 🎯 實用範例

#### 驗證輸入（break）
```csharp
while (true)
{
    Console.Write("請輸入年齡: ");
    string input = Console.ReadLine();
    
    if (int.TryParse(input, out int age) && age > 0 && age < 150)
    {
        Console.WriteLine($"年齡: {age}");
        break;  // 輸入有效，跳出
    }
    
    Console.WriteLine("輸入無效，請重試");
}
```

#### 過濾資料（continue）
```csharp
int[] scores = { 85, -1, 90, 78, -1, 92, 88 };

Console.WriteLine("有效分數:");
int sum = 0;
int count = 0;

foreach (int score in scores)
{
    if (score < 0)
    {
        continue;  // 跳過無效分數
    }
    
    Console.WriteLine($"- {score}");
    sum += score;
    count++;
}

double average = (double)sum / count;
Console.WriteLine($"平均: {average:F2}");
```

#### 巢狀迴圈中的 break
```csharp
// break 只跳出最內層迴圈
bool found = false;
for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 3; j++)
    {
        Console.WriteLine($"i={i}, j={j}");
        if (i == 2 && j == 2)
        {
            found = true;
            break;  // 只跳出內層迴圈
        }
    }
    if (found) break;  // 跳出外層迴圈
}
```

---

## 6. 巢狀迴圈

### 📝 基本概念
巢狀迴圈是在迴圈內部再包含另一個迴圈，常用於處理二維結構。

### 💻 基本範例

```csharp
// 簡單巢狀迴圈
for (int i = 1; i <= 3; i++)
{
    for (int j = 1; j <= 3; j++)
    {
        Console.WriteLine($"i={i}, j={j}");
    }
}
// 輸出: (1,1) (1,2) (1,3) (2,1) (2,2) (2,3) (3,1) (3,2) (3,3)
```

### 🎯 九九乘法表

```csharp
Console.WriteLine("=== 九九乘法表 ===");

for (int i = 1; i <= 9; i++)
{
    for (int j = 1; j <= 9; j++)
    {
        Console.Write($"{i}x{j}={i * j,2}  ");
    }
    Console.WriteLine();
}

// 更美觀的版本
for (int i = 2; i <= 9; i++)
{
    Console.WriteLine($"\n{i} 的乘法:");
    for (int j = 1; j <= 9; j++)
    {
        Console.WriteLine($"{i} × {j} = {i * j,2}");
    }
}
```

### 🎯 圖案繪製

```csharp
// 直角三角形
Console.WriteLine("直角三角形:");
for (int i = 1; i <= 5; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}
// 輸出:
// * 
// * * 
// * * * 
// * * * * 
// * * * * * 

// 倒直角三角形
Console.WriteLine("\n倒直角三角形:");
for (int i = 5; i >= 1; i--)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}

// 金字塔
Console.WriteLine("\n金字塔:");
for (int i = 1; i <= 5; i++)
{
    // 印空格
    for (int j = 1; j <= 5 - i; j++)
    {
        Console.Write(" ");
    }
    // 印星號
    for (int k = 1; k <= 2 * i - 1; k++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
// 輸出:
//     *
//    ***
//   *****
//  *******
// *********
```

### 🎯 二維陣列處理

```csharp
int[,] matrix = 
{
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};

Console.WriteLine("矩陣:");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write($"{matrix[i, j],3}");
    }
    Console.WriteLine();
}

// 計算總和
int sum = 0;
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        sum += matrix[i, j];
    }
}
Console.WriteLine($"總和: {sum}");  // 45
```

### 🎯 尋找配對

```csharp
int[] arr1 = { 1, 2, 3, 4, 5 };
int[] arr2 = { 3, 4, 5, 6, 7 };

Console.WriteLine("共同元素:");
foreach (int num1 in arr1)
{
    foreach (int num2 in arr2)
    {
        if (num1 == num2)
        {
            Console.Write($"{num1} ");
        }
    }
}
// 輸出: 3 4 5
```

---

## 7. 迴圈比較與選擇

### 📊 迴圈比較表

| 迴圈類型 | 適用情境 | 特點 | 範例 |
|----------|----------|------|------|
| **for** | 已知次數 | 簡潔，有計數器 | 重複 10 次 |
| **while** | 未知次數 | 先判斷後執行 | 直到使用者輸入正確 |
| **do-while** | 至少執行一次 | 先執行後判斷 | 選單系統 |
| **foreach** | 遍歷集合 | 簡潔安全 | 處理陣列元素 |

### 🎯 選擇指南

```csharp
// 已知次數 → for
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i);
}

// 遍歷集合 → foreach
foreach (var item in collection)
{
    Console.WriteLine(item);
}

// 條件不確定 → while
while (!isComplete)
{
    ProcessData();
}

// 至少執行一次 → do-while
do
{
    ShowMenu();
} while (choice != 0);

// 需要索引 → for (不是 foreach)
for (int i = 0; i < array.Length; i++)
{
    Console.WriteLine($"索引 {i}: {array[i]}");
}
```

---

## 8. 常見模式與技巧

### 🎯 累加模式

```csharp
// 計算總和
int sum = 0;
for (int i = 1; i <= 100; i++)
{
    sum += i;
}

// 計算乘積
int product = 1;
for (int i = 1; i <= 5; i++)
{
    product *= i;
}

// 計數
int count = 0;
foreach (int num in numbers)
{
    if (num > 0)
    {
        count++;
    }
}
```

### 🎯 尋找模式

```csharp
// 找最大值
int[] numbers = { 3, 7, 2, 9, 1, 5 };
int max = numbers[0];

foreach (int num in numbers)
{
    if (num > max)
    {
        max = num;
    }
}

// 找最小值
int min = numbers[0];
foreach (int num in numbers)
{
    if (num < min)
    {
        min = num;
    }
}

// 線性搜尋
int target = 9;
int index = -1;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] == target)
    {
        index = i;
        break;
    }
}
```

### 🎯 反轉陣列

```csharp
int[] arr = { 1, 2, 3, 4, 5 };

// 方法 1：使用額外陣列
int[] reversed = new int[arr.Length];
for (int i = 0; i < arr.Length; i++)
{
    reversed[i] = arr[arr.Length - 1 - i];
}

// 方法 2：原地反轉
for (int i = 0; i < arr.Length / 2; i++)
{
    int temp = arr[i];
    arr[i] = arr[arr.Length - 1 - i];
    arr[arr.Length - 1 - i] = temp;
}
```

### 🎯 過濾與轉換

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// 過濾偶數
List<int> evenNumbers = new List<int>();
foreach (int num in numbers)
{
    if (num % 2 == 0)
    {
        evenNumbers.Add(num);
    }
}

// 轉換（平方）
List<int> squares = new List<int>();
foreach (int num in numbers)
{
    squares.Add(num * num);
}
```

### ⚠️ 效能考量

```csharp
// ❌ 效能較差：每次都計算 Length
for (int i = 0; i < array.Length; i++)
{
    // 重複計算 Length
}

// ✅ 效能較好：快取長度
int length = array.Length;
for (int i = 0; i < length; i++)
{
    // 只計算一次
}

// ❌ 字串串接效能差
string result = "";
for (int i = 0; i < 1000; i++)
{
    result += i;  // 每次都建立新字串
}

// ✅ 使用 StringBuilder
StringBuilder sb = new StringBuilder();
for (int i = 0; i < 1000; i++)
{
    sb.Append(i);
}
string result2 = sb.ToString();
```

---

## 🎯 重點整理

### 迴圈速查

```csharp
// for：已知次數
for (int i = 0; i < 10; i++) { }

// while：條件控制
while (condition) { }

// do-while：至少一次
do { } while (condition);

// foreach：遍歷集合
foreach (var item in collection) { }

// break：跳出迴圈
if (condition) break;

// continue：跳過本次
if (condition) continue;
```

### 常見用途

| 任務 | 推薦迴圈 |
|------|----------|
| 重複 N 次 | `for` |
| 遍歷陣列/集合 | `foreach` |
| 等待條件 | `while` |
| 選單系統 | `do-while` |
| 需要索引 | `for` |
| 簡單遍歷 | `foreach` |

---

## 📝 練習題

### 練習 1：FizzBuzz
印出 1 到 100，但：
- 3 的倍數印 "Fizz"
- 5 的倍數印 "Buzz"
- 15 的倍數印 "FizzBuzz"

<details>
<summary>💡 參考答案</summary>

```csharp
for (int i = 1; i <= 100; i++)
{
    if (i % 15 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else if (i % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else
    {
        Console.WriteLine(i);
    }
}
```
</details>

### 練習 2：質數判斷
判斷一個數字是否為質數。

<details>
<summary>💡 參考答案</summary>

```csharp
bool IsPrime(int number)
{
    if (number <= 1) return false;
    if (number == 2) return true;
    if (number % 2 == 0) return false;
    
    for (int i = 3; i <= Math.Sqrt(number); i += 2)
    {
        if (number % i == 0)
        {
            return false;
        }
    }
    
    return true;
}

// 測試
Console.WriteLine(IsPrime(17));  // true
Console.WriteLine(IsPrime(20));  // false
```
</details>

### 練習 3：反轉字串
不使用內建函式反轉字串。

<details>
<summary>💡 參考答案</summary>

```csharp
string ReverseString(string str)
{
    char[] chars = str.ToCharArray();
    
    for (int i = 0; i < chars.Length / 2; i++)
    {
        char temp = chars[i];
        chars[i] = chars[chars.Length - 1 - i];
        chars[chars.Length - 1 - i] = temp;
    }
    
    return new string(chars);
}

// 測試
Console.WriteLine(ReverseString("Hello"));  // "olleH"
Console.WriteLine(ReverseString("12345"));  // "54321"
```
</details>

### 練習 4：計算平均分
計算陣列中所有數字的平均值，忽略負數。

<details>
<summary>💡 參考答案</summary>

```csharp
double CalculateAverage(int[] numbers)
{
    int sum = 0;
    int count = 0;
    
    foreach (int num in numbers)
    {
        if (num >= 0)
        {
            sum += num;
            count++;
        }
    }
    
    return count > 0 ? (double)sum / count : 0;
}

// 測試
int[] scores = { 85, 90, -1, 78, 92, -1, 88 };
double avg = CalculateAverage(scores);
Console.WriteLine($"平均: {avg:F2}");  // 86.60
```
</details>

### 練習 5：印出菱形
印出指定大小的菱形圖案。

<details>
<summary>💡 參考答案</summary>

```csharp
void PrintDiamond(int size)
{
    // 上半部（含中間）
    for (int i = 1; i <= size; i++)
    {
        // 印空格
        for (int j = 1; j <= size - i; j++)
        {
            Console.Write(" ");
        }
        // 印星號
        for (int k = 1; k <= 2 * i - 1; k++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
    
    // 下半部
    for (int i = size - 1; i >= 1; i--)
    {
        // 印空格
        for (int j = 1; j <= size - i; j++)
        {
            Console.Write(" ");
        }
        // 印星號
        for (int k = 1; k <= 2 * i - 1; k++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }
}

// 測試
PrintDiamond(5);
// 輸出:
//     *
//    ***
//   *****
//  *******
// *********
//  *******
//   *****
//    ***
//     *
```
</details>

### 練習 6：找出第二大的數
找出陣列中第二大的數字。

<details>
<summary>💡 參考答案</summary>

```csharp
int FindSecondLargest(int[] numbers)
{
    if (numbers.Length < 2)
    {
        throw new ArgumentException("陣列至少要有 2 個元素");
    }
    
    int max = int.MinValue;
    int secondMax = int.MinValue;
    
    foreach (int num in numbers)
    {
        if (num > max)
        {
            secondMax = max;
            max = num;
        }
        else if (num > secondMax && num != max)
        {
            secondMax = num;
        }
    }
    
    return secondMax;
}

// 測試
int[] arr = { 3, 7, 2, 9, 1, 5, 8 };
Console.WriteLine($"第二大: {FindSecondLargest(arr)}");  // 8
```
</details>

### 練習 7：字串中的單字計數
計算字串中有多少個單字。

<details>
<summary>💡 參考答案</summary>

```csharp
int CountWords(string text)
{
    if (string.IsNullOrWhiteSpace(text))
    {
        return 0;
    }
    
    int count = 0;
    bool inWord = false;
    
    foreach (char c in text)
    {
        if (char.IsWhiteSpace(c))
        {
            inWord = false;
        }
        else if (!inWord)
        {
            count++;
            inWord = true;
        }
    }
    
    return count;
}

// 測試
Console.WriteLine(CountWords("Hello World"));           // 2
Console.WriteLine(CountWords("  C#  is  awesome  "));  // 3
Console.WriteLine(CountWords(""));                      // 0
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ for、while、do-while、foreach 迴圈
✅ break 和 continue 的使用
✅ 巢狀迴圈的應用
✅ 常見迴圈模式
✅ 迴圈選擇策略

**建議接下來學習：**
- [05_ArraysAndCollections.cs](05_ArraysAndCollections.cs) - 陣列與集合
- LINQ 查詢語法（進階迴圈操作）

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 迴圈陳述式](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/statements/iteration-statements)
- [Microsoft C# 文件 - foreach](https://learn.microsoft.com/zh-tw/dotnet/csharp/language-reference/statements/iteration-statements#the-foreach-statement)
- [迴圈效能最佳化](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/concepts/performance/)

---

**📌 提示**：建議實際執行 [04_Loops.cs](04_Loops.cs) 並嘗試修改迴圈條件，觀察不同的執行結果！練習是掌握迴圈的最佳方法！
