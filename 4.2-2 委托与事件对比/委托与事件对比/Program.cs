using System;

namespace DelegateEventDemo
{
    class MyClass
    {
        // 定义委托（委托是一种类型安全的函数指针，可被理解为是“类”）
        public delegate void CompletedEventHandler();

        // 定义事件对象 WorkCompleted
        public event CompletedEventHandler WorkCompleted;

        // 定义委托对象 WorkCompletedDelegate
        public CompletedEventHandler WorkCompletedDelegate;

        public void CallDelegate()
        {
            // 触发委托
            if (WorkCompletedDelegate != null)
            {
                WorkCompletedDelegate();
            }
        }

        public void CallEvent()
        {
            // 触发事件
            if (WorkCompleted != null)
            {
                WorkCompleted();
            }
        }
    }

    class Program
    {
        // 定义3个事件测试方法
        static void TestEvent()
        {
            Console.WriteLine("test event");
        }
        static void TestEventA()
        {
            Console.WriteLine("test event A");
        }
        static void TestEventB()
        {
            Console.WriteLine("test event B");
        }

        // 定义3个委托测试方法
        static void TestDelegate()
        {
            Console.WriteLine("test delegate");
        }
        static void TestDelegateA()
        {
            Console.WriteLine("test delegate A");
        }
        static void TestDelegateB()
        {
            Console.WriteLine("test delegate B");
        }

        static void Main(string[] args)
        {

            MyClass myObject = new MyClass();

            Console.WriteLine("===== 测试委托 =====\n");
            myObject.WorkCompletedDelegate = new MyClass.CompletedEventHandler(TestDelegate);
            myObject.WorkCompletedDelegate += TestDelegateA;
            myObject.WorkCompletedDelegate += new MyClass.CompletedEventHandler(TestDelegateB);
            myObject.WorkCompletedDelegate -= TestDelegateB;
            Console.WriteLine("通过类成员方法在类内部调用委托：");
            myObject.CallDelegate();
            Console.WriteLine("在类外部调用委托：");
            myObject.WorkCompletedDelegate();


            Console.WriteLine("\n===== 测试事件 =====\n");
            // 取消注释会编译错误：事件不能在类外直接赋值
            // myObject.WorkCompleted = new MyClass.CompletedEventHandler(TestEvent);
            // 事件只能订阅
            myObject.WorkCompleted += new MyClass.CompletedEventHandler(TestEvent);
            myObject.WorkCompleted += TestEventA;
            myObject.WorkCompleted += new MyClass.CompletedEventHandler(TestEventB);
            myObject.WorkCompleted -= new MyClass.CompletedEventHandler(TestEventB);

            Console.WriteLine("通过类成员方法在类内部调用事件：");
            myObject.CallEvent();
            Console.WriteLine("在类外部调用事件：");
            // myObject.WorkCompleted(); // 取消注释会编译错误：事件不能在类外部直接调用

            Console.WriteLine("\n===== 测试结束 =====\n");

            Console.ReadKey(true);
        }
    }

}
