namespace Ex11_TaskRun
{
    class Program
    {
        static void PerformHeavyWork(string taskName, int delay)
        {
            Console.WriteLine($"{taskName} started.");
            Thread.Sleep(delay);// Simulate work
            Console.WriteLine($"{taskName} completed.");
        }

        static /*async Task*/ void Main(string[] args)
        {
            Console.WriteLine("Starting multiple tasks...");

            // Define multiple tasks
            Task task1 = Task.Run( () => PerformHeavyWork("Task 1", 2000) );
            Task task2 = Task.Run( () => PerformHeavyWork("Task 2", 3000)   );
            Task task3 = Task.Run( () => PerformHeavyWork("Task 3", 1000));

            Console.WriteLine("Main thread continues...");

            // Wait for all tasks to complete
            //await Task.WhenAll(task1, task2, task3);  //static async Task Main(string[] args)
            //<==>
            Task.WaitAll(task1, task2, task3); //static void Main(string[] args)

            Console.WriteLine("All tasks completed.");
        }
    }
}

/*
 Starting multiple tasks...
Main thread continues...
Task 3 started.
Task 2 started.
Task 1 started.
Task 3 completed.
Task 1 completed.
Task 2 completed.
All tasks completed.
 */ 