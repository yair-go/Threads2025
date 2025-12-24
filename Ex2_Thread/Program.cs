namespace Ex2_Thread
{
    internal class Program
    {
        volatile static bool bContinue = true;
        private static void run(object obj)
        {
            while (bContinue)
            {
                Console.Write(obj);
                Thread.Sleep(1000);
            }
        }

        static void Main(string[] args)
        {
            Thread t1 = new Thread(run);
            t1.Start("A");

            Thread t2 = new Thread(run);
            t2.Start(100);

            //new Thread(run).Start();

            Thread.Sleep(15000);

            bContinue = false; //t2.Abort();

            Console.ReadKey();
        }
    }

}
//A100A100A100A100A100A100AAAAAAA
