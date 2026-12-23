using System; 

namespace StringBasicExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. 创建固定字符串和用户输入字符串
            string baseStr = "ZhangSan"; 
            Console.Write("请输入一个名字："); 
            string inputStr = Console.ReadLine(); 

            // 2. 不区分大小写比较两个字符串是否相等
            bool isEqual = baseStr.Equals(inputStr, StringComparison.OrdinalIgnoreCase); 
            string compareResult = isEqual ? "相等" : "不相等"; 

            // 3. 查找输入的字符串中首次出现'a'的位置（不区分大小写）
            int aIndex = inputStr.IndexOf('a', StringComparison.OrdinalIgnoreCase); 
            string findResult = aIndex != -1 ? 
                $"字符'a'首次出现位置{aIndex}" : "未包含字符'a'"; 

            // 4. 提取输入的字符串的前2个字符作为子串（子串提取）
            string subStr = inputStr.Length >= 2 ? inputStr.Substring(0, 2) : inputStr; 

            // 5. 在提取的子串末尾插入"_study"（字符串插入）
            string insertStr = subStr.Insert(subStr.Length, "_study"); 

            // 6. 将提取的字串中的小写's'替换为大写'S'（字符串替换）
            string replaceStr = insertStr.Replace('s', 'S'); 

            // 7. 格式化输出所有结果（字符串格式化输出）
            string finalOutput = string.Format($"{inputStr}与'ZhangSan'" +
                $"比较结果（不区分大小写）：{compareResult}");
            // 输出格式化后的结果
            Console.WriteLine(finalOutput);
            finalOutput = string.Format($"查找结果：{findResult} \n" +
                $"提取的子串最终显示结果为：{replaceStr}");
            Console.WriteLine(finalOutput); 

        }
    }
}