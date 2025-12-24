namespace Ex13_LockMutex
{
    internal class Program
    {
        private static int counter = 0;
        private static readonly object mutexObject = new object();

        static void IncrementCounter()
        {
            for (int i = 0; i < 500; i++)
            {
                lock (mutexObject)// Protected access
                {
                    int temp = counter; // Read
                    Thread.Sleep(1);    // Simulate delay
                    counter = temp + 1; // Write 
                    //Console.WriteLine($"{Thread.CurrentThread.Name}: counter: {counter}");
                }
            }
        }

        static void Main()
        {
            Thread t1 = new Thread(IncrementCounter);
            t1.Name = "First Thread";
            
            Thread t2 = new Thread(IncrementCounter);
            t2.Name = "Second Thread";

            t1.Start();
            t2.Start();

            Console.WriteLine("Waiting for the 2 threads to finish ...");
            t1.Join();
            t2.Join();

            Console.WriteLine($"Counter: {counter}"); // Correct and expected result
        }
    }
}