using System;

namespace IShapeInterfaceImplementation
{
    // 定义形状接口
    public interface IShape
    {
        // 添加方法声明
        double GetArea();     // 计算面积
        double GetPerimeter();// 计算周长
    }

    public class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }
        // 实现GetArea方法（公式：π * r²）
        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
        // 实现GetPerimeter方法（公式：2 * π * r）
        public double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
        public override string ToString()
        {
            return $"圆形: 半径 = {Radius}";
        }

    }
    public class Rectangle : IShape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
        // 实现GetArea方法（公式：长 * 宽）
        public double GetArea()
        {
            return Length * Width;
        }
        // 实现GetPerimeter方法（公式：2 * (长 + 宽)）
        public double GetPerimeter()
        {
            return 2 * (Length + Width);
        }
        public override string ToString()
        {
            return $"长方形: 长度 = {Length}, 宽度 = {Width}";
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 形状接口实验 ===");
            Console.WriteLine("\n创建圆形对象...");
            Circle circle = new Circle(5);
            Console.WriteLine(circle.ToString());
            Console.WriteLine($"圆面积为：{circle.GetArea():F2}" +
                $"\n圆周长为：{circle.GetPerimeter():F2}");

            Console.WriteLine("\n创建长方形对象...");
            Rectangle rectangle = new Rectangle(5, 3);
            Console.WriteLine(rectangle.ToString());
            Console.WriteLine($"长方形面积为：{rectangle.GetArea():F2}" +
                $"\n长方形周长为：{rectangle.GetPerimeter():F2}");

            Console.ReadKey();
        }
    }
}
