using System;
using System.IO;
using System.Text;

namespace Day5_6_Advanced
{
    class FileIO
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 檔案讀寫 ===\n");

            string filePath = "test.txt";
            string csvPath = "students.csv";
            string logPath = "application.log";

            // 1. 寫入文字檔 - WriteAllText
            Console.WriteLine("--- 寫入文字檔 ---");
            string content = "這是第一行\n這是第二行\n這是第三行";
            File.WriteAllText(filePath, content, Encoding.UTF8);
            Console.WriteLine($"已寫入 {filePath}");

            // 2. 讀取文字檔 - ReadAllText
            Console.WriteLine("\n--- 讀取文字檔 ---");
            if (File.Exists(filePath))
            {
                string readContent = File.ReadAllText(filePath, Encoding.UTF8);
                Console.WriteLine("檔案內容:");
                Console.WriteLine(readContent);
            }

            // 3. 寫入多行文字 - WriteAllLines
            Console.WriteLine("\n--- 寫入多行文字 ---");
            string[] lines = {
                "Apple",
                "Banana",
                "Cherry",
                "Date"
            };
            File.WriteAllLines("fruits.txt", lines, Encoding.UTF8);
            Console.WriteLine("已寫入 fruits.txt");

            // 4. 讀取多行文字 - ReadAllLines
            Console.WriteLine("\n--- 讀取多行文字 ---");
            string[] readLines = File.ReadAllLines("fruits.txt", Encoding.UTF8);
            Console.WriteLine("水果清單:");
            for (int i = 0; i < readLines.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {readLines[i]}");
            }

            // 5. 附加文字 - AppendAllText
            Console.WriteLine("\n--- 附加文字 ---");
            File.AppendAllText(filePath, "\n這是附加的第四行", Encoding.UTF8);
            Console.WriteLine($"已附加內容到 {filePath}");

            // 6. 使用 StreamWriter 寫入
            Console.WriteLine("\n--- 使用 StreamWriter ---");
            using (StreamWriter writer = new StreamWriter(logPath, false, Encoding.UTF8))
            {
                writer.WriteLine($"[{DateTime.Now}] 應用程式啟動");
                writer.WriteLine($"[{DateTime.Now}] 初始化完成");
                writer.WriteLine($"[{DateTime.Now}] 準備處理資料");
            }
            Console.WriteLine($"日誌已寫入 {logPath}");

            // 7. 使用 StreamReader 讀取
            Console.WriteLine("\n--- 使用 StreamReader ---");
            using (StreamReader reader = new StreamReader(logPath, Encoding.UTF8))
            {
                Console.WriteLine("日誌內容:");
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

            // 8. CSV 檔案處理
            Console.WriteLine("\n--- CSV 檔案處理 ---");
            WriteCSV(csvPath);
            ReadCSV(csvPath);

            // 9. 檔案資訊
            Console.WriteLine("\n--- 檔案資訊 ---");
            if (File.Exists(filePath))
            {
                FileInfo fileInfo = new FileInfo(filePath);
                Console.WriteLine($"檔案名稱: {fileInfo.Name}");
                Console.WriteLine($"完整路徑: {fileInfo.FullName}");
                Console.WriteLine($"檔案大小: {fileInfo.Length} bytes");
                Console.WriteLine($"建立時間: {fileInfo.CreationTime}");
                Console.WriteLine($"最後修改: {fileInfo.LastWriteTime}");
            }

            // 10. 目錄操作
            Console.WriteLine("\n--- 目錄操作 ---");
            string dirPath = "MyData";
            
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
                Console.WriteLine($"已建立目錄: {dirPath}");
            }

            // 列出當前目錄的檔案
            Console.WriteLine("\n當前目錄的文字檔:");
            string[] txtFiles = Directory.GetFiles(".", "*.txt");
            foreach (string file in txtFiles)
            {
                Console.WriteLine($"  {Path.GetFileName(file)}");
            }

            // 11. 路徑操作
            Console.WriteLine("\n--- 路徑操作 ---");
            string path = Path.Combine(dirPath, "data.txt");
            Console.WriteLine($"組合路徑: {path}");
            Console.WriteLine($"檔案名稱: {Path.GetFileName(path)}");
            Console.WriteLine($"目錄名稱: {Path.GetDirectoryName(path)}");
            Console.WriteLine($"副檔名: {Path.GetExtension(path)}");
            Console.WriteLine($"無副檔名: {Path.GetFileNameWithoutExtension(path)}");

            // 12. 複製和刪除檔案
            Console.WriteLine("\n--- 複製和刪除檔案 ---");
            string copyPath = "test_copy.txt";
            if (File.Exists(filePath))
            {
                File.Copy(filePath, copyPath, true); // true = 覆寫
                Console.WriteLine($"已複製 {filePath} 到 {copyPath}");

                // 刪除複製的檔案
                File.Delete(copyPath);
                Console.WriteLine($"已刪除 {copyPath}");
            }

            // 13. Try-Catch 錯誤處理
            Console.WriteLine("\n--- 錯誤處理 ---");
            try
            {
                string notExist = File.ReadAllText("not_exist.txt");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"IO 錯誤: {ex.Message}");
            }

            Console.ReadLine();
        }

        // 寫入 CSV 檔案
        static void WriteCSV(string path)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                // 標題行
                writer.WriteLine("學號,姓名,科系,分數");
                
                // 資料行
                writer.WriteLine("S001,張小明,資訊工程,85");
                writer.WriteLine("S002,李小華,電機工程,92");
                writer.WriteLine("S003,王大偉,企業管理,78");
                writer.WriteLine("S004,陳小美,資訊工程,88");
            }
            Console.WriteLine($"CSV 檔案已寫入: {path}");
        }

        // 讀取 CSV 檔案
        static void ReadCSV(string path)
        {
            Console.WriteLine($"\n讀取 CSV: {path}");
            Console.WriteLine(new string('-', 60));
            
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string line;
                bool isFirstLine = true;
                
                while ((line = reader.ReadLine()) != null)
                {
                    if (isFirstLine)
                    {
                        Console.WriteLine(line);
                        Console.WriteLine(new string('-', 60));
                        isFirstLine = false;
                    }
                    else
                    {
                        string[] fields = line.Split(',');
                        Console.WriteLine($"{fields[0],-8} {fields[1],-10} {fields[2],-12} {fields[3],3}");
                    }
                }
            }
        }
    }
}
