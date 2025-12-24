namespace Ex10_Sync_NetworkRequest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting Main");

            // Call the synchronous function for three different cities
            GetWeatherForCity_Sync_C("Jerusalem");
            Console.WriteLine("Main continues to execute...");

            GetWeatherForCity_Sync_C("Paris");
            Console.WriteLine("Main continues to execute...");

            GetWeatherForCity_Sync_C("New York");
            Console.WriteLine("Main continues to execute...");

            Console.WriteLine("All weather requests completed.");
            Console.WriteLine("Ending Main.");
        }

        // Synchronous function to fetch weather for a given city
        static void GetWeatherForCity_Sync_C(string city)
        {
            Console.WriteLine($"GetWeatherForCity_Sync_C started for city: {city}...");

            // wttr.in endpoint for weather information
            string url = $"https://wttr.in/{city}?format=%C+%t";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    Console.WriteLine($"Sending network request for {city}...");

                    // Perform synchronous HTTP GET request
                    HttpResponseMessage response = client.GetAsync(url).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine($"Weather in {city}: {responseBody}");
                    }
                    else
                    {
                        Console.WriteLine($"Error: {response.StatusCode}");
                        string errorDetails = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine($"Error details for {city}: {errorDetails}");
                    }
                }
                catch (Exception ex)
                {
                    // Handle potential network errors
                    Console.WriteLine($"Error during network request for {city}: {ex.Message}");
                }
            }

            Console.WriteLine($"GetWeatherForCity_Sync_C finished for city: {city}!");
        }
    }
}

/*
Starting Main
GetWeatherForCity_Sync_C started for city: Jerusalem...
Sending network request for Jerusalem...
Weather in Jerusalem: Clear +12°C
GetWeatherForCity_Sync_C finished for city: Jerusalem!
Main continues to execute...
GetWeatherForCity_Sync_C started for city: Paris...
Sending network request for Paris...
Weather in Paris: Cloudy +7°C
GetWeatherForCity_Sync_C finished for city: Paris!
Main continues to execute...
GetWeatherForCity_Sync_C started for city: New York...
Sending network request for New York...
Weather in New York: Sunny -7°C
GetWeatherForCity_Sync_C finished for city: New York!
Main continues to execute...
All weather requests completed.
Ending Main.
 */

