using System;
using System.Linq;

namespace JaggedArrayExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. 创建交错数组存储3个小组的成绩
            int[][] scores = new int[3][];

            // 每个小组学生人数不同
            scores[0] = new int[] { 85, 90, 78 };  // 第1组，3名学生
            scores[1] = new int[] { 92, 88 };      // 第2组，2名学生
            scores[2] = new int[] { 76, 95, 89, 80 }; // 第3组，4名学生

            // 2. 扩展：显示所有成绩
            Console.WriteLine("所有学生成绩：");
            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write($"第{i + 1}组：");
                for (int j = 0; j < scores[i].Length; j++)
                {
                    Console.Write($"{scores[i][j]} ");
                }
                Console.WriteLine();
            }

            // 3. 计算每个小组平均分
            Console.WriteLine("\n各小组平均分：");
            for (int i = 0; i < scores.Length; i++)
            {
                // 使用 Enumerable.Average 扩展方法直接计算平均值
                double average = scores[i].Average();
                Console.WriteLine($"第{i + 1}组：{average:F1}分");
            }

            // 4. 找出全班最高分
            int maxScore = int.MinValue;
            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] == null) continue;
                if (scores[i].Max() > maxScore)
                    maxScore = scores[i].Max();
            }

            Console.WriteLine($"\n全班最高分：{maxScore}分");

        }
    }
}
