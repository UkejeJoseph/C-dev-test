
using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            // Task 1: Declare and initialize user information
            string userName = "Ukeje joseph";
            int userAge = 20;
            bool User = true;

            Console.WriteLine($"User Name: {userName}");
            Console.WriteLine($"User Age: {userAge}");
            Console.WriteLine($"Admin Access: {User}");

            // Task 2: Check if a number is even or odd
            Console.Write("Please enter number: " );
            int Numberhere = Convert.ToInt32(Console.ReadLine());

        if (Numberhere % 2 == 0)
            {
                Console.WriteLine("This is an Even number.");
            }
            else
            {
                Console.WriteLine("This is an Odd number.");
            }

            // Task 3: Display numbers from 1 to 10
            Console.WriteLine("numbers from 1 to 10:");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }

            // Task 4: Work with an array and sum up its elements
            int[] numberArray = { 2, 4, 6, 8, 10 };
            int totalSum = 0;
            Console.WriteLine("Elements of the array are:");

            foreach (int num in numberArray)
            {
                Console.WriteLine(num);
                totalSum += num;
            }

            Console.WriteLine($"Total sum : {totalSum}");

            // Task 5: Greet the user with a personalized message
            GreetUser("Joseph");
        }

        // Task 5: 
        static void GreetUser(string userName)
        {
            Console.WriteLine($"Hello, {userName}! Welcome!");
        }
    }
