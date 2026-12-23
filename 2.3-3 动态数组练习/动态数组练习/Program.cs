using System;
using System.Collections.Generic;

namespace DynamicArrayExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. 预先添加三位学生
            List<string> students = new List<string> { "张三丰", "李四", "王五" };

            // 2. 显示学生名册
            Console.WriteLine("-------学生名册管理系统-------");
            Console.WriteLine($"当前学生名册({students.Count}人):");
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"{i}: {students[i]}");
            }

            // 3. 循环处理功能
            while (true)
            {
                // 显示菜单
                Console.Write("\n请选择功能序号，1添加 2删除 3插入 4显示 5统计 0退出: ");

                string cmd = Console.ReadLine();

                // 退出
                if (cmd == "0") break;

                switch (cmd)
                {
                    case "1": // 添加学生
                        Console.Write("输入学生姓名: ");
                        // 空检查，Trim()去除首尾空格
                        // “?.”是空条件访问运算符
                        string nameToAdd = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(nameToAdd))
                            students.Add(nameToAdd);
                        break;

                    case "2": // 删除学生
                        Console.Write("输入索引(0开始): ");
                        if (int.TryParse(Console.ReadLine(), out int delIdx) 
                            && delIdx >= 0 && delIdx < students.Count)
                            students.RemoveAt(delIdx);
                        break;

                    case "3": // 插入学生
                        Console.Write("输入插入索引(0开始): ");
                        if (int.TryParse(Console.ReadLine(), out int insIdx))
                        {
                            if (insIdx >= 0 && insIdx <= students.Count)
                            {
                                Console.Write("输入学生姓名: ");
                                string nameToInsert = Console.ReadLine()?.Trim();
                                if (!string.IsNullOrEmpty(nameToInsert))
                                    students.Insert(insIdx, nameToInsert);
                            }
                        }
                        break;

                    case "4": // 显示名册
                        Console.WriteLine($"当前学生名册({students.Count}人):");
                        for (int i = 0; i < students.Count; i++)
                        {
                            Console.WriteLine($"{i}: {students[i]}");
                        }
                        break;

                    case "5": // 统计人数
                        if (students.Count > 0)
                        {
                            int total = students.Count;
                            Console.WriteLine($"总人数: {total}");
                        }
                        break;
                }
            }
        }
    }
}
