using System;
using System.Data;
using System.Threading;
using System.Timers;

namespace AlarmClockDemo
{
    // 1. 定义闹钟事件参数类
    public class AlarmEventArgs : EventArgs
    {
        public string AlarmName { get; set; }
        public DateTime RingTime { get; set; }
        public string Message { get; set; }

        public AlarmEventArgs(string name, DateTime ringTime, string message)
        {
            AlarmName = name;
            RingTime = ringTime;
            Message = message;
        }
    }

    // 2. 闹钟类（事件发布者）
    public class AlarmClock
    {
        // 声明事件 - 使用标准EventHandler委托
        public event EventHandler<AlarmEventArgs> Ring;

        // 闹钟属性
        public string Name { get; set; }
        public DateTime Time { get; private set; }
        public bool IsEnabled { get; private set; }

        private System.Timers.Timer timer;

        public AlarmClock(string name)
        {
            Name = name;
            IsEnabled = false;
        }

        // 设置闹钟时间
        public void SetAlarm(DateTime time)
        {
            Time = time;
            Console.WriteLine($"[{Name}] 闹钟已设定: {time:HH:mm:ss}");
        }

        // 启动闹钟
        public void Start()
        {
            if (IsEnabled) return;

            IsEnabled = true;

            // 创建定时器，每秒检查一次
            timer = new System.Timers.Timer(1000);
            // 设置事件处理方法, Elapsed事件触发时调用CheckAlarm方法
            // 在线程池线程上执行Elapsed事件处理程序，不在当前线程上执行
            timer.Elapsed += CheckAlarm;
            // 定时器自动重启
            timer.AutoReset = true;
            timer.Enabled = true;

            Console.WriteLine($"[{Name}] 闹钟已启动，等待中...");
        }

        // 停止闹钟
        public void Stop()
        {
            if (!IsEnabled) return;

            IsEnabled = false;
            // ?. 表示如果timer不为null，则执行timer.Stop()
            timer?.Stop();
            timer?.Dispose();
            timer = null;

            Console.WriteLine($"[{Name}] 闹钟已停止");
        }

        // 检查闹钟时间
        // Elapsed事件处理方法是在定时器线程池线程上执行的，所以需要注意线程安全
        private void CheckAlarm(object sender, ElapsedEventArgs e)
        {
            // 只检查一次，触发后自动停止
            if (IsEnabled && DateTime.Now >= Time)
            {
                Stop();  // 停止定时器
                OnRing(); // 触发事件
            }
        }

        // 受保护的触发方法
        protected virtual void OnRing()
        {
            if (Ring != null)
            {
                AlarmEventArgs args = new AlarmEventArgs(Name, DateTime.Now, $"{Name}时间到！");
                Ring(this, args);
            }
        }
    }

    // 3. 人（事件订阅者）
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        // 订阅事件
        public void Subscribe(AlarmClock clock)
        {
            clock.Ring += WakeUp;
        }

        // 响应事件
        private void WakeUp(object sender, AlarmEventArgs e)
        {
            Console.WriteLine($"[{Name}] 叮叮叮！{e.AlarmName}响了：{e.Message}");
            Console.WriteLine($"[{Name}] 啊～起床了！现在时间是 {DateTime.Now:HH:mm:ss}");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== 模拟闹钟事件 =====\n");

            // 创建闹钟
            AlarmClock clock = new AlarmClock("起床闹钟");

            // 创建订阅者
            Person person = new Person("张三");

            // 订阅事件
            person.Subscribe(clock);

            // 设置10秒后响铃
            DateTime alarmTime = DateTime.Now.AddSeconds(10);
            clock.SetAlarm(alarmTime);

            Console.WriteLine($"当前时间: {DateTime.Now:HH:mm:ss}");
            Console.WriteLine($"闹钟时间: {alarmTime:HH:mm:ss}\n");

            // 启动闹钟
            clock.Start();

            // 主线程等待
            Console.WriteLine("\n主线程继续做其他事情...");

            for (int i = 0; i < 15; i++)
            {
                // 模拟主线程工作，在这期间闹钟事件会触发
                Thread.Sleep(1000);
                Console.WriteLine($"  主线程工作中... {DateTime.Now:HH:mm:ss}");
            }

            Console.WriteLine("\n===== 程序结束 =====");

            Console.ReadKey();
        }
    }
}
