namespace Ex9_TaskReturn_AsyncAwait
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Main");

            // Call the asynchronous function for three different cities

            var task1 = GetWeatherForCity_Async_B("Jerusalem");
            Console.WriteLine("Main continues to execute while the asynchronous functions run...");

            var task2 = GetWeatherForCity_Async_B("Paris");
            Console.WriteLine("Main continues to execute while the asynchronous functions run...");

            var task3 = GetWeatherForCity_Async_B("New York");
            Console.WriteLine("Main continues to execute while the asynchronous functions run...");

            // Wait for all tasks to complete before exiting the program
            Task.WaitAll(task1, task2, task3);

            // Print the results of the tasks
            Console.WriteLine($"Weather in Jerusalem: {task1.Result}");
            Console.WriteLine($"Weather in Paris: {task2.Result}");
            Console.WriteLine($"Weather in New York: {task3.Result}");

            Console.WriteLine("All weather requests completed.");
            Console.WriteLine("Ending Main.");
        }

        // Asynchronous function to fetch weather for a given city
        static async Task<string> GetWeatherForCity_Async_B(string city)
        {
            Console.WriteLine($"GetWeatherForCity_Async_B started for city: {city}...");

            // wttr.in endpoint for weather information
            string url = $"https://wttr.in/{city}?format=%C+%t";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    Console.WriteLine($"Sending network request for {city}...");

                    // Perform asynchronous HTTP GET request
                    string response = await client.GetStringAsync(url);

                    Console.WriteLine($"Weather data received for {city}.");
                    return response;
                }
                catch (Exception ex)
                {
                    // Handle potential network errors
                    Console.WriteLine($"Error during network request for {city}: {ex.Message}");
                    return $"Error: {ex.Message}";
                }
            }
        }
    }
}
/*
Starting Main
GetWeatherForCity_Async_B started for city: Jerusalem...
Sending network request for Jerusalem...
Main continues to execute while the asynchronous functions run...
GetWeatherForCity_Async_B started for city: Paris...
Sending network request for Paris...
Main continues to execute while the asynchronous functions run...
GetWeatherForCity_Async_B started for city: New York...
Sending network request for New York...
Main continues to execute while the asynchronous functions run...
Weather data received for Jerusalem.
Weather data received for New York.
Weather data received for Paris.
Weather in Jerusalem: Clear + 12°C
Weather in Paris: Cloudy + 7°C
Weather in New York: Sunny - 7°C
All weather requests completed.
Ending Main.
 */