namespace Ex1_Thread
{
    internal class Program
    {
        volatile static bool bContinue = true;
        private static void Second()
        {
            while (bContinue)
            {
                Console.WriteLine(Thread.CurrentThread.Name);
                Thread.Sleep(1000);
            }
            Console.WriteLine("Bye Bye from " + Thread.CurrentThread.Name);
        }
        static void Main(string[] args)
        {
            Thread.CurrentThread.Name = "Main Thread";
            Thread t1 = new Thread(Second);

            t1.Name = "Second Thread";
            t1.Start();
            
            Console.WriteLine("***** Main Thread continue ******");
            Console.WriteLine("Stop the Second Thread? (Y/N)");
            string answer = Console.ReadLine();
            while (answer != "Y")
            {
                Thread.Sleep(2000);
                Console.WriteLine("Stop the Second Thread? (Y/N)");
                answer = Console.ReadLine();
            }

            //t1.Abort(); //עצירה בצורה מפורשת וכוחנית לא נתמכת יותר
            bContinue = false; // בצורה חיננית ורכה עצירה
            Thread.Sleep(5000);
            Console.WriteLine("Bye Bye from " + Thread.CurrentThread.Name);

            //t1.Start(); //exception!! cannot Start same thread object twice. even if it already stopped!!!
            Console.ReadKey();
        }
    }

}

/*
***** Main Thread continue ******
Stop the Second Thread? (Y/N)
Second Thread
Second Thread
Second Thread
Second Thread
Second Thread
Second Thread
N
Second Thread
Second Thread
Stop the Second Thread? (Y/N)
Second Thread
Second Thread
Second Thread
Second Thread
Second Thread
Y
Bye Bye from Second Thread
Bye Bye from Main Thread 
 */