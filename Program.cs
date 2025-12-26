using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; // For Task , Task parrarel library TPL

namespace Course20_TaskClass
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Declare a Task variable to hold the reference of the async method
            Task<int> ResultTask = PerformeAsyncTask();

            //Do some other work if needed
            Console.WriteLine("Performe another thing...");

            int Result = await ResultTask; // Await the result of the async method

            //Display the result
            Console.WriteLine("The Result is: " + Result);

            Console.ReadKey();
        }

        static async Task<int> PerformeAsyncTask()
        {
            await Task.Delay(4000);
            return 24;
        }
    }
}
