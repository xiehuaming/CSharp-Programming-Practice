using System;
using System.IO;
using System.Linq;
using System.Text;

namespace StudentPerformanceStatistic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string scoreFile = "student_scores.txt";
            string statFile = "score_statistics.txt";

            // 验证输入文件是否存在
            if (!File.Exists(scoreFile))
            {
                Console.WriteLine($"错误：文件 {scoreFile} 不存在！");
                return;
            }

            int[] scores;
            try
            {
                // 读取成绩到数组（子函数）
                scores = ReadScores(scoreFile);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"错误：读取成绩文件时发生异常：{ex.Message}");
                return;
            }

            // 在主函数中利用数组统计平均值、最大值、最小值
            int count = scores.Length;
            if (count == 0)
            {
                Console.WriteLine("未读取到有效成绩。");
                return;
            }

            int maxScore = scores.Max();
            int minScore = scores.Min();
            double average = scores.Average();

            // 输出统计结果到控制台
            Console.WriteLine("=== 学生成绩统计结果 ===");
            Console.WriteLine($"总人数：{count}");
            Console.WriteLine($"最高成绩：{maxScore}");
            Console.WriteLine($"最低成绩：{minScore}");
            Console.WriteLine($"平均成绩：{average:F2}");

            try
            {
                // 将统计结果写入文件（子函数）
                string statContent = $"统计时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                     $"总人数：{count}\n" +
                     $"最高成绩：{maxScore}\n" +
                     $"最低成绩：{minScore}\n" +
                     $"平均成绩：{average:F2}\n" +
                     "-------------------------\n";

                File.WriteAllText(statFile, statContent, Encoding.UTF8);
                Console.WriteLine($"\n统计结果已写入 {statFile}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"错误：写入统计文件时发生异常：{ex.Message}");
            }
        }

        // 子函数：读取成绩文件并返回成绩数组
        static int[] ReadScores(string scoreFile)
        {

            string[] allLines = File.ReadAllLines(scoreFile, Encoding.UTF8);
            string[] dAllLines = new string[allLines.Length];
            int[] scores = new int[allLines.Length];

            for (int i = 0; i < allLines.Length; i++)
            {
                string stu = allLines[i];

                if (string.IsNullOrWhiteSpace(stu))
                {
                    continue;
                }

                // 分割姓名和成绩（按空格分割）
                string[] parts = stu.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    Console.WriteLine($"警告：跳过无效行（第{i}行）：{stu}");
                    continue;
                }

                // 解析成绩
                if (int.TryParse(parts[1], out int score))
                {
                    scores[i] = score;
                }
                else
                {
                    Console.WriteLine($"警告：第{i}行 {parts[0]} 的成绩格式无效：{parts[1]}");
                }
            }

            return scores;
        }
    }
}
