using System.Diagnostics;

namespace Ex4_ThreadJoin
{
    internal class Program
    {
        static void Try(object i)
        {
            // This method takes 10 seconds to terminate.
            Thread.Sleep(8000*(int)i);
        }
        static void Main()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Console.WriteLine("Time: " + stopwatch.ElapsedMilliseconds);

            // Create an array of Thread references.
            Thread[] array = new Thread[4];

            for (int i = 0; i < array.Length; i++)
            {
                // Start the thread with a ThreadStart.
                array[i] = new Thread(Try);
                array[i].Start(i);
            }

            Console.WriteLine("Time: " + stopwatch.ElapsedMilliseconds);

            // Join all the threads.
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine("Waiting for thread " + i + " to finish...");
                array[i].Join(); //waits for the i'th thread
                Console.WriteLine("Time: " + stopwatch.ElapsedMilliseconds);
            }
            Console.WriteLine("DONE: {0}", stopwatch.ElapsedMilliseconds);
        }


    }
}
