using System.Text;
using System.Text.Json;

namespace JSONSerializationofStudentClass
{
    /// <summary>
    /// JsonSerializationHelper 提供常用的 
    /// JSON 序列化/反序列化 与 文件读写方法。
    /// </summary>
    public static class JsonSerializationHelper
    {
        /// <summary>
        /// 对象序列化为 JSON 字符串
        /// （若不传入 options 则使用默认选项并启用格式化输出）。
        /// </summary>
        public static string Serialize<T>(T obj, 
            JsonSerializerOptions? options = null)
        {
            if (options == null)
            {
                options = new JsonSerializerOptions { WriteIndented = true };

            }

            return JsonSerializer.Serialize(obj, options);
        }

        /// <summary>
        /// JSON 字符串反序列化为对象。
        /// </summary>
        public static T Deserialize<T>(string json, 
            JsonSerializerOptions? options = null)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new ArgumentException("json 字符串为空。", nameof(json));
            }

            return JsonSerializer.Deserialize<T>(json, options);
        }

        /// <summary>
        /// 将 JSON 字符串保存到文件（覆盖写入），使用 UTF-8 编码。
        /// </summary>
        public static void WriteToFile(string path, string json)
        {
            if (string.IsNullOrEmpty(path)) 
                throw new ArgumentException("path 不能为空。", nameof(path));
            if (json == null) 
                throw new ArgumentNullException(nameof(json));

            File.WriteAllText(path, json, Encoding.UTF8);
        }

        /// <summary>
        /// 从文件读取 JSON 字符串（使用 UTF-8 编码）。
        /// </summary>
        public static string ReadFromFile(string path)
        {
            if (string.IsNullOrEmpty(path)) 
                throw new ArgumentException("path 不能为空。", nameof(path));
            if (!File.Exists(path)) 
                throw new FileNotFoundException("指定文件未找到。", path);

            return File.ReadAllText(path, Encoding.UTF8);
        }

        /// <summary>
        /// 便利方法：将对象序列化并写入文件。
        /// </summary>
        public static void SaveObjectToFile<T>(T obj, string path, 
            JsonSerializerOptions? options = null)
        {
            var json = Serialize(obj, options);
            WriteToFile(path, json);
        }

        /// <summary>
        /// 便利方法：从文件读取 JSON 并反序列化为对象。
        /// </summary>
        public static T LoadObjectFromFile<T>(string path, 
            JsonSerializerOptions? options = null)
        {
            var json = ReadFromFile(path);
            return Deserialize<T>(json, options);
        }
    }
}