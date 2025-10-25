using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_part_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exception caughtException = null;

            if (args.Length != 2)
            {
                Console.WriteLine("Usage: lab5-part-1.exe <number1> <number2>");
                Console.WriteLine("Press enter to continue...");
                Console.ReadLine();
                return;
            }

            try
            {
                double num1 = double.Parse(args[0]);
                double num2 = double.Parse(args[1]);

                double result = num1 / num2;

                Console.WriteLine($"{num1} / {num2} = {result}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error: One or both arguments are not valid numbers.");
                Console.WriteLine($"Details: {ex.Message}");
                caughtException = ex;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error: Cannot divide by zero!");
                Console.WriteLine($"Details: {ex.Message}");
                caughtException = ex;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred.");
                Console.WriteLine($"Details: {ex.Message}");
                caughtException = ex;
            }
            finally
            {
                LogToEventViewer(caughtException);
            }

            Console.WriteLine("\nPress enter to exit...");
            Console.ReadLine();
        }

        static void LogToEventViewer(Exception ex)
        {
            try
            {
                string source = "lab5-part-1";
                string logName = "Application";

                if (!EventLog.SourceExists(source))
                {
                    EventLog.CreateEventSource(source, logName);
                    Console.WriteLine("\nEvent source created. Please restart the application with Administrator rights.");
                    return;
                }

                string message = ex != null
                    ? $"Error: {ex.Message}\nStackTrace: {ex.StackTrace}"
                    : "Division operation completed successfully";

                EventLogEntryType entryType = ex != null
                    ? EventLogEntryType.Error
                    : EventLogEntryType.Information;

               
                EventLog.WriteEntry(source, message, entryType, 101);

                Console.WriteLine("\nEvent logged to Event Viewer successfully.");
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"\nError writing to event log: {logEx.Message}");
                Console.WriteLine("Note: You may need to run as Administrator to write to Event Log.");
            }
        }
    }
}
