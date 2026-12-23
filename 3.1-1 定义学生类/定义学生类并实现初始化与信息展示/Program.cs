using System;

namespace StudentClassExperiment
{
    // 声明Student类，封装学生核心信息
    public class Student
    {
        // 私有字段：存储学号，仅类内部可访问
        private string _studentId;
        // 私有字段：存储姓名，仅类内部可访问
        private string _name;
        // 私有字段：存储成绩，仅类内部可访问
        private int _score;

        // 无参构造函数：初始化字段为默认值
        public Student()
        {
            _studentId = "未知"; // 学号默认值
            _name = "匿名";      // 姓名默认值
            _score = 0;         // 成绩默认值
        }

        // 有参构造函数：接收外部参数初始化字段
        public Student(string studentId, string name, int score)
        {
            _studentId = studentId; // 赋值学号
            _name = name;           // 赋值姓名
            _score = score;         // 赋值成绩
        }

        // 展示信息方法：格式化输出学生完整信息
        public void ShowInfo()
        {
            // 控制台输出格式化字符串，展示所有字段值
            Console.WriteLine($"学号：{_studentId}，姓名：{_name}，成绩：{_score}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 实例化Student对象：调用无参构造函数
            Student stu1 = new Student();
            // 调用展示方法
            stu1.ShowInfo();

            // 实例化Student对象：调用有参构造函数，自定义属性
            Student stu2 = new Student("2024001", "张三", 90);
            stu2.ShowInfo();

            Console.ReadKey();
        }
    }
}