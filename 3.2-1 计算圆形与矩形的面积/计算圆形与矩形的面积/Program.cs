using System;

namespace CalculateAreasCirclesRectangles
{
    // 定义抽象基类Shape，体现封装和多态
    abstract class Shape
    {
        // 声明抽象方法Area()，派生类必须实现
        public abstract double Area();
    }

    // 定义Circle类，继承自Shape类
    class Circle : Shape
    {
        // 私有字段r，封装圆的半径数据
        private double r;

        // 添加半径的只读属性，外部只可读取不能修改
        public double R
        {
            get { return r; }
        }

        // 构造函数
        public Circle(double r)
        {
            this.r = r;
        }

        // 重写Area方法，计算圆面积
        public override double Area()
        {
           return Math.PI* r *r;
        }
    }

    // 定义Rectangle类，也继承自Shape类
    class Rectangle : Shape
    {
        // 私有字段w和h，封装矩形的宽和高
        private double w, h;

        // 添加宽和高的只读属性，外部只可读取不能修改
        public double W { get { return w; } }
        public double H { get { return h; } }

        // 构造函数，使用元组同时初始化宽高
        public Rectangle(double w, double h)
        {
            this.w = w;
            this.h = h;
        }

        // 重写Area方法，计算矩形面积
        public override double Area()
        {
           return w* h;
        }
    }

    class Program
    {
        static void Main()
        {
            // 创建Shape数组，包含圆形和矩形对象
            Shape[] shapes = { new Circle(5), new Rectangle(4, 6), new Circle(3.5) };

            Console.WriteLine("======遍历shapes数组中的所有形状，并输出相应参数和面积======");

            foreach (var s in shapes)
            {
                // 遍历数组中的所有形状
                // is操作符是类型判断，检查当前对象是否为圆形
                // Area()函数调用体现多态，是基类引用指向派生类对象
                if (s is Circle)
                {
                    Circle circle = (Circle)s;
                    Console.WriteLine($"类型：{s.GetType().Name}");
                    Console.WriteLine($"半径：{circle.R:F2}");
                    Console.WriteLine($"面积: {s.Area():F2}\n");
                }
                else if (s is Rectangle)
                {
                    Rectangle rectangle = (Rectangle)s;
                    Console.WriteLine($"类型：{s.GetType().Name}");
                    Console.WriteLine($"宽：{rectangle.W:F2}，高：{rectangle.H:F2}");
                    Console.WriteLine($"面积: {s.Area():F2}\n");
                }
            }

            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
