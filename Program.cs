using System;

namespace CSharpFundamentalsPart2
{
    class Program
    {
        static void Main(string[] args)
        {
            // ================= TASK 1 - Countdown Timer =================
            Console.WriteLine("===== Task 1: Countdown Timer =====");
            Console.Write("Enter a starting number: ");
            int startNumber = Convert.ToInt32(Console.ReadLine());

            for (int i = startNumber; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Liftoff!");
            Console.WriteLine();


            // ================= TASK 2 - Sum of Numbers 1 to N =================
            Console.WriteLine("===== Task 2: Sum of Numbers 1 to N =====");
            Console.Write("Enter a positive whole number N: ");
            int n2 = Convert.ToInt32(Console.ReadLine());

            int sum2 = 0;
            for (int i = 1; i <= n2; i++)
            {
                sum2 += i;
            }
            Console.WriteLine("Sum from 1 to " + n2 + " is: " + sum2);
            Console.WriteLine();


            // ================= TASK 3 - Multiplication Table =================
            Console.WriteLine("===== Task 3: Multiplication Table =====");
            Console.Write("Enter a number: ");
            int tableNumber = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(tableNumber + " x " + i + " = " + (tableNumber * i));
            }
            Console.WriteLine();


            // ================= TASK 4 - Password Retry =================
            Console.WriteLine("===== Task 4: Password Retry =====");
            string correctPassword = "Spark2026";
            Console.Write("Enter password: ");
            string enteredPassword = Console.ReadLine();

            while (enteredPassword != correctPassword)
            {
                Console.WriteLine("Incorrect password, try again");
                Console.Write("Enter password: ");
                enteredPassword = Console.ReadLine();
            }
            Console.WriteLine("Access Granted");
            Console.WriteLine();


            // ================= TASK 5 - Number Guessing Game =================
            Console.WriteLine("===== Task 5: Number Guessing Game =====");
            int secretNumber = 42;
            int guess;
            int attempts = 0;

            do
            {
                Console.Write("Guess the number: ");
                guess = Convert.ToInt32(Console.ReadLine());
                attempts++;

                if (guess > secretNumber)
                {
                    Console.WriteLine("Too high");
                }
                else if (guess < secretNumber)
                {
                    Console.WriteLine("Too low");
                }
                else
                {
                    Console.WriteLine("Correct! You guessed it in " + attempts + " attempts.");
                }

            } while (guess != secretNumber);
            Console.WriteLine();


            // ================= TASK 6 - Safe Division Calculator =================
            Console.WriteLine("===== Task 6: Safe Division Calculator =====");
            try
            {
                Console.Write("Enter the first number: ");
                double numerator = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter the second number: ");
                double denominator = Convert.ToDouble(Console.ReadLine());

                double result6 = numerator / denominator;

                if (double.IsInfinity(result6))
                {
                    throw new DivideByZeroException();
                }

                Console.WriteLine("Result: " + result6);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (Exception)
            {
                Console.WriteLine("Error: Please enter valid numbers.");
            }
            Console.WriteLine();


            // ================= TASK 7 - Repeating Menu with Exit Option =================
            Console.WriteLine("===== Task 7: Repeating Menu with Exit Option =====");
            bool exitMenu = false;

            while (!exitMenu)
            {
                Console.WriteLine("1) Say Hello");
                Console.WriteLine("2) Show Time-of-day Greeting");
                Console.WriteLine("3) Exit");
                Console.Write("Enter your choice: ");

                try
                {
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Hello!");
                            break;
                        case 2:
                            Console.WriteLine("Good day to you!");
                            break;
                        case 3:
                            exitMenu = true;
                            Console.WriteLine("Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice, please select 1, 2, or 3.");
                            break;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                }
            }
            Console.WriteLine();


            // ================= TASK 8 - Sum of Even Numbers Only =================
            Console.WriteLine("===== Task 8: Sum of Even Numbers Only =====");
            Console.Write("Enter a positive whole number N: ");
            int n8 = Convert.ToInt32(Console.ReadLine());

            int evenSum = 0;
            for (int i = 1; i <= n8; i++)
            {
                if (i % 2 == 0)
                {
                    evenSum += i;
                }
            }
            Console.WriteLine("Sum of even numbers from 1 to " + n8 + " is: " + evenSum);
            Console.WriteLine();


            // ================= TASK 9 - Validated Positive Number Input =================
            Console.WriteLine("===== Task 9: Validated Positive Number Input =====");
            int validNumber = 0;
            bool isValid = false;

            do
            {
                try
                {
                    Console.Write("Enter a positive whole number: ");
                    validNumber = Convert.ToInt32(Console.ReadLine());

                    if (validNumber <= 0)
                    {
                        Console.WriteLine("Number must be positive, try again.");
                    }
                    else
                    {
                        isValid = true;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input, please enter a valid whole number.");
                }

            } while (!isValid);

            int sum9 = 0;
            for (int i = 1; i <= validNumber; i++)
            {
                sum9 += i;
            }
            Console.WriteLine("Sum from 1 to " + validNumber + " is: " + sum9);
            Console.WriteLine();


            // ================= TASK 10 - Simple ATM Simulation =================
            Console.WriteLine("===== Task 10: Simple ATM Simulation =====");
            int correctPin = 1234;
            double balance = 100.000;
            bool pinCorrect = false;

            for (int attemptCount = 1; attemptCount <= 3; attemptCount++)
            {
                try
                {
                    Console.Write("Enter your PIN: ");
                    int enteredPin = Convert.ToInt32(Console.ReadLine());

                    if (enteredPin == correctPin)
                    {
                        pinCorrect = true;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Incorrect PIN. Attempts remaining: " + (3 - attemptCount));
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Attempts remaining: " + (3 - attemptCount));
                }
            }

            if (!pinCorrect)
            {
                Console.WriteLine("Card Blocked");
            }
            else
            {
                Console.WriteLine("PIN Accepted. Welcome!");
                bool exitAtm = false;

                while (!exitAtm)
                {
                    Console.WriteLine("1) Deposit");
                    Console.WriteLine("2) Withdraw");
                    Console.WriteLine("3) Check Balance");
                    Console.WriteLine("4) Exit");
                    Console.Write("Enter your choice: ");

                    try
                    {
                        int atmChoice = Convert.ToInt32(Console.ReadLine());

                        switch (atmChoice)
                        {
                            case 1:
                                try
                                {
                                    Console.Write("Enter deposit amount: ");
                                    double depositAmount = Convert.ToDouble(Console.ReadLine());

                                    if (depositAmount < 0)
                                    {
                                        Console.WriteLine("Deposit amount cannot be negative.");
                                    }
                                    else
                                    {
                                        balance += depositAmount;
                                        Console.WriteLine("Deposit successful. New balance: " + balance + " OMR");
                                    }
                                }
                                catch (Exception)
                                {
                                    Console.WriteLine("Invalid amount entered.");
                                }
                                break;

                            case 2:
                                try
                                {
                                    Console.Write("Enter withdrawal amount: ");
                                    double withdrawAmount = Convert.ToDouble(Console.ReadLine());

                                    if (withdrawAmount < 0)
                                    {
                                        Console.WriteLine("Withdrawal amount cannot be negative.");
                                    }
                                    else if (withdrawAmount > balance)
                                    {
                                        Console.WriteLine("Insufficient funds.");
                                    }
                                    else
                                    {
                                        balance -= withdrawAmount;
                                        Console.WriteLine("Withdrawal successful. New balance: " + balance + " OMR");
                                    }
                                }
                                catch (Exception)
                                {
                                    Console.WriteLine("Invalid amount entered.");
                                }
                                break;

                            case 3:
                                Console.WriteLine("Current balance: " + balance + " OMR");
                                break;

                            case 4:
                                exitAtm = true;
                                Console.WriteLine("Thank you for using the ATM. Goodbye!");
                                break;

                            default:
                                Console.WriteLine("Invalid choice, please select 1-4.");
                                break;
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Error: Please enter a valid number.");
                    }
                }
            }
            Console.WriteLine();

            Console.WriteLine("All tasks completed. Press any key to exit.");
            Console.ReadKey();
        }
    }
}