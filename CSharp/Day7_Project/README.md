# Day 7 綜合實戰專案：學生管理系統

## 📋 專案說明

這是一個完整的控制台應用程式，整合了前六天所學的所有 C# 基礎語法。

## 🎯 功能清單

### 1. 新增學生
- 輸入學號、姓名、年齡、科系、分數
- 驗證學號唯一性
- 驗證分數範圍 (0-100)
- 自動儲存至檔案

### 2. 查詢學生
- 依學號查詢
- 依姓名查詢（支援模糊搜尋）
- 依科系查詢

### 3. 顯示所有學生
- 格式化顯示所有學生資料
- 顯示總人數

### 4. 修改學生資料
- 依學號搜尋
- 可選擇性修改欄位
- 自動驗證並儲存

### 5. 刪除學生
- 依學號刪除
- 刪除前確認
- 自動更新檔案

### 6. 統計資訊
- 總學生數
- 平均分數
- 最高分/最低分
- 及格人數與及格率
- 科系分布統計
- 成績分級統計

### 7. 成績排名
- 依分數降序排列
- 顯示排名

### 8. 資料持久化
- 自動載入 CSV 檔案
- 自動儲存變更
- 錯誤處理

## 🔧 使用技術

### Day 1-2: 基礎語法
- ✅ 變數與資料型別 (string, int, decimal)
- ✅ 運算子 (算術、比較、邏輯)
- ✅ 條件判斷 (if-else, switch)
- ✅ 迴圈 (for, foreach, while)
- ✅ 陣列與集合 (List<T>, Dictionary)

### Day 3-4: 物件導向
- ✅ 類別與物件 (Student, StudentManagementSystem)
- ✅ 建構子
- ✅ 屬性 (Properties)
- ✅ 方法 (Methods)
- ✅ 封裝 (private fields, public properties)

### Day 5-6: 進階概念
- ✅ 例外處理 (try-catch-finally)
- ✅ LINQ (Where, FirstOrDefault, OrderBy, GroupBy)
- ✅ Lambda 表達式 (s => s.Score >= 60)
- ✅ 檔案讀寫 (File I/O with CSV)
- ✅ 泛型集合 (List<Student>)

## 🚀 執行方式

### 方法 1: Visual Studio
1. 開啟 Visual Studio
2. 建立新的 Console App (.NET)
3. 將 StudentManagementSystem.cs 的內容複製到 Program.cs
4. 按 F5 執行

### 方法 2: dotnet CLI
```bash
# 建立專案
dotnet new console -n StudentManagement
cd StudentManagement

# 複製程式碼到 Program.cs

# 執行
dotnet run
```

### 方法 3: 編譯執行
```bash
# 編譯
csc StudentManagementSystem.cs

# 執行
StudentManagementSystem.exe
```

## 📝 使用範例

```
========== 學生管理系統 ==========
1. 新增學生
2. 查詢學生
3. 顯示所有學生
4. 修改學生資料
5. 刪除學生
6. 統計資訊
7. 成績排名
0. 離開系統
=================================
請選擇功能: 1

=== 新增學生 ===
學號: S001
姓名: 張小明
年齡: 20
科系: 資訊工程
分數 (0-100): 85

成功新增學生: 張小明
資料已儲存!
```

## 📂 資料檔案

- **students_data.csv**: 學生資料檔案
  - 格式: `學號,姓名,年齡,科系,分數`
  - 範例: `S001,張小明,20,資訊工程,85`

## 🎓 學習重點

### 1. 資料結構設計
- 使用 `List<Student>` 管理學生集合
- CSV 格式的序列化與反序列化

### 2. 錯誤處理
- 使用者輸入驗證
- 檔案操作例外處理
- 資料驗證 (年齡、分數範圍)

### 3. LINQ 應用
- 資料篩選: `Where()`
- 排序: `OrderBy()`, `OrderByDescending()`
- 分組: `GroupBy()`
- 聚合: `Count()`, `Average()`, `Max()`, `Min()`

### 4. 程式架構
- 單一職責原則
- 方法分離
- 資料持久化

## 💡 擴充建議

1. **進階功能**
   - 多條件組合查詢
   - 匯出報表 (PDF, Excel)
   - 成績趨勢分析
   - 圖表視覺化

2. **技術升級**
   - 使用資料庫 (SQL Server, SQLite)
   - 建立 Web API
   - 開發 GUI 介面 (WPF, WinForms)
   - 使用 Entity Framework

3. **功能增強**
   - 多科目成績管理
   - 課程管理
   - 出缺席記錄
   - 權限管理

## ✅ 檢查清單

完成專案後，確認你已掌握：

- [ ] C# 基本語法
- [ ] 物件導向概念
- [ ] 集合與 LINQ
- [ ] 檔案讀寫
- [ ] 例外處理
- [ ] 程式設計思維
- [ ] 專案架構規劃

## 🎉 恭喜！

完成這個專案，你已經掌握了 C# 的核心基礎！接下來可以：

1. 學習 ASP.NET Core (Web 開發)
2. 學習 Entity Framework (資料庫)
3. 學習 WPF/MAUI (桌面/行動應用)
4. 深入學習設計模式
5. 探索 .NET 生態系統

繼續加油！💪
