using System;
using System.Collections.Generic;
using System.Linq;

namespace FilterPrimeNumbersUsingLambda
{
    class Program
    {
        static void Main(string[] args)
        {
            // 创建1-100的整数集合
            List<int> numbers = Enumerable.Range(1, 100).ToList();

            // 使用Lambda表达式和LINQ筛选素数
            List<int> primes = numbers.Where( n =>
                n > 1 && Enumerable.Range(2, (int)Math.Sqrt(n) - 1)
                                   .All(i => n % i != 0)
            ).ToList();

            // 使用Lambda表达式输出所有素数
            Console.WriteLine("1-100之间的素数有：");
            primes.ForEach(p => Console.Write(p + " "));
            Console.WriteLine();
        }
    }
}   
