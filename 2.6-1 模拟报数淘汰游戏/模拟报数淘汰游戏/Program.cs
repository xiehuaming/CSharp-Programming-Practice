using System;
using System.Collections.Generic;

namespace SimulationCountingOutEliminationGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 报数淘汰游戏模拟 ===");

            int n = 0; // 小朋友人数
            int k = 0; // 报数淘汰数字

            try
            {
                // 读取输入
                Console.Write("请输入小朋友人数 n (1-100): ");
                n = int.Parse(Console.ReadLine());
                // 输入验证
                if (n < 1 || n > 100 )
                {
                    Console.WriteLine("错误：：人数超出范围！");
                    return;
                }

                Console.Write("请输入报数 k (1-100): ");
                k = int.Parse(Console.ReadLine());
                // 输入验证
                if (k < 1 || k > 100)
                {
                    Console.WriteLine("错误：：报数k超出范围！");
                    return;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"错误：{e.Message}");
                return;
            }


            Console.WriteLine($"\n初始小朋友编号: 1 到 {n}");
            Console.WriteLine($"报数淘汰数字: {k}");
            Console.WriteLine("\n开始游戏...\n");

            // 使用List模拟小朋友围成的圈
            List<int> children = new List<int>();
            for (int i = 1; i <= n; i++)
            {
                children.Add(i);
            }

            int round = 1;
            int currentIndex = 0; // 当前报数位置

            // 游戏进行，直到只剩一个小朋友
            while (children.Count > 1)
            {
                // 计算被淘汰的小朋友位置
                currentIndex = (currentIndex + k - 1) % children.Count;

                // 获取被淘汰的小朋友编号
                int eliminated = children[currentIndex];

                // 输出淘汰信息
                Console.WriteLine($"第{round}轮淘汰: 小朋友 {eliminated}");

                // 移除被淘汰的小朋友
                children.RemoveAt(currentIndex);

                // 注意：currentIndex 现在指向下一位小朋友
                // 因为移除了当前元素，下一个元素会自动前移

                round++;
            }

            // 输出最终胜利者
            Console.WriteLine($"\n最终胜利者是: 小朋友 {children[0]}");
            Console.WriteLine($"经过了 {round - 1} 轮淘汰");

            Console.ReadKey();
        }
    }
}
