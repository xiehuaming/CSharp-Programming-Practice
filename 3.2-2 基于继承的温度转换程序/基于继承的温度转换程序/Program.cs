using System;

namespace TemperatureConversion
{
    // 定义温度基类
    class Temperature
    {
        // 声明受保护的摄氏度字段
        protected double c;

        // 构造函数，初始化摄氏度值
        public Temperature(double c)
        {
            this.c = c;
        }

        // 虚方法，提供可被子类重写的温度显示功能
        public virtual void Show()
        {
            Console.WriteLine($"摄氏度: {c:F1}°C");
        }

    }

    // 继承：创建Temperature的子类
    class TempConv : Temperature
    {
        // 继承构造，调用基类构造函数初始化摄氏度
        public TempConv(double c) : base(c)
        {

        }

        // 定义私有计算属性，将摄氏度转为华氏度
        private double Fahrenheit
        {
            get { return c * 9 / 5 + 32; }
        }

        // 定义私有计算属性，将摄氏度转为开尔文温度
        private double Kelvin
        {
            get { return c + 273.15; }
        }

        // 重写基类的Show方法，实现多态性
        public override void Show()
        {
            // 首先调用基类的Show方法显示摄氏度
            base.Show();

            // 显示转换后的华氏度温度
            Console.WriteLine($"华氏度: {Fahrenheit:F1}°F");

            // 显示转换后的开尔文温度
            Console.WriteLine($"开尔文: {Kelvin:F1}K\n");
        }

    }

    // 主程序类
    class Program
    {
        // 程序入口点
        static void Main()
        {
            // 创建基类类型数组，实际存储子类对象
            Temperature[] temps = { new TempConv(25), new TempConv(0) };

            // 输出标题分隔线
            Console.WriteLine("=====温度转换结果=====");

            // 遍历温度数组
            foreach (Temperature t in temps)
            {
                // 根据实际对象类型调用相应的Show方法
                t.Show();
            }
        }
    }
}