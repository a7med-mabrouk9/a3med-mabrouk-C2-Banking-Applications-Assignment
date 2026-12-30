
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
                Console.WriteLine("Withdraw service will be added next.");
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
