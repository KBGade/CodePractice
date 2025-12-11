using System;
using CodingPractice.Helpers;
using CodingPractice.Interface;
using CodingPractice.Questions.Arrays;
using CodingPractice.Questions.SystemDesign;
using CodingPractice.Questions.AdvancedDesign;



namespace CodingPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            #region SampleCode
            Console.WriteLine("==========Coding Practice Runner====");
            //ICodingQuestion question = new SecondLargest();
            //question.Execute();

            // ICodingQuestion finduplicate = new FindDuplicate();


            // using (ConsoleHelper.MeasureTime("Duplicates"))
            // {
            //     finduplicate.Execute();
            // }
            //ICodingQuestion minMaxInArray = new MinMaxInArray();
            //minMaxInArray.Execute();
            //ICodingQuestion reversArrayinPlace = new ReversArrayInPlace();
            //reversArrayinPlace.Execute();
            //ICodingQuestion sortArray = new SortArray();
            //sortArray.Execute();
            //ICodingQuestion rotateArray = new RotateArrayLeftright();
            //rotateArray.Execute();

            //ICodingQuestion duplicateUsingDictionary = new FindDuplicateUsingDictionary();
            //duplicateUsingDictionary.Execute();
            #endregion
            #region SystemDesign

             while (true)
            {
                Console.Clear();
                Console.WriteLine("=== CodingPractice – System Design Questions ===");
                Console.WriteLine("1.  Q01 – In-memory cache with expiration");
                Console.WriteLine("2.  Q02 – File watcher for config reload");
                Console.WriteLine("3.  Q03 – Rate limiter per user");
                Console.WriteLine("4.  Q04 – Retry with exponential backoff");
                Console.WriteLine("5.  Q05 – In-memory event bus");
                Console.WriteLine("6.  Q06 – Middleware-style request/response logging");
                Console.WriteLine("7.  Q07 – Temp file cleaner");
                Console.WriteLine("8.  Q08 – Simple circuit breaker");
                Console.WriteLine("9.  Q09 – Singleton logger");
                Console.WriteLine("10. Q10 – Encrypted JSON config loader");
                Console.WriteLine("13. Q13   Saga Pattern (Order / Payment / Inventory)");
                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("A. Run ALL questions (1 → 10)");
                Console.WriteLine("0. Exit");
                Console.WriteLine("===============================================");
                Console.Write("Enter your choice: ");

                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                if (input == "0")
                    break;

                if (input.Equals("A", StringComparison.OrdinalIgnoreCase))
                {
                    RunAll();
                }
                else
                {
                    RunSingle(input);
                }

                Console.WriteLine();
                Console.WriteLine("------------------------------------------------");
                Console.WriteLine("Press any key to go back to menu...");
                Console.ReadKey();
            }

            #endregion
        }

        #region RunSingle
         private static void RunSingle(string input)
        {
            ICodingQuestion? question = input switch
            {
                "1"  => new Q01_InMemoryCacheQuestion(),
                "2"  => new Q02_FileWatcherConfigQuestion(),
                "3"  => new Q03_RateLimiterQuestion(),
                "4"  => new Q04_RetryWithBackoffQuestion(),
                "5"  => new Q05_EventBusQuestion(),
                "6"  => new Q06_RequestResponseLoggingQuestion(),
                "7"  => new Q07_TempFileCleanerQuestion(),
                "8"  => new Q08_CircuitBreakerQuestion(),
                "9"  => new Q09_SingletonLoggerQuestion(),
                "10" => new Q10_EncryptedConfigQuestion(),
                "13" => new Q13_SagaPatternQuestion(),
                _    => null
            };

            if (question == null)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.Clear();
            Console.WriteLine($"Running Question {input}...\n");

            try
            {
                question.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("An error occurred while running the question:");
                Console.WriteLine(ex);
            }
        }
        #endregion

        #region RunAll
         private static void RunAll()
        {
            Console.Clear();
            Console.WriteLine("Running ALL questions (1 → 10)...\n");

            ICodingQuestion[] allQuestions =
            {
                new Q01_InMemoryCacheQuestion(),
                new Q02_FileWatcherConfigQuestion(),
                new Q03_RateLimiterQuestion(),
                new Q04_RetryWithBackoffQuestion(),
                new Q05_EventBusQuestion(),
                new Q06_RequestResponseLoggingQuestion(),
                new Q07_TempFileCleanerQuestion(),
                new Q08_CircuitBreakerQuestion(),
                new Q09_SingletonLoggerQuestion(),
                new Q10_EncryptedConfigQuestion()
            };

            int index = 1;
            foreach (var q in allQuestions)
            {
                Console.WriteLine($"=== Running Question {index} ===");
                try
                {
                    q.Execute();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error:");
                    Console.WriteLine(ex);
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to continue to next question...");
                Console.ReadKey();
                Console.WriteLine();
                index++;
            }

            Console.WriteLine("All questions executed.");
        }
        #endregion
    }
}