using System;

namespace GradeClassification
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 简易成绩等级判断 ===");

            // 1. 输入成绩
            Console.Write("请输入成绩(0-100): ");
            int score = Convert.ToInt32(Console.ReadLine());

            // 2. 使用 if 语句判断等级
            string grade;
            if (score >= 90)
            {
                grade = "优秀";
            }
            else if (score >= 80)
            {
                grade = "良好";
            }
            else if (score >= 70)
            {
                grade = "中等";
            }
            else if (score >= 60)
            {
                grade = "及格";
            }
            else
            {
                grade = "不及格";
            }

            // 3. 输出结果
            Console.WriteLine($"成绩: {score}分");
            Console.WriteLine($"等级: {grade}");

            // 4. 添加简单建议
            if (score >= 60)
            {
                Console.WriteLine("恭喜，继续努力！");
            }
            else
            {
                Console.WriteLine("需要加油哦！");
            }
        }
    }
}
