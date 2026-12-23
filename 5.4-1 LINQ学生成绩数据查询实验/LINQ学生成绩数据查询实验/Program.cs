using System;
using System.Collections.Generic;
using System.Linq;  // 引入 LINQ 核心扩展方法


namespace DataQueryBasedOnLINQ
{
    // 定义学生成绩实体类，用于存储数据源中的每个对象
    class StudentScore
    {
        public string Name { get; set; }
        public int Score { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("====== LINQ学生成绩数据查询实验 ======\n");
            // 初始化数据源
            List<StudentScore> scores = new List<StudentScore>
            {
                // 集合初始化器，添加六个学生对象
                new StudentScore { Name = "张三", Score = 85 },
                new StudentScore { Name = "李四", Score = 58 },
                new StudentScore { Name = "王五", Score = 92 },
                new StudentScore { Name = "赵六", Score = 74 },
                new StudentScore { Name = "孙七", Score = 45 },
                new StudentScore { Name = "周八", Score = 88 }
            };

            // 打印原始数据标题
            Console.WriteLine("--- 原始成绩 ---");
            foreach (var s in scores)
                Console.WriteLine($"{s.Name}\t{s.Score}");

            // 输出空行分隔
            Console.WriteLine();

            Console.WriteLine("--- 1. 及格学生（≥60）---");
            // 【查询语法】使用类似 SQL 结构定义查询，此时并未执行,延迟执行
            var passQuery = from s in scores
                                // where 子句，筛选条件（分数≥60）
                            where s.Score >= 60
                            // orderby 子句，按分数降序排序
                            orderby s.Score descending
                            // select 子句，投影为包含姓名和分数的匿名类型
                            select new { s.Name, s.Score };
            Console.WriteLine("查询语法结果（降序）：");
            // 遍历查询结果时，LINQ 才真正执行，延迟执行触发点
            foreach (var item in passQuery)
                Console.WriteLine($"{item.Name}\t{item.Score}");


            // 【方法语法】通过扩展方法链式调用，同样定义查询，延迟执行
            var passMethod = scores.Where(s => s.Score >= 60)
                                   .OrderBy(s => s.Score)
                                   .Select(s => new { s.Name, s.Score });
            Console.WriteLine("方法语法结果（升序）：");
            foreach (var item in passMethod)
                Console.WriteLine($"{item.Name}\t{item.Score}");


            Console.WriteLine("\n--- 2. 总分与平均分 ---");
            // 【查询语法 + 聚合函数】
            // 先获得分数序列，再调用 Sum等聚合函数，立即执行，返回具体数值
            int totalQuery = (from s in scores select s.Score).Sum();
            double avgQuery = (from s in scores select s.Score).Average();
            Console.WriteLine($"查询语法 → 总分：{totalQuery}，平均分：{avgQuery:F2}");

            // 【方法语法】
            // 直接对集合调用 Sum 扩展方法，传入分数选取 Lambda
            int totalMethod = scores.Sum(s => s.Score);
            double avgMethod = scores.Average(s => s.Score);
            Console.WriteLine($"方法语法 → 总分：{totalMethod}，平均分：{avgMethod:F2}");

            Console.WriteLine("\n--- 3. 分数段统计 ---");
            // 【查询语法】
            // 使用 let 子句定义临时变量 level 表示分数段，然后分组
            var groupQuery = from s in scores
                             // let 定义每个学生所属的等级（优秀/良好/及格/不及格）
                             let level = s.Score >= 90 ? "优秀" :
                                         s.Score >= 75 ? "良好" :
                                         s.Score >= 60 ? "及格" : "不及格"
                             // group by 按照等级分组，into g 将分组结果放入变量 g
                             group s by level into g
                             // 投影：组的键（等级）和该组的学生数量
                             select new { Level = g.Key, Count = g.Count() };
            Console.WriteLine("查询语法分组结果：");
            // 遍历分组结果（此时触发查询执行）
            foreach (var g in groupQuery)
                Console.WriteLine($"{g.Level}：{g.Count}人");

            // 【方法语法】
            // 直接调用 GroupBy 方法，参数是返回等级的函数，然后 Select 投影
            var groupMethod = scores.GroupBy(s => s.Score >= 90 ? "优秀" :
                                                  s.Score >= 75 ? "良好" :
                                                  s.Score >= 60 ? "及格" : "不及格")
                               // Select 将每个分组转换为匿名对象
                               .Select(g => new { Level = g.Key, Count = g.Count() });
            Console.WriteLine("\n方法语法分组结果（相同）：");
            // 遍历方法语法结果
            foreach (var g in groupMethod) 
                Console.WriteLine($"{g.Level}：{g.Count}人");

            Console.WriteLine("\n--- 4. 延迟执行 vs 立即执行 ---");
            // 【延迟查询】
            // 定义一个查询，筛选不及格学生姓名，此时没有执行（仅存储查询表达式）
            var deferred = from s in scores where s.Score < 60 select s.Name;
            // 提示查询尚未执行
            Console.WriteLine("延迟查询已定义，未执行。");

            // 修改数据源：添加一个不及格学生“吴九”（分数55）
            scores.Add(new StudentScore { Name = "吴九", Score = 55 }); 
            // 提示即将遍历
            Console.WriteLine("添加“吴九”(55分)后，遍历延迟查询：");
            // 开始遍历延迟查询，此时 LINQ 才真正执行，
            // 会基于当前数据源（包含吴九）进行筛选
            foreach (var name in deferred) 
                Console.WriteLine($"不及格学生：{name}");  // 包含吴九

            // 【立即执行】在查询后调用 ToList()，
            // 立即执行查询并将结果存为独立列表（快照）
            var immediate = (from s in scores where s.Score < 60 select s.Name).ToList();
            // 再次修改数据源：添加另一个不及格学生“郑十”（分数48）
            scores.Add(new StudentScore { Name = "郑十", Score = 48 });
            // 提示立即执行的结果不会受后续数据变更影响
            Console.WriteLine("\n立即执行(ToList)后，再添加“郑十”(48分)，列表结果：");
            // 遍历 immediate 列表，该列表在 ToList()
            // 时已经固定，不包含新添加的郑十
            foreach (var name in immediate) 
                Console.WriteLine($"不及格学生：{name}");  // 不包含郑十

            // 实验结束提示
            Console.WriteLine("\n===== 实验结束 =====");
        }

    }
}
