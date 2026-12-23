using System;

namespace StudentPropertyIndexer
{
    public class Student
    {
        private string _studentId;
        private string _name;
        private int _score;

        // 无参构造函数：初始化默认值
        public Student()
        {
            _studentId = "未知";
            _name = "匿名";
            _score = 0;
        }

        // 公共属性：封装学号字段
        public string StudentId
        {
            // 读取学号字段值
            get { return _studentId; } 
            // 为学号字段赋值（value为外部传入值）
            set { _studentId = value; }
        }

        // 公共属性：封装姓名字段（可读写）
        public string Name
        {
            // 读取姓名字段值
            get { return _name; }
            // 为姓名字段赋值（value为外部传入值）
            set { _name = value; }
        }

        // 公共属性：封装成绩字段（带校验规则）
        public int Score
        {
            get { return _score; }     // 读取成绩字段值
            set
            {
                // 校验规则：成绩在0-100之间则赋值，否则设为0
                _score = value >= 0 && value <= 100 ? value : 0;
            }
        }

        // 索引器：支持通过索引访问/修改属性（索引0=学号，1=姓名，2=成绩）
        public object this[int index]
        {
            get
            {
                // 根据索引返回对应属性值
                switch (index)
                {
                    case 0: return StudentId; // 索引0返回学号
                    case 1: return Name;      // 索引1返回姓名
                    case 2: return Score;     // 索引2返回成绩
                    default: return "无效索引";// 非法索引返回提示
                }
            }
            set
            {
                // 根据索引为对应属性赋值
                switch (index)
                {
                    case 0:
                        //  索引0赋值学号
                        _studentId = value.ToString();
                        break;
                    case 1:
                        // 索引1赋值姓名
                        Name = value.ToString();
                        break;
                    case 2:
                        // 索引2赋值成绩（触发Score的校验规则）
                        Score = Convert.ToInt32(value);
                        break;
                    default:
                        // 非法索引提示
                        Console.WriteLine("无效索引"); 
                        break;
                }
            }
        }

        // 展示信息方法
        public void ShowInfo()
        {
            Console.WriteLine($"学号：{StudentId}，姓名：{Name}，成绩：{Score}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 实例化学生对象
            Student stu = new Student();
            stu.ShowInfo(); // 显示默认信息

            // 测试Score属性校验规则：设置非法成绩120
            stu.Score = 120;
            Console.WriteLine("设置成绩120后的结果：");
            stu.ShowInfo(); // 输出成绩为0（校验生效）

            // 通过索引器设置学号（索引0）
            stu[0] = "2024001";
            // 通过索引器修改姓名（索引1）
            stu[1] = "李四";
            // 通过索引器设置成绩为85（索引2）
            stu[2] = 85;

            // 通过索引器读取
            Console.WriteLine($"索引0（学号）：{stu[0]}");
            Console.WriteLine($"索引1（姓名）：{stu[1]}");
            Console.WriteLine($"索引2（成绩）：{stu[2]}");
            Console.WriteLine("\n通过索引器修改后：");
            stu.ShowInfo();

            Console.ReadKey();
        }
    }
}