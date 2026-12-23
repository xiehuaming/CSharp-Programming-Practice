using System;
// 引入泛型集合（Dictionary）
using System.Collections.Generic;

 // 命名空间，隔离作用域
namespace CharFrequencyStatistics
{
    // 程序主类
    class Program
    {
        // 应用入口
        static void Main(string[] args)
        {
            string testStr = "Hello C# 字符串实验！Hello 123 C#";

            // 显示待统计字符串
            Console.WriteLine($"待统计的原始字符串：[{testStr}]");
            // 打印统计标题
            Console.WriteLine("\n===== 统计结果（区分大小写+不忽略空白） =====");

            // 用于统计字符频次
            Dictionary<char, int> charFreqDict = new Dictionary<char, int>();

            // 若为空或仅空白则退出
            if (string.IsNullOrWhiteSpace(testStr))
            {
                // 提示并返回
                Console.WriteLine("字符串为空或仅含空白字符，无需统计！");
                return;
            }

            // 遍历每个字符
            foreach (char c in testStr)
            {
                // 若已存在则计数加一
                if (charFreqDict.ContainsKey(c))
                {
                    charFreqDict[c]++;
                }
                else
                {
                    // 新字符，计数为1
                    charFreqDict.Add(c, 1);
                }
            }

            // 输出统计结果
            foreach (KeyValuePair<char, int> item in charFreqDict)
            {
                // 若字符是空格则显示“空格”
                string display;
                if (item.Key == ' ')
                {
                    display = "空格";
                }
                else
                {
                    display = item.Key.ToString();
                }

                Console.WriteLine($"字符「{display}」：出现{item.Value}次");
            }
        }
    }
}