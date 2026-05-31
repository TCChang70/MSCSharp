# C# 陣列與集合 - 初學者學習文件

## 📚 課程概述
本文件將引導您學習 C# 中的陣列和集合，包括一維陣列、多維陣列、List、Dictionary 等常用資料結構。透過實際範例，您將了解如何儲存和操作多個資料項目。

---

## 📖 目錄
1. [一維陣列 (Single-Dimensional Arrays)](#1-一維陣列)
2. [二維陣列 (Multi-Dimensional Arrays)](#2-二維陣列)
3. [鋸齒陣列 (Jagged Arrays)](#3-鋸齒陣列)
4. [List<T> 泛型集合](#4-listt-泛型集合)
5. [Dictionary<TKey, TValue> 字典](#5-dictionarytkey-tvalue-字典)
6. [其他常用集合](#6-其他常用集合)
7. [陣列常用方法](#7-陣列常用方法)
8. [LINQ 基礎查詢](#8-linq-基礎查詢)
9. [集合選擇指南](#9-集合選擇指南)
10. [重點整理](#-重點整理)
11. [練習題](#-練習題)

---

## 1. 一維陣列

### 📝 基本概念
陣列是**固定大小**的資料結構，用於儲存**相同型別**的多個元素。

### 📐 語法結構

```csharp
// 宣告與初始化
型別[] 陣列名稱 = new 型別[大小];

// 或直接初始化
型別[] 陣列名稱 = { 元素1, 元素2, 元素3 };
```

### 💻 基本範例

```csharp
// 方法 1：宣告後賦值
int[] numbers = new int[5];  // 建立長度為 5 的陣列
numbers[0] = 10;
numbers[1] = 20;
numbers[2] = 30;
numbers[3] = 40;
numbers[4] = 50;

// 方法 2：直接初始化
int[] numbers2 = { 10, 20, 30, 40, 50 };

// 方法 3：使用 new 關鍵字
int[] numbers3 = new int[] { 10, 20, 30, 40, 50 };

// 方法 4：隱式型別
var numbers4 = new[] { 10, 20, 30, 40, 50 };
```

### 🎯 存取陣列元素

```csharp
int[] numbers = { 10, 20, 30, 40, 50 };

// 讀取元素（索引從 0 開始）
Console.WriteLine(numbers[0]);  // 10
Console.WriteLine(numbers[2]);  // 30
Console.WriteLine(numbers[4]);  // 50

// 修改元素
numbers[1] = 25;
Console.WriteLine(numbers[1]);  // 25

// 陣列長度
Console.WriteLine($"陣列長度: {numbers.Length}");  // 5

// 最後一個元素
Console.WriteLine($"最後元素: {numbers[numbers.Length - 1]}");  // 50
```

### 🎯 遍歷陣列

```csharp
int[] numbers = { 10, 20, 30, 40, 50 };

// 使用 for 迴圈
Console.WriteLine("使用 for:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine($"numbers[{i}] = {numbers[i]}");
}

// 使用 foreach 迴圈
Console.WriteLine("\n使用 foreach:");
foreach (int num in numbers)
{
    Console.WriteLine(num);
}
```

### 🎯 實用範例

#### 計算平均分
```csharp
int[] scores = { 85, 92, 78, 90, 88 };
int sum = 0;

foreach (int score in scores)
{
    sum += score;
}

double average = (double)sum / scores.Length;
Console.WriteLine($"平均分數: {average:F2}");  // 86.60
```

#### 找出最大值和最小值
```csharp
int[] numbers = { 15, 23, 8, 42, 16, 4, 31 };

int max = numbers[0];
int min = numbers[0];

foreach (int num in numbers)
{
    if (num > max) max = num;
    if (num < min) min = num;
}

Console.WriteLine($"最大值: {max}");  // 42
Console.WriteLine($"最小值: {min}");  // 4
```

#### 反轉陣列
```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

for (int i = 0; i < numbers.Length / 2; i++)
{
    int temp = numbers[i];
    numbers[i] = numbers[numbers.Length - 1 - i];
    numbers[numbers.Length - 1 - i] = temp;
}

Console.WriteLine(string.Join(", ", numbers));  // 5, 4, 3, 2, 1
```

### 🎯 字串陣列

```csharp
// 宣告字串陣列
string[] fruits = { "蘋果", "香蕉", "橘子", "葡萄" };

// 遍歷
Console.WriteLine("水果清單:");
for (int i = 0; i < fruits.Length; i++)
{
    Console.WriteLine($"{i + 1}. {fruits[i]}");
}

// 修改
fruits[1] = "草莓";
Console.WriteLine(string.Join(", ", fruits));
```

### ⚠️ 常見錯誤

```csharp
int[] numbers = new int[5];

// ❌ 索引越界
// numbers[5] = 10;  // IndexOutOfRangeException

// ❌ 陣列大小不可改變
// numbers.Length = 10;  // 編譯錯誤

// ✅ 需要建立新陣列
int[] newNumbers = new int[10];
Array.Copy(numbers, newNumbers, numbers.Length);
```

---

## 2. 二維陣列

### 📝 基本概念
二維陣列是**矩形**結構，類似表格，有行和列。

### 📐 語法結構

```csharp
// 宣告
型別[,] 陣列名稱 = new 型別[行數, 列數];

// 或直接初始化
型別[,] 陣列名稱 = {
    { 值11, 值12, 值13 },
    { 值21, 值22, 值23 }
};
```

### 💻 基本範例

```csharp
// 建立 3x3 矩陣
int[,] matrix = {
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};

// 存取元素
Console.WriteLine(matrix[0, 0]);  // 1
Console.WriteLine(matrix[1, 2]);  // 6
Console.WriteLine(matrix[2, 1]);  // 8

// 修改元素
matrix[1, 1] = 50;

// 取得維度
int rows = matrix.GetLength(0);     // 3 (行數)
int cols = matrix.GetLength(1);     // 3 (列數)
Console.WriteLine($"{rows}x{cols} 矩陣");
```

### 🎯 遍歷二維陣列

```csharp
int[,] matrix = {
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};

// 使用巢狀迴圈
Console.WriteLine("矩陣:");
for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int j = 0; j < matrix.GetLength(1); j++)
    {
        Console.Write($"{matrix[i, j],3} ");
    }
    Console.WriteLine();
}
// 輸出:
//   1   2   3
//   4   5   6
//   7   8   9
```

### 🎯 實用範例

#### 成績表
```csharp
// 3 位學生，4 科成績
int[,] grades = {
    { 85, 90, 78, 92 },  // 學生 1
    { 88, 76, 95, 84 },  // 學生 2
    { 92, 88, 91, 89 }   // 學生 3
};

string[] subjects = { "國文", "英文", "數學", "自然" };

// 計算每位學生的平均
for (int i = 0; i < grades.GetLength(0); i++)
{
    int sum = 0;
    for (int j = 0; j < grades.GetLength(1); j++)
    {
        sum += grades[i, j];
    }
    double avg = (double)sum / grades.GetLength(1);
    Console.WriteLine($"學生 {i + 1} 平均: {avg:F2}");
}

// 計算每科的平均
for (int j = 0; j < grades.GetLength(1); j++)
{
    int sum = 0;
    for (int i = 0; i < grades.GetLength(0); i++)
    {
        sum += grades[i, j];
    }
    double avg = (double)sum / grades.GetLength(0);
    Console.WriteLine($"{subjects[j]} 平均: {avg:F2}");
}
```

#### 矩陣運算
```csharp
// 矩陣相加
int[,] matrix1 = { { 1, 2 }, { 3, 4 } };
int[,] matrix2 = { { 5, 6 }, { 7, 8 } };
int[,] result = new int[2, 2];

for (int i = 0; i < 2; i++)
{
    for (int j = 0; j < 2; j++)
    {
        result[i, j] = matrix1[i, j] + matrix2[i, j];
    }
}

// 結果: { {6, 8}, {10, 12} }
```

---

## 3. 鋸齒陣列

### 📝 基本概念
鋸齒陣列（Jagged Array）是**陣列的陣列**，每一行可以有**不同長度**。

### 📐 語法結構

```csharp
// 宣告
型別[][] 陣列名稱 = new 型別[行數][];

// 初始化每一行
陣列名稱[0] = new 型別[長度1];
陣列名稱[1] = new 型別[長度2];
```

### 💻 基本範例

```csharp
// 建立鋸齒陣列
int[][] jaggedArray = new int[3][];
jaggedArray[0] = new int[] { 1, 2 };          // 2 個元素
jaggedArray[1] = new int[] { 3, 4, 5 };       // 3 個元素
jaggedArray[2] = new int[] { 6, 7, 8, 9 };    // 4 個元素

// 或直接初始化
int[][] jagged = {
    new int[] { 1, 2 },
    new int[] { 3, 4, 5 },
    new int[] { 6, 7, 8, 9 }
};

// 存取元素
Console.WriteLine(jaggedArray[0][1]);  // 2
Console.WriteLine(jaggedArray[1][2]);  // 5
Console.WriteLine(jaggedArray[2][3]);  // 9
```

### 🎯 遍歷鋸齒陣列

```csharp
int[][] jaggedArray = {
    new int[] { 1, 2 },
    new int[] { 3, 4, 5 },
    new int[] { 6, 7, 8, 9 }
};

Console.WriteLine("鋸齒陣列:");
for (int i = 0; i < jaggedArray.Length; i++)
{
    Console.Write($"Row {i}: ");
    for (int j = 0; j < jaggedArray[i].Length; j++)
    {
        Console.Write($"{jaggedArray[i][j]} ");
    }
    Console.WriteLine();
}

// 或使用 foreach
foreach (int[] row in jaggedArray)
{
    foreach (int num in row)
    {
        Console.Write($"{num} ");
    }
    Console.WriteLine();
}
```

### 🎯 實用範例

#### 不規則資料儲存
```csharp
// 每個月的天數（非閏年）
int[][] daysInMonth = {
    new int[] { 31 },              // 1月
    new int[] { 28 },              // 2月
    new int[] { 31 },              // 3月
    new int[] { 30 },              // 4月
    new int[] { 31 },              // 5月
    new int[] { 30 },              // 6月
    new int[] { 31 },              // 7月
    new int[] { 31 },              // 8月
    new int[] { 30 },              // 9月
    new int[] { 31 },              // 10月
    new int[] { 30 },              // 11月
    new int[] { 31 }               // 12月
};

// 學生答題記錄（每題選項數不同）
string[][] studentAnswers = {
    new string[] { "A", "B" },           // 第1題 2選項
    new string[] { "A", "B", "C" },      // 第2題 3選項
    new string[] { "A", "B", "C", "D" }  // 第3題 4選項
};
```

### 🎯 鋸齒陣列 vs 二維陣列

```csharp
// 二維陣列：矩形，每行長度相同
int[,] rectangular = new int[3, 4];  // 3x4 固定

// 鋸齒陣列：每行長度可不同
int[][] jagged = new int[3][];
jagged[0] = new int[2];  // 第1行 2個元素
jagged[1] = new int[5];  // 第2行 5個元素
jagged[2] = new int[3];  // 第3行 3個元素
```

---

## 4. List&lt;T&gt; 泛型集合

### 📝 基本概念
`List<T>` 是**動態大小**的集合，可以**自動擴充**，是最常用的集合型別。

### 📐 語法結構

```csharp
using System.Collections.Generic;

List<型別> 變數名稱 = new List<型別>();
```

### 💻 基本操作

```csharp
using System.Collections.Generic;

// 建立空 List
List<string> cities = new List<string>();

// 新增元素
cities.Add("台北");
cities.Add("台中");
cities.Add("台南");
cities.Add("高雄");

// 使用集合初始化器
List<string> cities2 = new List<string> 
{ 
    "台北", "台中", "台南", "高雄" 
};

// 存取元素
Console.WriteLine(cities[0]);  // 台北
cities[1] = "新竹";            // 修改

// 元素數量
Console.WriteLine($"城市數量: {cities.Count}");

// 插入元素
cities.Insert(1, "桃園");  // 在索引 1 插入

// 移除元素
cities.Remove("台南");      // 移除指定元素
cities.RemoveAt(0);         // 移除索引 0 的元素

// 清空
cities.Clear();
```

### 🎯 常用方法

```csharp
List<int> numbers = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };

// Contains：檢查是否包含
bool hasThree = numbers.Contains(3);  // true

// IndexOf：找出索引
int index = numbers.IndexOf(5);  // 4

// Sort：排序
numbers.Sort();
Console.WriteLine(string.Join(", ", numbers));  // 1, 1, 2, 3, 4, 5, 6, 9

// Reverse：反轉
numbers.Reverse();
Console.WriteLine(string.Join(", ", numbers));  // 9, 6, 5, 4, 3, 2, 1, 1

// Find：找出第一個符合條件的元素
int firstEven = numbers.Find(n => n % 2 == 0);  // 6

// FindAll：找出所有符合條件的元素
List<int> evens = numbers.FindAll(n => n % 2 == 0);

// RemoveAll：移除所有符合條件的元素
numbers.RemoveAll(n => n < 5);

// ToArray：轉換為陣列
int[] array = numbers.ToArray();
```

### 🎯 實用範例

#### 學生管理系統
```csharp
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Score { get; set; }
}

List<Student> students = new List<Student>
{
    new Student { Name = "張三", Age = 20, Score = 85.5 },
    new Student { Name = "李四", Age = 21, Score = 92.0 },
    new Student { Name = "王五", Age = 19, Score = 78.5 }
};

// 新增學生
students.Add(new Student { Name = "趙六", Age = 22, Score = 88.0 });

// 尋找特定學生
Student found = students.Find(s => s.Name == "李四");
if (found != null)
{
    Console.WriteLine($"{found.Name} 的分數: {found.Score}");
}

// 找出所有及格的學生
List<Student> passed = students.FindAll(s => s.Score >= 60);

// 排序（按分數）
students.Sort((s1, s2) => s2.Score.CompareTo(s1.Score));

// 顯示所有學生
foreach (var student in students)
{
    Console.WriteLine($"{student.Name} ({student.Age}歲): {student.Score}分");
}
```

#### 待辦清單
```csharp
List<string> todoList = new List<string>();

// 新增任務
todoList.Add("寫報告");
todoList.Add("買菜");
todoList.Add("運動");

// 顯示清單
Console.WriteLine("待辦事項:");
for (int i = 0; i < todoList.Count; i++)
{
    Console.WriteLine($"{i + 1}. {todoList[i]}");
}

// 完成任務（移除）
todoList.RemoveAt(1);  // 完成「買菜」

// 新增緊急任務（插入最前面）
todoList.Insert(0, "緊急會議");
```

### 🎯 List vs Array

| 特性 | Array | List&lt;T&gt; |
|------|-------|---------|
| **大小** | 固定 | 動態 |
| **效能** | 稍快 | 稍慢 |
| **彈性** | 低 | 高 |
| **方法** | 基本 | 豐富 |
| **使用時機** | 固定數量 | 動態增減 |

---

## 5. Dictionary&lt;TKey, TValue&gt; 字典

### 📝 基本概念
`Dictionary` 儲存**鍵值對**（Key-Value Pair），透過鍵快速查找值。

### 📐 語法結構

```csharp
using System.Collections.Generic;

Dictionary<鍵型別, 值型別> 變數名稱 = new Dictionary<鍵型別, 值型別>();
```

### 💻 基本操作

```csharp
// 建立 Dictionary
Dictionary<string, int> scores = new Dictionary<string, int>();

// 新增鍵值對
scores.Add("張三", 85);
scores.Add("李四", 92);
scores.Add("王五", 78);

// 或使用索引器
scores["趙六"] = 88;

// 使用集合初始化器
Dictionary<string, int> scores2 = new Dictionary<string, int>
{
    { "張三", 85 },
    { "李四", 92 },
    { "王五", 78 },
    ["趙六"] = 88  // C# 6.0+
};

// 存取值
int score = scores["張三"];  // 85

// 修改值
scores["張三"] = 90;

// 元素數量
Console.WriteLine($"學生數: {scores.Count}");
```

### 🎯 安全存取

```csharp
Dictionary<string, int> scores = new Dictionary<string, int>
{
    { "張三", 85 },
    { "李四", 92 }
};

// ❌ 直接存取不存在的鍵會拋出例外
// int score = scores["王五"];  // KeyNotFoundException

// ✅ 方法 1：先檢查是否存在
if (scores.ContainsKey("王五"))
{
    Console.WriteLine($"王五: {scores["王五"]}");
}
else
{
    Console.WriteLine("找不到王五");
}

// ✅ 方法 2：使用 TryGetValue（推薦）
if (scores.TryGetValue("王五", out int score))
{
    Console.WriteLine($"王五: {score}");
}
else
{
    Console.WriteLine("找不到王五");
}
```

### 🎯 常用操作

```csharp
Dictionary<string, int> scores = new Dictionary<string, int>
{
    { "張三", 85 },
    { "李四", 92 },
    { "王五", 78 }
};

// 移除元素
scores.Remove("王五");

// 清空
// scores.Clear();

// 檢查鍵是否存在
bool hasKey = scores.ContainsKey("李四");  // true

// 檢查值是否存在
bool hasValue = scores.ContainsValue(92);  // true

// 取得所有鍵
foreach (string name in scores.Keys)
{
    Console.WriteLine(name);
}

// 取得所有值
foreach (int score in scores.Values)
{
    Console.WriteLine(score);
}

// 遍歷鍵值對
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

### 🎯 實用範例

#### 電話簿
```csharp
Dictionary<string, string> phonebook = new Dictionary<string, string>
{
    { "張三", "0912-345-678" },
    { "李四", "0923-456-789" },
    { "王五", "0934-567-890" }
};

// 查詢電話
string name = "李四";
if (phonebook.TryGetValue(name, out string phone))
{
    Console.WriteLine($"{name} 的電話: {phone}");
}

// 新增聯絡人
phonebook["趙六"] = "0945-678-901";

// 更新電話
phonebook["張三"] = "0911-111-111";

// 刪除聯絡人
phonebook.Remove("王五");
```

#### 單字計數
```csharp
string text = "apple banana apple orange banana apple";
string[] words = text.Split(' ');

Dictionary<string, int> wordCount = new Dictionary<string, int>();

foreach (string word in words)
{
    if (wordCount.ContainsKey(word))
    {
        wordCount[word]++;  // 增加計數
    }
    else
    {
        wordCount[word] = 1;  // 第一次出現
    }
}

// 顯示結果
foreach (var item in wordCount)
{
    Console.WriteLine($"{item.Key}: {item.Value} 次");
}
// apple: 3 次
// banana: 2 次
// orange: 1 次
```

#### 設定檔管理
```csharp
Dictionary<string, string> config = new Dictionary<string, string>
{
    { "ServerUrl", "http://localhost:8080" },
    { "Timeout", "30" },
    { "EnableLogging", "true" }
};

// 讀取設定
string serverUrl = config["ServerUrl"];
int timeout = int.Parse(config["Timeout"]);
bool enableLogging = bool.Parse(config["EnableLogging"]);

// 更新設定
config["Timeout"] = "60";

// 新增設定
config["MaxRetries"] = "3";
```

---

## 6. 其他常用集合

### 📝 HashSet&lt;T&gt; - 不重複集合

```csharp
using System.Collections.Generic;

// 自動去除重複元素
HashSet<int> numbers = new HashSet<int> { 1, 2, 3, 2, 1, 4 };
Console.WriteLine(string.Join(", ", numbers));  // 1, 2, 3, 4

// 新增（重複元素會失敗）
bool added = numbers.Add(5);   // true
bool failed = numbers.Add(3);  // false（已存在）

// 集合運算
HashSet<int> set1 = new HashSet<int> { 1, 2, 3 };
HashSet<int> set2 = new HashSet<int> { 3, 4, 5 };

// 聯集
set1.UnionWith(set2);  // { 1, 2, 3, 4, 5 }

// 交集
HashSet<int> set3 = new HashSet<int> { 1, 2, 3 };
set3.IntersectWith(set2);  // { 3 }

// 差集
HashSet<int> set4 = new HashSet<int> { 1, 2, 3 };
set4.ExceptWith(set2);  // { 1, 2 }
```

### 📝 Queue&lt;T&gt; - 佇列（先進先出）

```csharp
Queue<string> queue = new Queue<string>();

// 加入佇列
queue.Enqueue("第一個");
queue.Enqueue("第二個");
queue.Enqueue("第三個");

// 移除並返回第一個元素
string first = queue.Dequeue();  // "第一個"

// 查看第一個元素（不移除）
string peek = queue.Peek();  // "第二個"

// 元素數量
Console.WriteLine($"佇列長度: {queue.Count}");
```

### 📝 Stack&lt;T&gt; - 堆疊（後進先出）

```csharp
Stack<string> stack = new Stack<string>();

// 推入堆疊
stack.Push("第一個");
stack.Push("第二個");
stack.Push("第三個");

// 彈出最後一個
string last = stack.Pop();  // "第三個"

// 查看頂端元素（不移除）
string peek = stack.Peek();  // "第二個"

// 元素數量
Console.WriteLine($"堆疊大小: {stack.Count}");
```

---

## 7. 陣列常用方法

### 📝 Array 類別方法

```csharp
using System;

int[] numbers = { 5, 2, 8, 1, 9, 3 };

// Sort：排序
Array.Sort(numbers);
Console.WriteLine(string.Join(", ", numbers));  // 1, 2, 3, 5, 8, 9

// Reverse：反轉
Array.Reverse(numbers);
Console.WriteLine(string.Join(", ", numbers));  // 9, 8, 5, 3, 2, 1

// IndexOf：找出索引
int index = Array.IndexOf(numbers, 5);  // 2

// LastIndexOf：找出最後出現的索引
int[] nums = { 1, 2, 3, 2, 1 };
int lastIndex = Array.LastIndexOf(nums, 2);  // 3

// BinarySearch：二元搜尋（需先排序）
Array.Sort(numbers);
int position = Array.BinarySearch(numbers, 5);

// Copy：複製陣列
int[] copy = new int[numbers.Length];
Array.Copy(numbers, copy, numbers.Length);

// Resize：調整大小
Array.Resize(ref numbers, 10);  // 擴充到 10 個元素

// Clear：清除元素
Array.Clear(numbers, 0, numbers.Length);  // 全部設為 0

// Fill：填充（C# 11.0+）
// Array.Fill(numbers, 5);  // 全部填 5
```

### 🎯 實用範例

#### 陣列複製與合併
```csharp
int[] arr1 = { 1, 2, 3 };
int[] arr2 = { 4, 5, 6 };

// 合併陣列
int[] combined = new int[arr1.Length + arr2.Length];
Array.Copy(arr1, 0, combined, 0, arr1.Length);
Array.Copy(arr2, 0, combined, arr1.Length, arr2.Length);

Console.WriteLine(string.Join(", ", combined));  // 1, 2, 3, 4, 5, 6
```

#### 找出重複元素
```csharp
int[] numbers = { 1, 2, 3, 2, 4, 3, 5 };
HashSet<int> seen = new HashSet<int>();
List<int> duplicates = new List<int>();

foreach (int num in numbers)
{
    if (!seen.Add(num) && !duplicates.Contains(num))
    {
        duplicates.Add(num);
    }
}

Console.WriteLine($"重複元素: {string.Join(", ", duplicates)}");  // 2, 3
```

---

## 8. LINQ 基礎查詢

### 📝 基本概念
LINQ（Language Integrated Query）提供統一的查詢語法，讓資料處理更簡潔。

### 💻 常用 LINQ 方法

```csharp
using System.Linq;

int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Where：篩選
var evenNumbers = numbers.Where(n => n % 2 == 0).ToArray();
Console.WriteLine(string.Join(", ", evenNumbers));  // 2, 4, 6, 8, 10

// Select：投影（轉換）
var squares = numbers.Select(n => n * n).ToArray();
Console.WriteLine(string.Join(", ", squares));  // 1, 4, 9, 16, ...

// Sum：總和
int sum = numbers.Sum();  // 55

// Average：平均
double avg = numbers.Average();  // 5.5

// Max / Min：最大/最小值
int max = numbers.Max();  // 10
int min = numbers.Min();  // 1

// Count：計數
int count = numbers.Count(n => n > 5);  // 5

// Any：是否有任何元素符合
bool hasEven = numbers.Any(n => n % 2 == 0);  // true

// All：是否所有元素都符合
bool allPositive = numbers.All(n => n > 0);  // true

// First / Last：第一個/最後一個
int first = numbers.First();  // 1
int last = numbers.Last();    // 10

// FirstOrDefault：第一個或預設值
int firstGreaterThan100 = numbers.FirstOrDefault(n => n > 100);  // 0

// Take：取前 N 個
var firstThree = numbers.Take(3).ToArray();  // 1, 2, 3

// Skip：跳過前 N 個
var skipTwo = numbers.Skip(2).ToArray();  // 3, 4, 5, ...

// OrderBy / OrderByDescending：排序
var ascending = numbers.OrderBy(n => n).ToArray();
var descending = numbers.OrderByDescending(n => n).ToArray();

// Distinct：去除重複
int[] duplicates = { 1, 2, 2, 3, 3, 3 };
var unique = duplicates.Distinct().ToArray();  // 1, 2, 3
```

### 🎯 鏈式呼叫

```csharp
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// 找出大於 5 的偶數並排序
var result = numbers
    .Where(n => n > 5)           // 6, 7, 8, 9, 10
    .Where(n => n % 2 == 0)      // 6, 8, 10
    .OrderByDescending(n => n)   // 10, 8, 6
    .ToArray();

Console.WriteLine(string.Join(", ", result));  // 10, 8, 6
```

### 🎯 實用範例

#### 學生成績分析
```csharp
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double Score { get; set; }
}

List<Student> students = new List<Student>
{
    new Student { Name = "張三", Age = 20, Score = 85.5 },
    new Student { Name = "李四", Age = 21, Score = 92.0 },
    new Student { Name = "王五", Age = 19, Score = 78.5 },
    new Student { Name = "趙六", Age = 22, Score = 88.0 }
};

// 找出及格的學生
var passed = students.Where(s => s.Score >= 80).ToList();

// 按分數降序排列
var sorted = students.OrderByDescending(s => s.Score).ToList();

// 計算平均分
double average = students.Average(s => s.Score);

// 找出最高分
double maxScore = students.Max(s => s.Score);

// 取得前兩名
var topTwo = students
    .OrderByDescending(s => s.Score)
    .Take(2)
    .ToList();

// 取得所有名字
var names = students.Select(s => s.Name).ToArray();

// 分組（按年齡）
var grouped = students.GroupBy(s => s.Age);
foreach (var group in grouped)
{
    Console.WriteLine($"年齡 {group.Key}:");
    foreach (var student in group)
    {
        Console.WriteLine($"  {student.Name}");
    }
}
```

#### 資料統計
```csharp
int[] scores = { 85, 92, 78, 90, 88, 76, 95, 82 };

// 統計資訊
var stats = new
{
    Count = scores.Length,
    Sum = scores.Sum(),
    Average = scores.Average(),
    Max = scores.Max(),
    Min = scores.Min(),
    PassCount = scores.Count(s => s >= 60),
    ExcellentCount = scores.Count(s => s >= 90)
};

Console.WriteLine($"總人數: {stats.Count}");
Console.WriteLine($"總分: {stats.Sum}");
Console.WriteLine($"平均: {stats.Average:F2}");
Console.WriteLine($"最高: {stats.Max}");
Console.WriteLine($"最低: {stats.Min}");
Console.WriteLine($"及格: {stats.PassCount}");
Console.WriteLine($"優秀: {stats.ExcellentCount}");
```

---

## 9. 集合選擇指南

### 📊 集合比較表

| 集合類型 | 大小 | 順序 | 重複 | 查找速度 | 適用情境 |
|----------|------|------|------|----------|----------|
| **Array** | 固定 | ✅ | ✅ | O(n) | 固定大小資料 |
| **List&lt;T&gt;** | 動態 | ✅ | ✅ | O(n) | 一般用途列表 |
| **Dictionary&lt;K,V&gt;** | 動態 | ❌ | 鍵不可重複 | O(1) | 鍵值對查詢 |
| **HashSet&lt;T&gt;** | 動態 | ❌ | ❌ | O(1) | 不重複集合 |
| **Queue&lt;T&gt;** | 動態 | ✅ | ✅ | - | 先進先出 |
| **Stack&lt;T&gt;** | 動態 | ✅ | ✅ | - | 後進先出 |

### 🎯 選擇指南

```csharp
// 固定數量 → Array
int[] fixedNumbers = new int[10];

// 動態數量、需要順序 → List<T>
List<string> nameList = new List<string>();

// 需要快速查找（鍵值對） → Dictionary<K,V>
Dictionary<string, int> phonebook = new Dictionary<string, int>();

// 不需要重複元素 → HashSet<T>
HashSet<int> uniqueNumbers = new HashSet<int>();

// 先進先出 → Queue<T>
Queue<string> waitingList = new Queue<string>();

// 後進先出 → Stack<T>
Stack<string> history = new Stack<string>();
```

---

## 🎯 重點整理

### 陣列與集合速查

```csharp
// 陣列
int[] arr = { 1, 2, 3 };
int[,] matrix = { {1,2}, {3,4} };
int[][] jagged = { new int[] {1,2}, new int[] {3,4,5} };

// List
List<int> list = new List<int> { 1, 2, 3 };
list.Add(4);
list.Remove(2);

// Dictionary
Dictionary<string, int> dict = new Dictionary<string, int>();
dict["key"] = 100;
bool exists = dict.ContainsKey("key");

// LINQ
var result = list.Where(x => x > 2).OrderBy(x => x).ToList();
```

### 常見操作

| 操作 | Array | List&lt;T&gt; | Dictionary&lt;K,V&gt; |
|------|-------|----------|-------------------|
| **新增** | ❌ | `Add()` | `Add()` 或 `[key]` |
| **移除** | ❌ | `Remove()` | `Remove()` |
| **存取** | `[index]` | `[index]` | `[key]` |
| **長度** | `Length` | `Count` | `Count` |
| **清空** | ❌ | `Clear()` | `Clear()` |
| **排序** | `Array.Sort()` | `Sort()` | ❌ |

---

## 📝 練習題

### 練習 1：陣列操作
找出陣列中第二小的數字。

<details>
<summary>💡 參考答案</summary>

```csharp
int FindSecondSmallest(int[] numbers)
{
    if (numbers.Length < 2)
    {
        throw new ArgumentException("陣列至少要有 2 個元素");
    }
    
    int min = int.MaxValue;
    int secondMin = int.MaxValue;
    
    foreach (int num in numbers)
    {
        if (num < min)
        {
            secondMin = min;
            min = num;
        }
        else if (num < secondMin && num != min)
        {
            secondMin = num;
        }
    }
    
    return secondMin;
}

// 測試
int[] arr = { 5, 3, 8, 1, 9, 2 };
Console.WriteLine(FindSecondSmallest(arr));  // 2
```
</details>

### 練習 2：List 管理
建立一個購物車系統，可以新增、移除、顯示商品。

<details>
<summary>💡 參考答案</summary>

```csharp
class ShoppingCart
{
    private List<string> items = new List<string>();
    
    public void AddItem(string item)
    {
        items.Add(item);
        Console.WriteLine($"已加入: {item}");
    }
    
    public void RemoveItem(string item)
    {
        if (items.Remove(item))
        {
            Console.WriteLine($"已移除: {item}");
        }
        else
        {
            Console.WriteLine($"找不到: {item}");
        }
    }
    
    public void ShowCart()
    {
        Console.WriteLine($"\n購物車 ({items.Count} 件商品):");
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }
    
    public void Clear()
    {
        items.Clear();
        Console.WriteLine("購物車已清空");
    }
}

// 測試
ShoppingCart cart = new ShoppingCart();
cart.AddItem("蘋果");
cart.AddItem("香蕉");
cart.AddItem("橘子");
cart.ShowCart();
cart.RemoveItem("香蕉");
cart.ShowCart();
```
</details>

### 練習 3：Dictionary 應用
建立一個簡單的成績管理系統。

<details>
<summary>💡 參考答案</summary>

```csharp
class GradeManager
{
    private Dictionary<string, List<int>> studentGrades = 
        new Dictionary<string, List<int>>();
    
    public void AddGrade(string student, int grade)
    {
        if (!studentGrades.ContainsKey(student))
        {
            studentGrades[student] = new List<int>();
        }
        studentGrades[student].Add(grade);
        Console.WriteLine($"{student} 新增成績: {grade}");
    }
    
    public double GetAverage(string student)
    {
        if (studentGrades.TryGetValue(student, out List<int> grades))
        {
            return grades.Average();
        }
        return 0;
    }
    
    public void ShowReport(string student)
    {
        if (studentGrades.TryGetValue(student, out List<int> grades))
        {
            Console.WriteLine($"\n{student} 的成績:");
            Console.WriteLine($"所有成績: {string.Join(", ", grades)}");
            Console.WriteLine($"平均: {grades.Average():F2}");
            Console.WriteLine($"最高: {grades.Max()}");
            Console.WriteLine($"最低: {grades.Min()}");
        }
        else
        {
            Console.WriteLine($"找不到學生: {student}");
        }
    }
}

// 測試
GradeManager gm = new GradeManager();
gm.AddGrade("張三", 85);
gm.AddGrade("張三", 90);
gm.AddGrade("張三", 78);
gm.ShowReport("張三");
```
</details>

### 練習 4：LINQ 查詢
使用 LINQ 分析產品資料。

<details>
<summary>💡 參考答案</summary>

```csharp
class Product
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

List<Product> products = new List<Product>
{
    new Product { Name = "筆電", Category = "電子", Price = 30000, Stock = 5 },
    new Product { Name = "手機", Category = "電子", Price = 15000, Stock = 10 },
    new Product { Name = "書桌", Category = "傢俱", Price = 5000, Stock = 3 },
    new Product { Name = "椅子", Category = "傢俱", Price = 2000, Stock = 8 },
    new Product { Name = "平板", Category = "電子", Price = 12000, Stock = 0 }
};

// 找出有庫存的電子產品
var inStockElectronics = products
    .Where(p => p.Category == "電子" && p.Stock > 0)
    .OrderByDescending(p => p.Price)
    .ToList();

// 計算電子產品平均價格
var avgElectronicsPrice = products
    .Where(p => p.Category == "電子")
    .Average(p => p.Price);

// 按類別分組
var byCategory = products
    .GroupBy(p => p.Category);

foreach (var group in byCategory)
{
    Console.WriteLine($"\n{group.Key} 類:");
    foreach (var product in group)
    {
        Console.WriteLine($"  {product.Name}: ${product.Price}");
    }
}

// 找出缺貨產品
var outOfStock = products
    .Where(p => p.Stock == 0)
    .Select(p => p.Name)
    .ToList();

Console.WriteLine($"\n缺貨產品: {string.Join(", ", outOfStock)}");
```
</details>

### 練習 5：二維陣列應用
建立井字遊戲棋盤。

<details>
<summary>💡 參考答案</summary>

```csharp
class TicTacToe
{
    private char[,] board = new char[3, 3];
    
    public TicTacToe()
    {
        InitializeBoard();
    }
    
    private void InitializeBoard()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = '-';
            }
        }
    }
    
    public void DisplayBoard()
    {
        Console.WriteLine("\n  0 1 2");
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"{i} ");
            for (int j = 0; j < 3; j++)
            {
                Console.Write($"{board[i, j]} ");
            }
            Console.WriteLine();
        }
    }
    
    public bool MakeMove(int row, int col, char player)
    {
        if (row < 0 || row > 2 || col < 0 || col > 2)
        {
            Console.WriteLine("無效位置！");
            return false;
        }
        
        if (board[row, col] != '-')
        {
            Console.WriteLine("位置已被佔用！");
            return false;
        }
        
        board[row, col] = player;
        return true;
    }
    
    public bool CheckWin(char player)
    {
        // 檢查行
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] == player && 
                board[i, 1] == player && 
                board[i, 2] == player)
                return true;
        }
        
        // 檢查列
        for (int j = 0; j < 3; j++)
        {
            if (board[0, j] == player && 
                board[1, j] == player && 
                board[2, j] == player)
                return true;
        }
        
        // 檢查對角線
        if (board[0, 0] == player && 
            board[1, 1] == player && 
            board[2, 2] == player)
            return true;
            
        if (board[0, 2] == player && 
            board[1, 1] == player && 
            board[2, 0] == player)
            return true;
        
        return false;
    }
}

// 測試
TicTacToe game = new TicTacToe();
game.DisplayBoard();
game.MakeMove(0, 0, 'X');
game.MakeMove(1, 1, 'O');
game.MakeMove(0, 1, 'X');
game.DisplayBoard();
```
</details>

---

## 🚀 下一步

完成本課程後，您應該已經掌握：
✅ 陣列（一維、二維、鋸齒）
✅ List&lt;T&gt; 動態集合
✅ Dictionary&lt;K,V&gt; 鍵值對
✅ 其他集合類型
✅ LINQ 基礎查詢
✅ 集合選擇策略

**建議接下來學習：**
- LINQ 進階查詢
- 泛型深入學習
- 集合效能最佳化

---

## 📚 延伸閱讀
- [Microsoft C# 文件 - 陣列](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/arrays/)
- [Microsoft C# 文件 - 集合](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/concepts/collections)
- [Microsoft C# 文件 - LINQ](https://learn.microsoft.com/zh-tw/dotnet/csharp/programming-guide/concepts/linq/)

---

**📌 提示**：建議實際執行 [05_ArraysAndCollections.cs](05_ArraysAndCollections.cs) 並嘗試修改資料，觀察不同集合類型的行為差異！
