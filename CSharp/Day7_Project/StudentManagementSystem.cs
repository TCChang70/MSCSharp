using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Day7_Project
{
    // 學生類別
    class Student
    {
        public string StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Department { get; set; }
        public int Score { get; set; }

        public Student(string studentId, string name, int age, string department, int score)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Department = department;
            Score = score;
        }

        // CSV 格式轉換
        public string ToCSV()
        {
            return $"{StudentId},{Name},{Age},{Department},{Score}";
        }

        // 從 CSV 建立學生物件
        public static Student FromCSV(string csvLine)
        {
            string[] fields = csvLine.Split(',');
            return new Student(
                fields[0],
                fields[1],
                int.Parse(fields[2]),
                fields[3],
                int.Parse(fields[4])
            );
        }

        public override string ToString()
        {
            return $"{StudentId,-8} {Name,-10} {Age,3} 歲  {Department,-12} {Score,3} 分";
        }
    }

    // 學生管理系統
    class StudentManagementSystem
    {
        private List<Student> students;
        private const string DATA_FILE = "students_data.csv";

        public StudentManagementSystem()
        {
            students = new List<Student>();
            LoadData();
        }

        // 載入資料
        private void LoadData()
        {
            try
            {
                if (File.Exists(DATA_FILE))
                {
                    string[] lines = File.ReadAllLines(DATA_FILE, Encoding.UTF8);
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            students.Add(Student.FromCSV(line));
                        }
                    }
                    Console.WriteLine($"成功載入 {students.Count} 筆學生資料\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"載入資料錯誤: {ex.Message}\n");
            }
        }

        // 儲存資料
        private void SaveData()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(DATA_FILE, false, Encoding.UTF8))
                {
                    foreach (Student student in students)
                    {
                        writer.WriteLine(student.ToCSV());
                    }
                }
                Console.WriteLine("資料已儲存!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"儲存資料錯誤: {ex.Message}\n");
            }
        }

        // 1. 新增學生
        public void AddStudent()
        {
            Console.WriteLine("\n=== 新增學生 ===");

            try
            {
                Console.Write("學號: ");
                string studentId = Console.ReadLine();

                // 檢查學號是否已存在
                if (students.Any(s => s.StudentId == studentId))
                {
                    Console.WriteLine("錯誤: 學號已存在!\n");
                    return;
                }

                Console.Write("姓名: ");
                string name = Console.ReadLine();

                Console.Write("年齡: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("科系: ");
                string department = Console.ReadLine();

                Console.Write("分數 (0-100): ");
                int score = int.Parse(Console.ReadLine());

                if (score < 0 || score > 100)
                {
                    Console.WriteLine("錯誤: 分數必須在 0-100 之間!\n");
                    return;
                }

                Student newStudent = new Student(studentId, name, age, department, score);
                students.Add(newStudent);
                SaveData();

                Console.WriteLine($"\n成功新增學生: {name}\n");
            }
            catch (FormatException)
            {
                Console.WriteLine("錯誤: 輸入格式不正確!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}\n");
            }
        }

        // 2. 查詢學生
        public void SearchStudent()
        {
            Console.WriteLine("\n=== 查詢學生 ===");
            Console.WriteLine("1. 依學號查詢");
            Console.WriteLine("2. 依姓名查詢");
            Console.WriteLine("3. 依科系查詢");
            Console.Write("選擇: ");

            string choice = Console.ReadLine();

            try
            {
                List<Student> results = new List<Student>();

                switch (choice)
                {
                    case "1":
                        Console.Write("請輸入學號: ");
                        string id = Console.ReadLine();
                        results = students.Where(s => s.StudentId == id).ToList();
                        break;

                    case "2":
                        Console.Write("請輸入姓名: ");
                        string name = Console.ReadLine();
                        results = students.Where(s => s.Name.Contains(name)).ToList();
                        break;

                    case "3":
                        Console.Write("請輸入科系: ");
                        string dept = Console.ReadLine();
                        results = students.Where(s => s.Department.Contains(dept)).ToList();
                        break;

                    default:
                        Console.WriteLine("無效的選項!\n");
                        return;
                }

                DisplayStudents(results);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}\n");
            }
        }

        // 3. 顯示所有學生
        public void DisplayAllStudents()
        {
            Console.WriteLine("\n=== 所有學生資料 ===");
            DisplayStudents(students);
        }

        // 4. 修改學生資料
        public void UpdateStudent()
        {
            Console.WriteLine("\n=== 修改學生資料 ===");
            Console.Write("請輸入學號: ");
            string studentId = Console.ReadLine();

            Student student = students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                Console.WriteLine("找不到該學生!\n");
                return;
            }

            Console.WriteLine($"\n目前資料: {student}");
            Console.WriteLine("\n請輸入新資料 (直接按 Enter 保持不變):");

            try
            {
                Console.Write($"姓名 [{student.Name}]: ");
                string name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name))
                    student.Name = name;

                Console.Write($"年齡 [{student.Age}]: ");
                string ageStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(ageStr))
                    student.Age = int.Parse(ageStr);

                Console.Write($"科系 [{student.Department}]: ");
                string dept = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(dept))
                    student.Department = dept;

                Console.Write($"分數 [{student.Score}]: ");
                string scoreStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(scoreStr))
                {
                    int score = int.Parse(scoreStr);
                    if (score >= 0 && score <= 100)
                        student.Score = score;
                    else
                        Console.WriteLine("分數無效，保持原值");
                }

                SaveData();
                Console.WriteLine($"\n成功更新學生資料: {student.Name}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"錯誤: {ex.Message}\n");
            }
        }

        // 5. 刪除學生
        public void DeleteStudent()
        {
            Console.WriteLine("\n=== 刪除學生 ===");
            Console.Write("請輸入學號: ");
            string studentId = Console.ReadLine();

            Student student = students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                Console.WriteLine("找不到該學生!\n");
                return;
            }

            Console.WriteLine($"\n確定要刪除 {student.Name} 的資料嗎? (Y/N): ");
            string confirm = Console.ReadLine();

            if (confirm.ToUpper() == "Y")
            {
                students.Remove(student);
                SaveData();
                Console.WriteLine($"已刪除學生: {student.Name}\n");
            }
            else
            {
                Console.WriteLine("取消刪除\n");
            }
        }

        // 6. 統計資訊
        public void ShowStatistics()
        {
            Console.WriteLine("\n=== 統計資訊 ===");

            if (students.Count == 0)
            {
                Console.WriteLine("目前沒有學生資料\n");
                return;
            }

            Console.WriteLine($"總學生數: {students.Count}");
            Console.WriteLine($"平均分數: {students.Average(s => s.Score):F2}");
            Console.WriteLine($"最高分: {students.Max(s => s.Score)}");
            Console.WriteLine($"最低分: {students.Min(s => s.Score)}");
            Console.WriteLine($"及格人數 (>=60): {students.Count(s => s.Score >= 60)}");
            Console.WriteLine($"及格率: {(double)students.Count(s => s.Score >= 60) / students.Count * 100:F2}%");

            // 按科系統計
            Console.WriteLine("\n科系分布:");
            var deptGroups = students.GroupBy(s => s.Department);
            foreach (var group in deptGroups)
            {
                Console.WriteLine($"  {group.Key}: {group.Count()} 人 (平均: {group.Average(s => s.Score):F2} 分)");
            }

            // 成績分級
            Console.WriteLine("\n成績分級:");
            Console.WriteLine($"  優秀 (90-100): {students.Count(s => s.Score >= 90)} 人");
            Console.WriteLine($"  良好 (80-89): {students.Count(s => s.Score >= 80 && s.Score < 90)} 人");
            Console.WriteLine($"  普通 (70-79): {students.Count(s => s.Score >= 70 && s.Score < 80)} 人");
            Console.WriteLine($"  及格 (60-69): {students.Count(s => s.Score >= 60 && s.Score < 70)} 人");
            Console.WriteLine($"  不及格 (<60): {students.Count(s => s.Score < 60)} 人");

            Console.WriteLine();
        }

        // 7. 排名顯示
        public void ShowRanking()
        {
            Console.WriteLine("\n=== 成績排名 ===");
            var rankedStudents = students.OrderByDescending(s => s.Score).ToList();

            Console.WriteLine($"{"排名",-6} {"學號",-8} {"姓名",-10} {"科系",-12} {"分數",5}");
            Console.WriteLine(new string('-', 50));

            for (int i = 0; i < rankedStudents.Count; i++)
            {
                Student s = rankedStudents[i];
                Console.WriteLine($"{i + 1,-6} {s.StudentId,-8} {s.Name,-10} {s.Department,-12} {s.Score,5}");
            }
            Console.WriteLine();
        }

        // 顯示學生列表
        private void DisplayStudents(List<Student> studentList)
        {
            if (studentList.Count == 0)
            {
                Console.WriteLine("沒有符合的資料\n");
                return;
            }

            Console.WriteLine($"\n找到 {studentList.Count} 筆資料:");
            Console.WriteLine($"{"學號",-8} {"姓名",-10} {"年齡",5} {"科系",-12} {"分數",5}");
            Console.WriteLine(new string('-', 50));

            foreach (Student student in studentList)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine();
        }

        // 主選單
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("========== 學生管理系統 ==========");
                Console.WriteLine("1. 新增學生");
                Console.WriteLine("2. 查詢學生");
                Console.WriteLine("3. 顯示所有學生");
                Console.WriteLine("4. 修改學生資料");
                Console.WriteLine("5. 刪除學生");
                Console.WriteLine("6. 統計資訊");
                Console.WriteLine("7. 成績排名");
                Console.WriteLine("0. 離開系統");
                Console.WriteLine("=================================");
                Console.Write("請選擇功能: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        SearchStudent();
                        break;
                    case "3":
                        DisplayAllStudents();
                        break;
                    case "4":
                        UpdateStudent();
                        break;
                    case "5":
                        DeleteStudent();
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    case "7":
                        ShowRanking();
                        break;
                    case "0":
                        Console.WriteLine("\n感謝使用學生管理系統！再見！");
                        return;
                    default:
                        Console.WriteLine("\n無效的選項，請重新選擇\n");
                        break;
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            StudentManagementSystem system = new StudentManagementSystem();
            system.Run();
        }
    }
}
