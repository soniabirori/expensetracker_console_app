using System;

class SimpleExpenseTracker
{
    static void Main()
    {
        Console.WriteLine("SIMPLE EXPENSE TRACKER");
        Console.WriteLine("-----------------");

        Console.Write("Enter your initial balance: ");
        double balance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter option (revenue, expense): ");
        string op = Console.ReadLine();

        Console.Write("Enter your amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        double result = 0;


        if (op == "revenue")
        {
            result = balance + amount;
        }
        else
        {
            result = balance - amount;
        }

        Console.WriteLine("New Balance: " + result);
    }
}