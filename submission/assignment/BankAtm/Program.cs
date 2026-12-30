
int correctPin = 1234;
int attempts = 3;
bool isAuthenticated = false;

while (attempts > 0 && !isAuthenticated)
{
    Console.Write("Enter your PIN: ");
    string? input = Console.ReadLine();

    if (int.TryParse(input, out int enteredPin) && enteredPin == correctPin)
    {
        Console.WriteLine("Login successful!");
        isAuthenticated = true;
    }
    else
    {
        attempts--;

        if (attempts > 0)
        {
            Console.WriteLine($"Wrong PIN! You have {attempts} attempts left.");
        }
        else
        {
            Console.WriteLine("Access Denied! Your account is locked.");
        }
    }
}

if (isAuthenticated)
{
    decimal balance = 15000;
    int choice = 0;

    int dailyWithdrawn = 0;
    int notes200 = 20;
    int notes100 = 30;

    while (choice != 4)
    {
        Console.WriteLine("\n===== BANK ATM =====");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Withdraw Cash");
        Console.WriteLine("3. Deposit Cash");
        Console.WriteLine("4. Exit");

        Console.Write("Choose: ");

        if (!int.TryParse(Console.ReadLine(), out choice))
        {
            Console.WriteLine("Invalid choice!");
            choice = 0;
            continue;
        }

        switch (choice)
        {
            case 1:
                Console.WriteLine($"Your balance is: {balance} EGP");
                break;

            case 2:
                Console.Write("Enter withdrawal amount: ");

                if (!int.TryParse(Console.ReadLine(), out int amount))
                {
                    Console.WriteLine("Invalid amount!");
                    break;
                }

                if (amount < 100 || amount > 5000)
                {
                    Console.WriteLine("Amount must be between 100 and 5000 EGP.");
                    break;
                }

                if (amount % 100 != 0)
                {
                    Console.WriteLine("Amount must be a multiple of 100.");
                    break;
                }

                if (amount > balance)
                {
                    Console.WriteLine("Insufficient account balance!");
                    break;
                }

                if (dailyWithdrawn + amount > 10000)
                {
                    Console.WriteLine("Daily withdrawal limit exceeded!");
                    break;
                }

                int required200 = Math.Min(amount / 200, notes200);
                int remaining = amount - (required200 * 200);
                int required100 = remaining / 100;

                if (required100 > notes100)
                {
                    Console.WriteLine("ATM cannot dispense the exact amount.");
                    break;
                }

                balance -= amount;
                dailyWithdrawn += amount;
                notes200 -= required200;
                notes100 -= required100;

                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine($"200 EGP notes: {required200}");
                Console.WriteLine($"100 EGP notes: {required100}");
                Console.WriteLine($"Remaining balance: {balance} EGP");

                break;

            case 3:
                Console.WriteLine("Deposit service will be added next.");
                break;

            case 4:
                Console.WriteLine("Thank you for using our ATM!");
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }
}
