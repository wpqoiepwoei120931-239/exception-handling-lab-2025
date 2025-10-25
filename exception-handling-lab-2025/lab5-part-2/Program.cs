using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_part_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Password Complexity Checker");
            Console.WriteLine("===========================");
            Console.Write("Enter a password: ");

            string password = Console.ReadLine();

            try
            {
                ValidatePassword(password);

                Console.WriteLine("\nPassword is valid!");
                Console.WriteLine($"Your password '{password}' meets the complexity requirements.");
            }
            catch (PasswordComplexityException ex)
            {
                Console.WriteLine("\n*** Password Complexity Error ***");
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nAn unexpected error occurred.");
                Console.WriteLine($"Details: {ex.Message}");
            }

            Console.WriteLine("\nPress enter to exit...");
            Console.ReadLine();
        }

        static void ValidatePassword(string password)
        {
            if (password == null || password.Length < 8)
            {
                throw new PasswordComplexityException(
                    "Password must be at least 8 characters long.");
            }
        }
    }
}
