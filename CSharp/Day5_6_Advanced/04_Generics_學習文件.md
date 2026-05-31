# C# 泛型 (Generics) 學習文件

## 📚 目錄
1. [什麼是泛型](#什麼是泛型)
2. [為什麼需要泛型](#為什麼需要泛型)
3. [泛型方法](#泛型方法)
4. [泛型類別](#泛型類別)
5. [泛型約束](#泛型約束)
6. [泛型介面](#泛型介面)
7. [泛型集合](#泛型集合)
8. [協變與逆變](#協變與逆變)
9. [最佳實踐](#最佳實踐)
10. [常見應用場景](#常見應用場景)

---

## 什麼是泛型

### 定義
**泛型 (Generics)** 允許你定義**型別參數化**的類別、方法、介面和委派，在使用時才指定具體的型別。

### 核心概念
```csharp
// 沒有泛型：需要為每種型別寫一個方法
void SwapInt(ref int a, ref int b) { }
void SwapString(ref string a, ref string b) { }
void SwapDouble(ref double a, ref double b) { }

// 使用泛型：一個方法處理所有型別
void Swap<T>(ref T a, ref T b) 
{
    T temp = a;
    a = b;
    b = temp;
}
```

### 泛型的表示
- **`<T>`**：型別參數 (Type Parameter)
- **`T`**：慣例上使用 T，代表 Type
- 可以有多個型別參數：`<T1, T2, T3>`

---

## 為什麼需要泛型

### 問題 1：程式碼重複

**沒有泛型**：
```csharp
class IntStack
{
    private int[] items;
    public void Push(int item) { }
    public int Pop() { }
}

class StringStack
{
    private string[] items;
    public void Push(string item) { }
    public string Pop() { }
}

// 每種型別都要寫一個類別！
```

**使用泛型**：
```csharp
class Stack<T>
{
    private T[] items;
    public void Push(T item) { }
    public T Pop() { }
}

// 一個類別處理所有型別
Stack<int> intStack = new Stack<int>();
Stack<string> stringStack = new Stack<string>();
```

### 問題 2：型別安全

**使用 Object（不安全）**：
```csharp
class ArrayList
{
    public void Add(object item) { }
    public object Get(int index) { }
}

ArrayList list = new ArrayList();
list.Add(10);           // int → object (boxing)
list.Add("Hello");      // string → object
int value = (int)list.Get(0);  // 需要轉型，可能出錯
int wrong = (int)list.Get(1);  // ❌ 執行時期錯誤！
```

**使用泛型（安全）**：
```csharp
List<int> list = new List<int>();
list.Add(10);          // ✅ 只能加入 int
list.Add("Hello");     // ❌ 編譯錯誤！
int value = list[0];   // ✅ 不需要轉型
```

### 泛型的優勢

| 特性 | 沒有泛型 | 使用泛型 |
|------|---------|---------|
| 程式碼重用 | ❌ 每種型別寫一次 | ✅ 一次寫，多次使用 |
| 型別安全 | ❌ 執行時期錯誤 | ✅ 編譯時期檢查 |
| 效能 | ❌ Boxing/Unboxing | ✅ 無效能損失 |
| IntelliSense | ❌ object，無提示 | ✅ 完整提示 |

---

## 泛型方法

### 基本語法

```csharp
修飾詞 回傳型別 方法名稱<型別參數>(參數列表)
{
    // 方法主體
}
```

### 範例 1：Swap 方法

```csharp
static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}

// 使用
int a = 5, b = 10;
Console.WriteLine($"交換前: a = {a}, b = {b}");
Swap(ref a, ref b);
Console.WriteLine($"交換後: a = {a}, b = {b}");
// 輸出:
// 交換前: a = 5, b = 10
// 交換後: a = 10, b = 5

string x = "Hello", y = "World";
Console.WriteLine($"\n交換前: x = {x}, y = {y}");
Swap(ref x, ref y);
Console.WriteLine($"交換後: x = {x}, y = {y}");
// 輸出:
// 交換前: x = Hello, y = World
// 交換後: x = World, y = Hello
```

### 範例 2：顯示陣列

```csharp
static void PrintArray<T>(T[] array)
{
    Console.WriteLine($"[{string.Join(", ", array)}]");
}

// 使用
int[] numbers = { 1, 2, 3, 4, 5 };
PrintArray(numbers);  // [1, 2, 3, 4, 5]

string[] words = { "Hello", "World" };
PrintArray(words);    // [Hello, World]
```

### 型別推斷

```csharp
// 明確指定型別
Swap<int>(ref a, ref b);

// 型別推斷（編譯器自動推斷）
Swap(ref a, ref b);  // 推斷為 int

// 建議：能推斷就不明確指定
```

### 多個型別參數

```csharp
static void Display<T1, T2, T3>(T1 first, T2 second, T3 third)
{
    Console.WriteLine($"{first}, {second}, {third}");
}

// 使用
Display(1, "Hello", 3.14);
// 輸出: 1, Hello, 3.14
```

---

## 泛型類別

### 基本語法

```csharp
class ClassName<T>
{
    private T field;
    
    public void Method(T parameter)
    {
        // 使用 T
    }
}
```

### 範例 1：泛型堆疊

```csharp
class Stack<T>
{
    private T[] items;
    private int top;

    public Stack(int size)
    {
        items = new T[size];
        top = -1;
    }

    public void Push(T item)
    {
        if (top >= items.Length - 1)
        {
            Console.WriteLine("堆疊已滿!");
            return;
        }
        items[++top] = item;
        Console.WriteLine($"Push: {item}");
    }

    public T Pop()
    {
        if (top < 0)
        {
            throw new InvalidOperationException("堆疊是空的!");
        }
        return items[top--];
    }

    public T Peek()
    {
        if (top < 0)
        {
            throw new InvalidOperationException("堆疊是空的!");
        }
        return items[top];
    }

    public bool IsEmpty()
    {
        return top < 0;
    }
}
```

**使用範例**：
```csharp
// 整數堆疊
Stack<int> intStack = new Stack<int>(5);
intStack.Push(1);
intStack.Push(2);
intStack.Push(3);
Console.WriteLine($"Pop: {intStack.Pop()}");   // Pop: 3
Console.WriteLine($"Peek: {intStack.Peek()}"); // Peek: 2
Console.WriteLine($"Pop: {intStack.Pop()}");   // Pop: 2

// 字串堆疊
Stack<string> stringStack = new Stack<string>(3);
stringStack.Push("First");
stringStack.Push("Second");
stringStack.Push("Third");
Console.WriteLine($"Pop: {stringStack.Pop()}");   // Pop: Third
Console.WriteLine($"Peek: {stringStack.Peek()}"); // Peek: Second
```

### 範例 2：泛型配對 (Pair)

```csharp
class Pair<TFirst, TSecond>
{
    public TFirst First { get; set; }
    public TSecond Second { get; set; }

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public void Display()
    {
        Console.WriteLine($"Pair: ({First}, {Second})");
    }
}
```

**使用範例**：
```csharp
Pair<int, string> pair1 = new Pair<int, string>(1, "One");
pair1.Display();  // Pair: (1, One)

Pair<string, double> pair2 = new Pair<string, double>("Pi", 3.14159);
pair2.Display();  // Pair: (Pi, 3.14159)

// 不同型別的組合
Pair<DateTime, bool> pair3 = new Pair<DateTime, bool>(DateTime.Now, true);
```

### 泛型類別的命名慣例

```csharp
✅ 單一型別參數
class Stack<T> { }
class List<T> { }

✅ 多個型別參數（有意義的名稱）
class Dictionary<TKey, TValue> { }
class Pair<TFirst, TSecond> { }

✅ 描述性名稱
class Repository<TEntity> { }
class Converter<TInput, TOutput> { }

❌ 不清楚的名稱
class MyClass<A, B, C> { }
```

---

## 泛型約束

### 什麼是泛型約束？

泛型約束限制型別參數必須符合特定條件，讓你可以在泛型程式碼中使用更多功能。

### 約束類型

| 約束 | 語法 | 說明 |
|------|------|------|
| 類別約束 | `where T : ClassName` | T 必須是指定類別或其子類別 |
| 介面約束 | `where T : IInterfaceName` | T 必須實作指定介面 |
| 基礎類別約束 | `where T : class` | T 必須是參考型別 |
| 實值型別約束 | `where T : struct` | T 必須是實值型別 |
| 建構子約束 | `where T : new()` | T 必須有無參數建構子 |
| 多重約束 | `where T : class, IInterface, new()` | 組合多個約束 |

### 範例 1：介面約束

```csharp
// 定義介面
interface IEntity
{
    int Id { get; set; }
}

// Product 實作 IEntity
class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
}

// 泛型倉儲類別（使用約束）
class Repository<T> where T : IEntity
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
        Console.WriteLine($"已新增: ID={item.Id}");  // 可以存取 Id！
    }

    public T FindById(int id)
    {
        foreach (T item in items)
        {
            if (item.Id == id)  // 可以使用 Id 屬性
                return item;
        }
        return default(T);
    }

    public List<T> GetAll()
    {
        return new List<T>(items);
    }
}
```

**使用範例**：
```csharp
Repository<Product> productRepo = new Repository<Product>();
productRepo.Add(new Product { Id = 1, Name = "Laptop" });
productRepo.Add(new Product { Id = 2, Name = "Mouse" });

Product found = productRepo.FindById(1);
Console.WriteLine($"找到: ID={found.Id}, Name={found.Name}");
// 輸出:
// 已新增: ID=1
// 已新增: ID=2
// 找到: ID=1, Name=Laptop
```

### 範例 2：建構子約束

```csharp
class Factory<T> where T : new()
{
    public T CreateInstance()
    {
        return new T();  // 可以使用 new T()
    }
}

class Person
{
    public string Name { get; set; }
    public Person() { }  // 必須有無參數建構子
}

// 使用
Factory<Person> factory = new Factory<Person>();
Person person = factory.CreateInstance();
person.Name = "Alice";
```

### 範例 3：類別約束

```csharp
class Animal
{
    public string Name { get; set; }
    public void MakeSound()
    {
        Console.WriteLine("Some sound");
    }
}

class Dog : Animal { }
class Cat : Animal { }

class AnimalShelter<T> where T : Animal
{
    private List<T> animals = new List<T>();

    public void Add(T animal)
    {
        animals.Add(animal);
        animal.MakeSound();  // 可以呼叫 Animal 的方法
    }
}

// 使用
AnimalShelter<Dog> dogShelter = new AnimalShelter<Dog>();
dogShelter.Add(new Dog { Name = "Buddy" });
```

### 範例 4：多重約束

```csharp
interface IComparable { }
interface ICloneable { }

class DataProcessor<T> 
    where T : class, IComparable, ICloneable, new()
{
    // T 必須是:
    // 1. 參考型別 (class)
    // 2. 實作 IComparable
    // 3. 實作 ICloneable
    // 4. 有無參數建構子 (new())
}
```

### 約束的順序規則

```csharp
✅ 正確順序
where T : class, IInterface, new()

❌ 錯誤順序
where T : new(), IInterface, class  // new() 必須在最後
where T : IInterface, class         // class 必須在最前
```

---

## 泛型介面

### 定義泛型介面

```csharp
interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Update(T item);
    void Delete(int id);
}
```

### 實作泛型介面

```csharp
class ProductRepository : IRepository<Product>
{
    private List<Product> products = new List<Product>();

    public void Add(Product item)
    {
        products.Add(item);
    }

    public Product GetById(int id)
    {
        return products.Find(p => p.Id == id);
    }

    public IEnumerable<Product> GetAll()
    {
        return products;
    }

    public void Update(Product item)
    {
        var existing = GetById(item.Id);
        if (existing != null)
        {
            // 更新邏輯
        }
    }

    public void Delete(int id)
    {
        products.RemoveAll(p => p.Id == id);
    }
}
```

### 常見的泛型介面

```csharp
// IEnumerable<T> - 可列舉
IEnumerable<int> numbers = new List<int> { 1, 2, 3 };

// ICollection<T> - 集合
ICollection<string> collection = new List<string>();

// IList<T> - 列表
IList<double> list = new List<double>();

// IDictionary<TKey, TValue> - 字典
IDictionary<string, int> dict = new Dictionary<string, int>();

// IComparer<T> - 比較器
IComparer<Person> comparer = Comparer<Person>.Default;
```

---

## 泛型集合

### List<T> - 動態陣列

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
numbers.Add(6);
numbers.Remove(3);
int first = numbers[0];

Console.WriteLine(string.Join(", ", numbers));
// 輸出: 1, 2, 4, 5, 6
```

### Dictionary<TKey, TValue> - 鍵值對

```csharp
Dictionary<string, int> ages = new Dictionary<string, int>
{
    { "Alice", 25 },
    { "Bob", 30 },
    { "Charlie", 35 }
};

ages["David"] = 40;  // 新增
int aliceAge = ages["Alice"];  // 取得

Console.WriteLine("Dictionary<string, int>:");
foreach (var kvp in ages)
{
    Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
}
// 輸出:
// Alice: 25
// Bob: 30
// Charlie: 35
// David: 40
```

### Queue<T> - 佇列 (FIFO)

```csharp
Queue<string> queue = new Queue<string>();
queue.Enqueue("First");
queue.Enqueue("Second");
queue.Enqueue("Third");

string first = queue.Dequeue();  // "First"
string peek = queue.Peek();      // "Second"
```

### Stack<T> - 堆疊 (LIFO)

```csharp
Stack<int> stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);

int top = stack.Pop();   // 3
int peek = stack.Peek(); // 2
```

### HashSet<T> - 無序唯一集合

```csharp
HashSet<int> set = new HashSet<int> { 1, 2, 3, 3, 4 };
// set 只包含: 1, 2, 3, 4 (自動去除重複)

set.Add(5);
bool has3 = set.Contains(3);  // true
```

### 泛型集合比較

| 集合類型 | 特性 | 使用時機 |
|---------|------|---------|
| `List<T>` | 動態陣列，有索引 | 需要順序存取、索引 |
| `Dictionary<K,V>` | 鍵值對，快速查找 | 需要透過鍵快速查找值 |
| `Queue<T>` | FIFO（先進先出） | 任務佇列、訊息處理 |
| `Stack<T>` | LIFO（後進先出） | 遞迴、還原操作 |
| `HashSet<T>` | 唯一值、快速查找 | 去除重複、集合運算 |
| `LinkedList<T>` | 雙向鏈結串列 | 頻繁插入/刪除 |

---

## 協變與逆變

### 協變 (Covariance) - out

**協變**：允許使用**更具體**的型別。

```csharp
// 字串是物件的子類別
IEnumerable<string> strings = new List<string> { "A", "B", "C" };
IEnumerable<object> objects = strings;  // ✅ 協變，允許轉換

foreach (var obj in objects)
{
    Console.WriteLine(obj);
}
// 輸出:
// A
// B
// C
```

**為什麼可以？**
```csharp
// IEnumerable<T> 定義為協變
public interface IEnumerable<out T>
{
    IEnumerator<T> GetEnumerator();
}
```

**out 關鍵字**：
- 型別參數只能作為**輸出**（回傳值）
- 不能作為**輸入**（參數）

### 逆變 (Contravariance) - in

**逆變**：允許使用**更一般**的型別。

```csharp
// Action<T> 是逆變的
Action<object> actObject = obj => Console.WriteLine(obj);
Action<string> actString = actObject;  // ✅ 逆變，允許轉換

actString("Hello");  // 可以正常執行
```

**為什麼可以？**
```csharp
// Action<T> 定義為逆變
public delegate void Action<in T>(T obj);
```

**in 關鍵字**：
- 型別參數只能作為**輸入**（參數）
- 不能作為**輸出**（回傳值）

### 協變與逆變的比較

| 特性 | 協變 (out) | 逆變 (in) |
|------|-----------|----------|
| 關鍵字 | `out` | `in` |
| 型別方向 | 具體 → 一般 | 一般 → 具體 |
| 使用限制 | 只能作為輸出 | 只能作為輸入 |
| 範例介面 | `IEnumerable<out T>` | `IComparer<in T>` |
| 使用場景 | 集合、查詢 | 比較器、委派 |

### 實際範例

```csharp
// 協變範例
IEnumerable<string> strings = new List<string> { "A", "B" };
IEnumerable<object> objects = strings;  // ✅

// 逆變範例
IComparer<object> objectComparer = Comparer<object>.Default;
IComparer<string> stringComparer = objectComparer;  // ✅
```

---

## 最佳實踐

### 1. 使用有意義的型別參數名稱

✅ **好的命名**：
```csharp
class Dictionary<TKey, TValue> { }
class Repository<TEntity> { }
class Converter<TInput, TOutput> { }
```

❌ **不好的命名**：
```csharp
class MyClass<A, B, C> { }
class Data<X, Y> { }
```

### 2. 適當使用約束

```csharp
// ✅ 使用約束，獲得更多功能
class Sorter<T> where T : IComparable<T>
{
    public void Sort(List<T> items)
    {
        items.Sort();  // 可以使用 Sort
    }
}

// ❌ 沒有約束，功能受限
class Sorter<T>
{
    public void Sort(List<T> items)
    {
        // 無法使用 Sort，因為不確定 T 是否可比較
    }
}
```

### 3. 優先使用泛型集合

```csharp
// ✅ 使用泛型集合
List<int> numbers = new List<int>();
Dictionary<string, Person> people = new Dictionary<string, Person>();

// ❌ 使用非泛型集合
ArrayList list = new ArrayList();  // 已過時
Hashtable table = new Hashtable();  // 已過時
```

### 4. 使用 default(T) 取得預設值

```csharp
public T GetValueOrDefault<T>(bool hasValue, T value)
{
    return hasValue ? value : default(T);
}

// C# 7.1+ 可簡化為
public T GetValueOrDefault<T>(bool hasValue, T value)
{
    return hasValue ? value : default;
}
```

### 5. 考慮使用泛型方法而非泛型類別

```csharp
// ✅ 泛型方法（更靈活）
class Utility
{
    public static void Swap<T>(ref T a, ref T b) { }
    public static T Max<T>(T a, T b) where T : IComparable<T> { }
}

// 使用時不需要指定類別的型別
Utility.Swap(ref x, ref y);

// ❌ 泛型類別（使用時必須指定型別）
class Utility<T>
{
    public void Swap(ref T a, ref T b) { }
}

// 使用時需要建立實例
var util = new Utility<int>();
util.Swap(ref x, ref y);
```

### 6. 避免過度使用泛型

❌ **過度泛型化**：
```csharp
class DataProcessor<T1, T2, T3, T4, T5> 
{
    // 太多型別參數，難以理解和使用
}
```

✅ **適度使用**：
```csharp
class DataProcessor<TInput, TOutput>
{
    // 清晰、易懂
}
```

---

## 常見應用場景

### 1. 資料結構

```csharp
// 泛型鏈結串列節點
class Node<T>
{
    public T Data { get; set; }
    public Node<T> Next { get; set; }
}

// 泛型二元樹節點
class TreeNode<T>
{
    public T Value { get; set; }
    public TreeNode<T> Left { get; set; }
    public TreeNode<T> Right { get; set; }
}
```

### 2. 倉儲模式 (Repository Pattern)

```csharp
interface IRepository<T> where T : IEntity
{
    void Add(T entity);
    T GetById(int id);
    IEnumerable<T> GetAll();
    void Update(T entity);
    void Delete(int id);
}

class GenericRepository<T> : IRepository<T> where T : IEntity
{
    private List<T> entities = new List<T>();

    public void Add(T entity) => entities.Add(entity);
    public T GetById(int id) => entities.Find(e => e.Id == id);
    public IEnumerable<T> GetAll() => entities;
    public void Update(T entity) { /* 實作 */ }
    public void Delete(int id) => entities.RemoveAll(e => e.Id == id);
}
```

### 3. 工廠模式 (Factory Pattern)

```csharp
class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }

    public T Create(Action<T> initializer)
    {
        T instance = new T();
        initializer(instance);
        return instance;
    }
}

// 使用
var personFactory = new Factory<Person>();
var person = personFactory.Create(p => 
{
    p.Name = "Alice";
    p.Age = 25;
});
```

### 4. 快取系統

```csharp
class Cache<TKey, TValue>
{
    private Dictionary<TKey, TValue> cache = new Dictionary<TKey, TValue>();

    public void Add(TKey key, TValue value)
    {
        cache[key] = value;
    }

    public TValue Get(TKey key)
    {
        return cache.TryGetValue(key, out TValue value) ? value : default;
    }

    public bool TryGet(TKey key, out TValue value)
    {
        return cache.TryGetValue(key, out value);
    }

    public void Remove(TKey key)
    {
        cache.Remove(key);
    }
}
```

### 5. 結果包裝器 (Result Wrapper)

```csharp
class Result<T>
{
    public bool Success { get; set; }
    public T Data { get; set; }
    public string ErrorMessage { get; set; }

    public static Result<T> Ok(T data)
    {
        return new Result<T> { Success = true, Data = data };
    }

    public static Result<T> Fail(string error)
    {
        return new Result<T> { Success = false, ErrorMessage = error };
    }
}

// 使用
Result<User> GetUser(int id)
{
    var user = database.Find(id);
    if (user != null)
        return Result<User>.Ok(user);
    else
        return Result<User>.Fail("使用者不存在");
}
```

### 6. 轉換器 (Converter)

```csharp
class Converter<TInput, TOutput>
{
    private Func<TInput, TOutput> convertFunc;

    public Converter(Func<TInput, TOutput> convertFunc)
    {
        this.convertFunc = convertFunc;
    }

    public TOutput Convert(TInput input)
    {
        return convertFunc(input);
    }

    public List<TOutput> ConvertAll(List<TInput> inputs)
    {
        return inputs.Select(convertFunc).ToList();
    }
}

// 使用
var stringToIntConverter = new Converter<string, int>(s => int.Parse(s));
int number = stringToIntConverter.Convert("123");

List<string> strings = new List<string> { "1", "2", "3" };
List<int> numbers = stringToIntConverter.ConvertAll(strings);
```

---

## 💡 重點整理

### 泛型的核心概念

1. **型別參數化**：在定義時使用 `<T>`，使用時才指定具體型別
2. **型別安全**：編譯時期檢查，避免執行時期錯誤
3. **程式碼重用**：一次寫，多次使用
4. **效能提升**：避免 Boxing/Unboxing

### 泛型的種類

- **泛型方法**：`void Method<T>(T parameter)`
- **泛型類別**：`class MyClass<T>`
- **泛型介面**：`interface IRepository<T>`
- **泛型委派**：`delegate T Func<T>()`

### 泛型約束

```csharp
where T : class              // 參考型別
where T : struct             // 實值型別
where T : new()              // 有無參數建構子
where T : BaseClass          // 繼承自指定類別
where T : IInterface         // 實作指定介面
where T : U                  // T 繼承自 U
```

### 常用泛型集合

- `List<T>` - 動態陣列
- `Dictionary<TKey, TValue>` - 鍵值對
- `Queue<T>` - FIFO 佇列
- `Stack<T>` - LIFO 堆疊
- `HashSet<T>` - 唯一集合

---

## 📝 練習題

### 基礎題

1. **泛型 Min/Max 方法**
   ```csharp
   // 實作一個泛型方法，找出兩個值中的最小值
   static T Min<T>(T a, T b) where T : IComparable<T>
   {
       // 你的實作
   }
   ```

2. **泛型陣列工具**
   ```csharp
   // 實作一個泛型方法，反轉陣列
   static void Reverse<T>(T[] array)
   {
       // 你的實作
   }
   ```

### 進階題

3. **泛型佇列**
   ```csharp
   // 實作一個泛型佇列類別
   class Queue<T>
   {
       // 屬性: items, front, rear
       // 方法: Enqueue, Dequeue, Peek, IsEmpty
   }
   ```

4. **泛型鏈結串列**
   ```csharp
   // 實作一個泛型鏈結串列
   class LinkedList<T>
   {
       class Node<T>
       {
           public T Data { get; set; }
           public Node<T> Next { get; set; }
       }
       
       // 方法: Add, Remove, Find, Count
   }
   ```

### 挑戰題

5. **泛型快取系統**
   ```csharp
   // 實作一個具有過期時間的泛型快取
   class Cache<TKey, TValue>
   {
       // 支援: Add, Get, Remove, 自動清除過期項目
   }
   ```

6. **泛型表達式計算器**
   ```csharp
   // 實作一個泛型計算器，支援基本運算
   class Calculator<T> where T : struct
   {
       public T Add(T a, T b);
       public T Subtract(T a, T b);
       public T Multiply(T a, T b);
       public T Divide(T a, T b);
   }
   ```

7. **泛型二元搜尋樹**
   ```csharp
   // 實作一個泛型二元搜尋樹
   class BinarySearchTree<T> where T : IComparable<T>
   {
       class Node
       {
           public T Value { get; set; }
           public Node Left { get; set; }
           public Node Right { get; set; }
       }
       
       // 方法: Insert, Search, Delete, InOrder, PreOrder, PostOrder
   }
   ```

---

## 🎯 實戰範例：完整的泛型倉儲系統

```csharp
// 實體介面
interface IEntity
{
    int Id { get; set; }
}

// 倉儲介面
interface IRepository<T> where T : IEntity
{
    void Add(T entity);
    T GetById(int id);
    IEnumerable<T> GetAll();
    IEnumerable<T> Find(Func<T, bool> predicate);
    void Update(T entity);
    void Delete(int id);
    int Count();
}

// 泛型倉儲實作
class Repository<T> : IRepository<T> where T : IEntity
{
    private List<T> entities = new List<T>();
    private int nextId = 1;

    public void Add(T entity)
    {
        if (entity.Id == 0)
            entity.Id = nextId++;
        entities.Add(entity);
    }

    public T GetById(int id)
    {
        return entities.FirstOrDefault(e => e.Id == id);
    }

    public IEnumerable<T> GetAll()
    {
        return new List<T>(entities);
    }

    public IEnumerable<T> Find(Func<T, bool> predicate)
    {
        return entities.Where(predicate);
    }

    public void Update(T entity)
    {
        var existing = GetById(entity.Id);
        if (existing != null)
        {
            int index = entities.IndexOf(existing);
            entities[index] = entity;
        }
    }

    public void Delete(int id)
    {
        entities.RemoveAll(e => e.Id == id);
    }

    public int Count()
    {
        return entities.Count;
    }
}

// 實體類別
class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

class Customer : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

// 使用範例
class Program
{
    static void Main()
    {
        // 產品倉儲
        IRepository<Product> productRepo = new Repository<Product>();
        productRepo.Add(new Product { Name = "Laptop", Price = 30000 });
        productRepo.Add(new Product { Name = "Mouse", Price = 500 });

        var allProducts = productRepo.GetAll();
        var expensiveProducts = productRepo.Find(p => p.Price > 1000);

        // 客戶倉儲
        IRepository<Customer> customerRepo = new Repository<Customer>();
        customerRepo.Add(new Customer { Name = "Alice", Email = "alice@example.com" });
        customerRepo.Add(new Customer { Name = "Bob", Email = "bob@example.com" });

        var customer = customerRepo.GetById(1);
        customerRepo.Update(new Customer { Id = 1, Name = "Alice Chen", Email = "alice.chen@example.com" });
    }
}
```

---

## 📚 延伸學習

- **協變與逆變的深入探討**
- **泛型與反射 (Reflection)**
- **泛型的效能考量**
- **泛型與 LINQ**
- **自訂泛型集合**
- **泛型與設計模式**
- **C# 泛型的 CLR 實作**
