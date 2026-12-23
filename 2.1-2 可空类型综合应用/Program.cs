// 引入系统核心命名空间，提供控制台输入输出功能
using System;

class ScoreDemo
{
    // 程序主方法
    static void Main()
    {
        // 提示用户输入成绩，说明回车可视为空
        Console.Write("请输入成绩（回车为空）：");
        // 读取用户输入的字符串
        string input = Console.ReadLine();
        // 处理输入：空输入则score为null；非空则尝试转int，失败也为null
        int? score = string.IsNullOrEmpty(input) ? null : (int.TryParse(input, out int s) ? s : null);

        // 判断score是否有有效值
        if (score.HasValue)
            // 有值则输出成绩及对应等级（调用GetLevel方法）
            Console.WriteLine($"成绩：{score.Value}");
        else
            // 无值则提示，给出默认等级
            Console.WriteLine("未输入成绩。");
    }
}
