using System;

namespace ClassVsStructInstantiation
{
    // 声明学生类（引用类型）
    public class StudentClass
    {
        // 公共字段
        public string StudentId;
        public string Name;
        public int Score;

        // 有参构造函数
        public StudentClass(string studentId, string name, int score)
        {
            StudentId = studentId;
            Name = name;
            Score = score;
        }
    }

    // 声明学生结构体（值类型）
    public struct StudentStruct
    {
        // 公共字段
        public string StudentId;
        public string Name;
        public int Score;

        // 有参构造函数，结构体构造函数必须初始化所有字段
        public StudentStruct(string studentId, string name, int score)
        {
            StudentId = studentId;
            Name = name;
            Score = score;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== 类（引用类型）实例化测试 =====");
            // 实例化类对象（必须new）
            StudentClass sc1 = new StudentClass("2024001", "张三", 90);
            Console.WriteLine($"sc1：学号={sc1.StudentId}" +
                $"，姓名={sc1.Name}，成绩={sc1.Score}");

            // 声明类对象但不实例化（仅定义引用，未指向内存地址）
            StudentClass sc2;
            // 以下代码会报错：使用了未赋值的局部变量'sc2'

            Console.WriteLine("\n注意：类对象sc2未实例化，" +
                "直接访问字段会报错（引用类型需new初始化）\n");
            // Console.WriteLine(sc2.StudentId); 

            // ========== 测试结构体（值类型）的实例化 ==========
            Console.WriteLine("===== 结构体（值类型）实例化测试 =====");
            // 省略new声明结构体变量（值类型字段默认初始化）
            StudentStruct ss1;
            ss1.StudentId = "2024002"; // 直接赋值字段
            ss1.Name = "李四";
            ss1.Score = 85;
            Console.WriteLine($"ss1（省略new）：学号={ss1.StudentId}，" +
                $"姓名={ss1.Name}，成绩={ss1.Score}");

            // 用new实例化结构体
            StudentStruct ss2 = new StudentStruct("2024003", "王五", 80);
            Console.WriteLine($"ss2（使用new）：学号={ss2.StudentId}，" +
                $"姓名={ss2.Name}，成绩={ss2.Score}");

            Console.ReadKey();
        }
    }
}