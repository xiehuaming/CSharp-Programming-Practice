using System;

namespace CalculatingAge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 要求用户输入出生日期,格式为yyyy-MM-dd（例如：1990-05-15）
            Console.Write("请输入您的出生日期（格式：yyyy-MM-dd）：");

            // 读取用户在控制台输入的字符串，并保存到input变量中
            string input = Console.ReadLine();

            // 将用户输入的字符串解析为DateTime类型的日期
            DateTime birthDate = DateTime.Parse(input);

            // 获取今天的日期（不包括时间部分，时间设为00:00:00）
            DateTime today = DateTime.Today;
            Console.WriteLine($"\n今天是{today.Year}年{today.Month}月{today.Day}日 。");

            // 计算年龄的初始值，当前年份减去出生年份
            int age = today.Year - birthDate.Year;

            // 判断今年是否已经过了生日
            // 如果今年的生日日期（出生月日）在今天之后，说明还没过生日
            // today.AddYears(-age)：获取今天减去age年后的日期
            // 如果出生月日大于这个日期，说明今年还没过生日，年龄需要减1
            if (birthDate.Date > today.AddYears(-age))
                age--;  // 年龄减1，因为今年还没过生日

            // 计算从出生日期到今天的时间间隔
            // TimeSpan表示时间间隔，包含天、小时、分钟等信息
            TimeSpan diff = today - birthDate;

            // 从时间间隔中提取总天数
            // TimeSpan.Days属性返回时间间隔中的完整天数
            int totalDays = diff.Days;

            // 输出用户的年龄
            Console.WriteLine($"您今年 {age} 岁。");

            // 输出从出生到今天的总天数
            Console.WriteLine($"从出生到今天共 {totalDays} 天。");

        }
    }
}
