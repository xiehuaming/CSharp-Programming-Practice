using System;

namespace TemperatureControlProgram
{
    internal class Program
    {
        static void Main()
        {
            // 定义一个局部函数SetTemperature，接收一个整型参数temp
            void SetTemperature(int temp)
            {
                // 定义常量MIN_TEMP，表示允许的最低温度值，值为10
                const int MIN_TEMP = 10;
                // 定义常量MAX_TEMP，表示允许的最高温度值，值为30
                const int MAX_TEMP = 30;

                // 检测温度是否小于最小值或大于最大值
                if (temp < MIN_TEMP || temp > MAX_TEMP)
                {
                    // 抛出ArgumentOutOfRangeException异常，表示参数超出有效范围
                    throw new ArgumentOutOfRangeException(
                        // 这里使用nameof运算符获取temp变量的字符串表示,即"temp"
                        nameof(temp),
                        // 实际传入的参数值
                        temp,
                        // 输出错误消息提示
                        $"温度必须在 {MIN_TEMP}°C 到 {MAX_TEMP}°C 之间");
                }
                // 输出成功设置温度的信息
                Console.WriteLine($"设置温度: {temp}°C为正常温度");
            }

            Console.WriteLine("=== 温度范围异常处理实验 ===");

            // 创建整型数组，包含4个测试温度值：三个异常值，一个正常值
            int[] testTemps = { -100, -20, 80, 25 };
            // 声明并初始化测试计数器，用于记录当前是第几次测试
            int testCount = 0;
            // temp是循环变量，依次取数组中的每个值
            foreach (var temp in testTemps)
            {
                // 测试计数器加1，表示开始一次新的测试
                testCount++;
                // 输出当前测试的序号和温度值
                Console.WriteLine($"\n测试 #{testCount}: 尝试设置温度 {temp}°C");
                // try块,尝试执行可能抛出异常的代码
                try
                {
                    // 调用SetTemperature函数，传入当前测试的温度值
                    SetTemperature(temp);
                }
                // catch块：捕获特定类型的异常并进行处理
                catch (ArgumentOutOfRangeException ex)
                {
                    // 输出异常类型名称
                    Console.WriteLine($"捕获异常: {ex.GetType().Name}");
                    // 输出异常的实际值和错误消息
                    Console.WriteLine($"温度值 {ex.ActualValue} 超出范围: {ex.Message}");
                }
                // catch块：捕获特定类型的异常并进行处理
                catch (Exception ex)
                {
                    // 输出其他异常的错误消息
                    Console.WriteLine($"捕获其他异常: {ex.Message}");
                }
                // finall块，总是执行
                finally
                {
                    Console.WriteLine("温度测试结束");
                }
            }
            Console.WriteLine("\n=== 所有测试完成 ===");
            Console.WriteLine($"共测试了 {testCount} 个温度值");
        }
    }
}
