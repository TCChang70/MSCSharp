# ProductsController 程式碼詳細解釋

以下是這段 ASP.NET Core Web API 控制器代碼的完整說明：

## 📦 命名空間引用

```csharp
using Microsoft.AspNetCore.Mvc;
```

**說明：**
- 引入 ASP.NET Core MVC 框架的核心命名空間
- 提供建立 Web API 所需的基礎類別和特性（Attributes）
- 包含 `ControllerBase`、`ApiController`、`Route` 等重要元件

---

## 🏷️ [ApiController] 特性

```csharp
[ApiController]
```

**功能：** 這是一個特性標記，啟用 API 專屬的行為增強

**自動提供的功能：**

1. **自動模型驗證**
   - 自動檢查請求資料的有效性
   - 如果驗證失敗，自動返回 `400 Bad Request` 回應

2. **自動推斷參數來源**
   - `[FromBody]` - 複雜型別自動從請求主體讀取
   - `[FromRoute]` - 參數自動從路由讀取
   - `[FromQuery]` - 簡單型別自動從查詢字串讀取

3. **強制要求路由屬性**
   - 必須使用 `[Route]` 定義路由

4. **改善錯誤回應格式**
   - 返回標準化的 `ProblemDetails` 格式

---

## 🛣️ [Route("api/[controller]")] 特性

```csharp
[Route("api/[controller]")]
```

**功能：** 定義控制器的基礎路由模板

**路由解析：**
- `api` - 固定前綴，表示這是 API 端點
- `[controller]` - **佔位符**，會自動替換為控制器名稱（去掉 "Controller" 後綴）
- 對於 `ProductsController`，實際路由為：**`api/products`**

**範例：**
```
控制器名稱: ProductsController
最終路由: https://yourdomain.com/api/products
```

---

## 🎯 public class ProductsController : ControllerBase

```csharp
public class ProductsController : ControllerBase
```

**組成部分：**

### 1. **public** 
   - 公開存取修飾詞，允許外部訪問

### 2. **class ProductsController**
   - 定義名為 `ProductsController` 的類別
   - 按照慣例，控制器類別名稱應以 "Controller" 結尾

### 3. **`: ControllerBase`** (繼承)
   - 繼承自 `ControllerBase` 基礎類別
   - **專為 Web API 設計**（不包含 View 視圖支援）

**ControllerBase vs Controller：**

| 特性 | ControllerBase | Controller |
|------|----------------|------------|
| 用途 | **Web API** | MVC（含視圖） |
| View 支援 | ❌ | ✅ |
| 大小 | 輕量 | 較重 |
| 推薦場景 | RESTful API | 傳統 MVC 應用 |

---

## 🔧 完整範例

```csharp name=ProductsController.cs
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // GET: api/products
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        return Ok(new { message = "取得所有產品" });
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        return Ok(new { id, name = "產品名稱" });
    }

    // POST: api/products
    [HttpPost]
    public IActionResult CreateProduct([FromBody] Product product)
    {
        // 因為有 [ApiController]，會自動驗證 model
        return CreatedAtAction(nameof(GetProduct), new { id = 1 }, product);
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

---

## 📊 路由對應表

| HTTP 方法 | 路由 | 說明 |
|-----------|------|------|
| GET | `/api/products` | 取得所有產品 |
| GET | `/api/products/5` | 取得 ID=5 的產品 |
| POST | `/api/products` | 建立新產品 |
| PUT | `/api/products/5` | 更新 ID=5 的產品 |
| DELETE | `/api/products/5` | 刪除 ID=5 的產品 |

---

## 💡 關鍵重點總結

1. ✅ **[ApiController]** 提供 API 開發的自動化功能
2. ✅ **[Route]** 使用 `[controller]` 令牌自動生成路由
3. ✅ **ControllerBase** 是 Web API 的最佳選擇（不含視圖負擔）
4. ✅ 遵循 RESTful API 設計慣例

這個結構是建立 ASP.NET Core Web API 的標準模板！