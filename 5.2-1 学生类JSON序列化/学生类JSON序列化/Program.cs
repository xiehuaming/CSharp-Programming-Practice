using System.Text.Json;

namespace JSONSerializationofStudentClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 创建示例对象
            var orgStuRec = new Student
            {
                Name = "张三",
                StudentId = "2026001",
                Age = 20,
                Score = 88.458
            };

            // 使用 JsonSerializationHelper 进行序列化/反序列化/文件读写演示
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            // 对象 -> JSON 字符串
            string json = JsonSerializationHelper.Serialize(orgStuRec, options);
            Console.WriteLine("序列化后 JSON:");
            Console.WriteLine(json);
            Console.WriteLine();

            // 将 JSON 保存到文件
            string path = "student.json";
            JsonSerializationHelper.WriteToFile(path, json);
            Console.WriteLine($"已将 JSON 保存到文件: {path}");
            Console.WriteLine();

            // 从文件读取 JSON 字符串
            string jsonFromFile = JsonSerializationHelper.ReadFromFile(path);
            Console.WriteLine("从文件读取到的 JSON:");
            Console.WriteLine(jsonFromFile);
            Console.WriteLine();

            // JSON 字符串 -> 对象
            var deserStuRec = JsonSerializationHelper.Deserialize<Student>(jsonFromFile, options);

            // 显示序列化前后对比
            Console.WriteLine("反序列化后对象（与序列化前对比）:");
            DisplayComparison(orgStuRec, deserStuRec);
        }

        static void DisplayComparison(Student before, Student after)
        {
            if (before == null || after == null)
            {
                Console.WriteLine("对象为 null，无法比较。");
                return;
            }

            Console.WriteLine($"{"字段",-12} {"序列化前",-20} {"反序列化后",-20}");
            Console.WriteLine(new string('-', 54));
            Console.WriteLine($"{"Name",-12} {before.Name,-20} {after.Name,-20}");
            Console.WriteLine($"{"StudentId",-12} {before.StudentId,-20} {after.StudentId,-20}");
            Console.WriteLine($"{"Age",-12} {before.Age,-20} {after.Age,-20}");
            Console.WriteLine($"{"Score",-12} {before.Score,-20:F3} " +
                $"{after.Score,-20:F3} ");
        }
    }
}
