using System;
using System.Linq;

namespace BasicArrayOperations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //声明数组
            int[] arr = new int[10];
            Random r = new Random();

            // 填充数组
            for (int i = 0; i < arr.Length; i++)
                arr[i] = r.Next(1, 101);
            
            // 输入出数组
            Console.WriteLine("生成的随机数组: " + string.Join(" ", arr));
            
            // 输出统计值
            Console.WriteLine($"总和: { arr.Sum()}");
            Console.WriteLine($"最大值: { arr.Max()}");
            Console.WriteLine($"最小值: { arr.Min()}");
            Console.WriteLine($"平均值: { arr.Average()}");

            // 排序
            Array.Sort(arr);
            Console.WriteLine("排序后: " + string.Join(" ", arr));
        }
    }
}
