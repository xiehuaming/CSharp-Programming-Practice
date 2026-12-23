using System;

namespace EightQueensProblem_Recursive
{
    internal class Program
    {
        // 棋盘大小
        private const int N = 8;
        // 存储皇后的例位置，第一个元素表示第一行
        // 第二个元素表示第二行，以此类推
        private static int[] queens = new int[N];
        // 解法的数量
        private static int solutionCount = 0;

        static void Main()
        {
            Console.WriteLine("=== 递归回溯法解决八皇后问题 ===");
            Console.WriteLine($"棋盘大小: {N} × {N}\n");

            // 开始递归
            PlaceQueen(0);

            Console.WriteLine($"总共有 {solutionCount} 种解法");
            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        // 递归放置皇后
        private static void PlaceQueen(int row)
        {
            // 递归结束条件
            if (row == N)
            {
                solutionCount++;
                // 打印解法
                PrintSolution();
                return;
            }

            for (int col = 0; col < N; col++)
            {
                if (IsSafe(row, col))
                {
                    queens[row] = col;
                    // 放置成功，进入下一行
                    PlaceQueen(row + 1);
                }
            }
        }

        // 判断当前位置是否安全
        private static bool IsSafe(int row, int col)
        {
            for (int i = 0; i < row; i++)
            {
                // 如果当前列有皇后，则返回false
                if (queens[i] == col)
                    return false;

                //  如果当前行的左上或右上有皇后，则返回false
                if (Math.Abs(queens[i] - col) == Math.Abs(i - row))
                    return false;
            }
            return true;
        }

        private static void PrintSolution()
        {
            Console.WriteLine($"解法 {solutionCount}:");

            // 打印棋盘列表头
            Console.Write("   ");
            for (int j = 0; j < N; j++)
            {
                // 每列占宽为3个字符
                Console.Write($" {j} ");
            }
            Console.WriteLine();

            // 绘制棋盘上方边框
            Console.Write("   ");
            for (int j = 0; j < N; j++)
            {
                Console.Write("---");
            }
            Console.WriteLine();

            // 打印棋盘内容
            for (int i = 0; i < N; i++)
            {
                Console.Write($"{i} |");
                for (int j = 0; j < N; j++)
                {
                    if (queens[i] == j)
                        Console.Write(" Q ");
                    else
                        Console.Write(" * ");
                }
                Console.WriteLine("|");
            }

            // 打印棋盘下方边框
            Console.Write("   ");
            for (int j = 0; j < N; j++)
            {
                Console.Write("---");
            }
            Console.WriteLine("\n");
        }
    }
}
