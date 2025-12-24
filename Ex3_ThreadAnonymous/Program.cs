namespace Ex3_ThreadAnonymous
{
    internal class Program
    {
        volatile static bool bContinue = true;

        static void Main(string[] args)
        {
            //lambda expression for smaller thread methods             
            new Thread(
                () =>
                {
                    while (bContinue)
                    {
                        Console.WriteLine("I'm running on another thread!");
                        Thread.Sleep(1000);
                    }
                    Console.WriteLine("ByeBye anonymous Thread");
                }
                     ).Start();



            Console.WriteLine("Waiting the anonymous thread to Stop...");
            Thread.Sleep(6000);
            bContinue = false;

            Console.WriteLine("ByeBye Main Thread");
            Console.ReadKey();

        }
    }

}
