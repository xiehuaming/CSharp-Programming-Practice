using System;

namespace TraversalInterfaceArray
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
            // 在 Main 中定义并实例化多个 Circle、Rectangle 对象
            IShape[] shapes = new IShape[]
            {
                new Circle(2.0),
                new Rectangle(3.0, 4.0),
                new Circle(3.5),
                new Rectangle(2.5, 6.0),
                new Circle(1.2)
            };

            double totalArea = 0.0;
            double totalPerimeter = 0.0;

            Console.WriteLine("遍历 IShape 数组，调用接口方法计算面积与周长（演示多态）：");
            Console.WriteLine(new string('-', 60));

            foreach (IShape shape in shapes)
            {
                // 通过接口类型统一调用 GetArea 和 GetPerimeter —— 多态行为
                double area = shape.GetArea();
                double perimeter = shape.GetPerimeter();

                Console.WriteLine($"{shape}: 面积 = {area:F2}, 周长 = {perimeter:F2}");

                totalArea += area;
                totalPerimeter += perimeter;
            }

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"总面积: {totalArea:F2}");
            Console.WriteLine($"总周长: {totalPerimeter:F2}");
            Console.ReadKey();
        }
    }
}
