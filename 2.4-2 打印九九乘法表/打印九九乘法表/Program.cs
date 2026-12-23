using System;

namespace PrintMultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 外层循环控制行数
            for (int i = 1; i <= 9; i++)
            {
                // 内层循环控制列数
                for (int j = 1; j <= i; j++)
                {
                    // 计算乘积并格式化输出，保持对齐
                    Console.Write($"{j}×{i}={i*j, 2}  ");
                }
                // 每行结束后换行
                Console.WriteLine();
            }

            // 等待用户按键退出
            Console.ReadKey();
        }
    }
}
