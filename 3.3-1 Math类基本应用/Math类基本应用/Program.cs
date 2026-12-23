using System;

namespace BasicApplicationMathClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 使用Math.Pow方法计算2的10次方，并输出结果
            Console.WriteLine($"2^10 = {Math.Pow(2, 10)}");

            // 使用Math.Abs方法计算-1的绝对值，并输出结果
            Console.WriteLine($"|-1| = {Math.Abs(-1)}");

            // 使用Math.Sqrt方法计算9的平方根，并输出结果
            Console.WriteLine($"√9 = {Math.Sqrt(9)}");

            // 使用Math.Round方法将2.6四舍五入到最接近的整数，并输出结果
            Console.WriteLine($"Round(2.6) = {Math.Round(2.6)}");

            // 使用Math.Max方法比较6和12，返回较大的值，并输出结果
            Console.WriteLine($"Max(6, 12) = {Math.Max(6, 12)}");

        }
    }
}
