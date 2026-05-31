# Day 3：部署與實戰專案 - 學習文件

## 📚 課程概述
本文件將引導您學習如何部署 ASP.NET Core 應用程式，並通過實戰專案鞏固所學知識。您將學會部署到 IIS 和 Docker，並進行效能與安全性優化。

---

## 📖 目錄
1. [部署 ASP.NET Core 應用程式](#1-部署-aspnet-core-應用程式)
2. [效能與安全性優化](#2-效能與安全性優化)
3. [綜合實戰專案](#3-綜合實戰專案)
4. [重點整理](#-重點整理)
5. [練習題](#-練習題)

---

## 1. 部署 ASP.NET Core 應用程式

### 📝 說明
部署是將應用程式從開發環境移至生產環境的過程。ASP.NET Core 支援多種部署方式，包括 IIS 和 Docker。

### 💻 部署到 IIS

#### 1.1 配置 IIS
- **安裝 IIS**：
  - 在 Windows 上啟用 IIS 功能。
  - 安裝 ASP.NET Core Hosting Bundle。

- **配置應用程式池**：
  - 設定 .NET CLR 版本為「無受控代碼」。

#### 1.2 發佈專案

```bash
dotnet publish -c Release -o ./publish
```

- **將專案複製到 IIS 網站目錄**。
- **在 IIS 中新增網站**，指向發佈目錄。

#### 1.3 測試部署
- 確保應用程式可以通過瀏覽器訪問。
- 檢查 IIS 日誌以排除錯誤。

### 💻 部署到 Docker

#### 1.1 建立 Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

#### 1.2 建立 Docker 映像檔

```bash
docker build -t myapp:latest .
```

#### 1.3 啟動容器

```bash
docker run -d -p 8080:80 myapp:latest
```

- **測試應用程式**：通過 `http://localhost:8080` 訪問。

---

## 2. 效能與安全性優化

### 📝 說明
效能與安全性是生產環境中應用程式的關鍵考量。

### 💻 效能優化

#### 2.1 使用 Response Caching

```csharp
app.UseResponseCaching();

[ResponseCache(Duration = 60)]
public IActionResult Get()
{
    return Ok("Cached Response");
}
```

#### 2.2 啟用壓縮（Compression）

```csharp
app.UseResponseCompression();

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});
```

### 💻 安全性優化

#### 2.1 使用 HTTPS

- **強制 HTTPS**：
  ```csharp
  app.UseHttpsRedirection();
  ```

#### 2.2 配置 Content Security Policy（CSP）

```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
    await next();
});
```

---

## 3. 綜合實戰專案

### 📝 專案需求
**線上課程管理系統**：
1. **課程管理**
   - 新增、修改、刪除課程
   - 查詢課程列表

2. **學生管理**
   - 註冊、登入
   - 查詢個人課程

3. **選課功能**
   - 學生選課
   - 查詢課程選修人數

4. **報表功能**
   - 匯出課程報表（CSV 或 Excel）

### 💻 技術要求
- 使用 ASP.NET Core 建立 RESTful API。
- 整合 EF Core 與資料庫。
- 使用 JWT 實作身分驗證。
- 部署到 Docker 或 IIS。

### 💻 專案實作步驟

#### 3.1 建立 API
- **課程管理 API**：
  ```csharp
  [HttpPost]
  public IActionResult AddCourse([FromBody] Course course)
  {
      // 新增課程邏輯
      return Ok();
  }
  ```

#### 3.2 整合資料庫
- 使用 EF Core 配置 DbContext 和實體。

#### 3.3 實作身分驗證
- 使用 JWT 實現登入與授權。

#### 3.4 部署應用程式
- 將應用程式部署到 Docker 或 IIS。

---

## 📋 重點整理

### ✅ 核心概念
1. **部署到 IIS**：配置應用程式池，發佈專案並測試。
2. **部署到 Docker**：建立 Dockerfile，生成映像檔並啟動容器。
3. **效能優化**：使用 Response Caching 和壓縮提升效能。
4. **安全性優化**：強制 HTTPS，配置 CSP。

### ❌ 常見錯誤
- 忘記安裝 ASP.NET Core Hosting Bundle。
- Dockerfile 配置錯誤，導致映像檔無法生成。
- 忽略 HTTPS，導致安全性問題。

---

## 🎯 練習題

### 📝 練習 1：部署到 IIS
將 Day 1 的 RESTful API 部署到 IIS，並測試其功能。

### 📝 練習 2：部署到 Docker
為 Day 2 的資料庫整合 API 建立 Dockerfile，並啟動容器。

### 📝 練習 3：效能與安全性優化
為 Day 2 的 API 添加 Response Caching 和 HTTPS 支持。

---

## 📚 延伸學習

### 推薦資源
- [ASP.NET Core 部署指南](https://docs.microsoft.com/aspnet/core/host-and-deploy/)
- [Docker 官方文件](https://docs.docker.com/)

### 下一步學習方向
1. **雲端部署**：學習使用 Azure 或 AWS 部署應用程式。
2. **微服務架構**：將應用程式拆分為多個微服務。
3. **CI/CD**：使用 GitHub Actions 或 Azure DevOps 自動化部署流程。

---

**🎓 完成本文件的學習後，您應該能夠：**
- ✅ 將 ASP.NET Core 應用程式部署到 IIS 和 Docker。
- ✅ 使用 Response Caching 和壓縮提升效能。
- ✅ 配置 HTTPS 和 CSP 提升安全性。
- ✅ 實作一個完整的線上課程管理系統。

繼續加油！💪