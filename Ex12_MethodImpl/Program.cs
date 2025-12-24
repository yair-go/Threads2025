using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Ex12_MethodImpl
{
    //class Example
    //{
    //    [MethodImpl(MethodImplOptions.Synchronized)]
    //    public void InstanceMethodSynchronized()
    //    {
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is in InstanceMethod.");
    //        Thread.Sleep(1000); // Simulate work
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is leaving InstanceMethod.");
    //    }
    //    public void InstanceMethodNonSynchronized()
    //    {
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is in NonSynchronizedMethod.");
    //        Thread.Sleep(2000); // Simulate work
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is leaving NonSynchronizedMethod.");
    //    }

    //    [MethodImpl(MethodImplOptions.Synchronized)]
    //    public static void StaticMethod()
    //    {
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is in StaticMethod.");
    //        Thread.Sleep(1000); // Simulate work
    //        Console.WriteLine($"{Thread.CurrentThread.Name} is leaving StaticMethod.");
    //    }
    //}

    class Program
    {
        //static void run(object obj)
        //{
        //    for (int i = 0; i < 3; i++)
        //    {
        //        (obj as Example)?.InstanceMethodSynchronized();
        //        (obj as Example)?.InstanceMethodNonSynchronized();
        //        Thread.Sleep(1000);
        //    }
        //}
        
        static void Main()
        {
            //Thread.CurrentThread.Name = "Main Thread";
            //Example obj1 = new Example();

            //Thread t = new Thread(run!);
            //t.Name = "Second Thread";
            //t.Start(obj1);

            //for (int i = 0; i < 3; i++)
            //{
            //    obj1.InstanceMethodSynchronized();
            //    obj1.InstanceMethodNonSynchronized();
            //    Thread.Sleep(1000);
            //}
        }
    }

}
