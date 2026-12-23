using System;
using System.IO;
using System.Text;

namespace DifferentEncodingFormats
{
    class Program
    {
        static void Main(string[] args)
        {
            string content = "C# 文件读写实验，中文测试123";
            string utf8FileName = "test_utf8.txt";
            string unicodeFileName = "test_unicode.txt";

            try
            {
                // 1. 写入文件
                WriteFile(utf8FileName, Encoding.UTF8, content);
                WriteFile(unicodeFileName, Encoding.Unicode, content);
                Console.WriteLine("文件创建成功。\n");

                // 2. 读取并验证文件
                Console.WriteLine("--- 开始读取文件 ---");

                string utf8Result = ReadFile(utf8FileName, Encoding.UTF8);
                VerifyContent(utf8FileName, content, utf8Result);

                string unicodeResult = ReadFile(unicodeFileName, Encoding.Unicode);
                VerifyContent(unicodeFileName, content, unicodeResult);

                // 3. 模拟异常情况：编码不匹配
                Console.WriteLine("\n--- 模拟编码不匹配测试 ---");
                string mismatchedResult = ReadFile(utf8FileName, Encoding.Unicode);
                VerifyContent($"{utf8FileName} (使用 Unicode 读取)", content, mismatchedResult);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"程序运行中发生未知错误: {ex.Message}");
            }

            Console.WriteLine("\n按下任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 写入文件子函数
        /// </summary>
        static void WriteFile(string fileName, Encoding encoding, string content)
        {
            try
            {
                File.WriteAllText(fileName, content, encoding);
                Console.WriteLine($"成功写入文件: {fileName} [编码: {encoding.EncodingName}]");
            }
            catch (IOException ioEx)
            {
                Console.WriteLine($"写入文件 {fileName} 时发生 I/O 错误: {ioEx.Message}");
            }
        }

        /// <summary>
        /// 读取文件子函数
        /// </summary>
        static string ReadFile(string fileName, Encoding encoding)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    throw new FileNotFoundException($"找不到指定的文件: {fileName}");
                }

                // 注意：在读取时指定编码，如果编码与写入时不一致，可能会出现乱码
                return File.ReadAllText(fileName, encoding);
            }
            catch (FileNotFoundException fnfEx)
            {
                Console.WriteLine($"错误: {fnfEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取文件 {fileName} 时发生错误: {ex.Message}");
            }
            return string.Empty;
        }

        /// <summary>
        /// 验证内容正确性
        /// </summary>
        static void VerifyContent(string label, string original, string current)
        {
            Console.WriteLine($"[{label}] 内容: {current}");
            if (original == current)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("验证结果: 正确");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("验证结果: 错误 (内容不匹配或乱码)");
            }
            Console.ResetColor();
        }
    }
}