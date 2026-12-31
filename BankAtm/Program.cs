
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

        Console.WriteLine($"Wrong PIN! You have {attempts} attempts left.");

        if (attempts == 0)
        {
            Console.WriteLine("Access Denied! Your account is locked.");
        }
    }
}

if (isAuthenticated)
{
    decimal openingBalance = 15000;
    decimal balance = openingBalance;

    int choice = 0;

    decimal dailyWithdrawn = 0;
    decimal totalDeposited = 0;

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
                Console.Write("Enter number of notes: ");

                if (!int.TryParse(Console.ReadLine(), out int numberOfNotes)
                    || numberOfNotes <= 0)
                {
                    Console.WriteLine("Invalid number of notes!");
                    break;
                }

                decimal depositedAmount = 0;

                for (int i = 1; i <= numberOfNotes; i++)
                {
                    Console.Write($"Enter denomination of note {i} (100 or 200): ");

                    if (!int.TryParse(Console.ReadLine(), out int denomination))
                    {
                        Console.WriteLine("Invalid note! Rejected.");
                        continue;
                    }

                    if (denomination != 100 && denomination != 200)
                    {
                        Console.WriteLine("Only 100 and 200 EGP notes are accepted.");
                        continue;
                    }

                    if (depositedAmount + denomination > 20000)
                    {
                        Console.WriteLine("Deposit limit of 20000 EGP reached.");
                        break;
                    }

                    depositedAmount += denomination;
                    balance += denomination;
                    totalDeposited += denomination;

                    if (denomination == 200)
                    {
                        notes200++;
                    }
                    else
                    {
                        notes100++;
                    }

                    Console.WriteLine("Note accepted!");
                }

                if (depositedAmount == 0)
                {
                    Console.WriteLine("No deposit was made.");
                }
                else
                {
                    Console.WriteLine("\nDeposit completed!");
                    Console.WriteLine($"Deposited amount: {depositedAmount} EGP");
                }

                Console.WriteLine($"Current balance: {balance} EGP");

                break;

            case 4:
                Console.WriteLine("Thank you for using our ATM!");
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    Console.WriteLine("\n========== ATM SUMMARY ==========");
    Console.WriteLine($"Opening Balance: {openingBalance} EGP");
    Console.WriteLine($"Total Withdrawn: {dailyWithdrawn} EGP");
    Console.WriteLine($"Total Deposited: {totalDeposited} EGP");
    Console.WriteLine($"Final Balance: {balance} EGP");

    if (balance > openingBalance)
    {
        Console.WriteLine("Account Status: Increased");
    }
    else if (balance < openingBalance)
    {
        Console.WriteLine("Account Status: Decreased");
    }
    else
    {
        Console.WriteLine("Account Status: Unchanged");
    }

    Console.WriteLine("=================================");
}
