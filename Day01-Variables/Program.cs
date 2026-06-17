// Day 1: Ledger Calculator (C# Variables, Types, and safe parsing)

// 1. Declare variables
string customerName = "Altaf";
decimal currentBalance = 1000.00m; // The 'm' suffix specifies it as a decimal type

Console.WriteLine($"--- Welcome to .NET Bank, {customerName}! ---");
Console.WriteLine($"Your starting balance is: ${currentBalance}");

// 2. Prompt for transaction amount
Console.Write("\nEnter transaction amount (positive to deposit, negative to withdraw): ");
string? input = Console.ReadLine();

// 3. Securely Parse the input string to decimal
// decimal.TryParse returns true if successful and outputs the parsed number, or false if it fails.
if (decimal.TryParse(input, out decimal transactionAmount))
{
    // 4. Calculate new balance
    currentBalance += transactionAmount;
    
    Console.WriteLine("\n--- Transaction Successful ---");
    Console.WriteLine($"Transaction processed: ${transactionAmount}");
    Console.WriteLine($"Your new balance is: ${currentBalance}");
}
else
{
    Console.WriteLine("\n❌ Transaction Failed: Invalid amount entered. Please enter a valid number.");
}

// Console.WriteLine("Hello, World!");
