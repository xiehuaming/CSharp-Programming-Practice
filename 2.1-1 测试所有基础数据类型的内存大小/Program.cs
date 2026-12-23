using System;  // 引入系统核心命名空间，提供Console、Environment等基础类

// 定义命名空间
namespace BasicValueTypeSizeTest
{
    // 程序主类
    class Program
    {
        // 程序入口方法，程序执行的起始点
        static void Main(string[] args)
        {
            // 控制台输出测试标题
            Console.WriteLine("C# 基础值类型内存大小 依次测试（单位：字节）\n");

            // 一、整型测试区
            Console.WriteLine("【整型】");
            // 测试有符号8位整型sbyte的内存大小
            Console.WriteLine($"sbyte  : {sizeof(sbyte)}");
            // 测试无符号8位整型byte的内存大小
            Console.WriteLine($"byte   : {sizeof(byte)}");
            // 测试有符号16位整型short的内存大小
            Console.WriteLine($"short  : {sizeof(short)}");
            // 测试无符号16位整型ushort的内存大小
            Console.WriteLine($"ushort : {sizeof(ushort)}");
            // 测试有符号32位整型int的内存大小
            Console.WriteLine($"int    : {sizeof(int)}");
            // 测试无符号32位整型uint的内存大小
            Console.WriteLine($"uint   : {sizeof(uint)}");
            // 测试有符号64位整型long的内存大小
            Console.WriteLine($"long   : {sizeof(long)}");
            // 测试无符号64位整型ulong的内存大小
            Console.WriteLine($"ulong  : {sizeof(ulong)}\n");

            // 二、浮点型测试区
            Console.WriteLine("【浮点型】");
            // 测试单精度浮点型float的内存大小
            Console.WriteLine($"float  : {sizeof(float)}");
            // 测试双精度浮点型double的内存大小
            Console.WriteLine($"double : {sizeof(double)}");
            // 测试高精度十进制浮点型decimal的内存大小
            Console.WriteLine($"decimal: {sizeof(decimal)}\n");

            // 三、字符型测试区
            Console.WriteLine("【字符型】");
            // 测试Unicode字符型char的内存大小
            Console.WriteLine($"char   : {sizeof(char)}\n");
        }
    }
}
