
using System;
using System.Globalization;

Console.WriteLine("========================================");
Console.WriteLine("       SMART LOAN MANAGEMENT SYSTEM");
Console.WriteLine("========================================");

Console.WriteLine("\nEnter Customer Information:\n");

Console.Write("Application Date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full Name: ");
string fullName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Email: ");
string email = Console.ReadLine()!;

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment Start Date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(
    Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Monthly Net Income: ");
decimal monthlyIncome = decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly Living Expenses: ");
decimal livingExpenses = decimal.Parse(Console.ReadLine()!);

Console.Write("Existing Monthly Debt Payments: ");
decimal existingDebt = decimal.Parse(Console.ReadLine()!);

Console.Write("Requested Financing Amount: ");
decimal financingAmount = decimal.Parse(Console.ReadLine()!);

Console.Write("Duration in Months: ");
int duration = int.Parse(Console.ReadLine()!);

Console.Write("Annual Interest Rate: ");
decimal annualInterestRate = decimal.Parse(Console.ReadLine()!);

// CLEAN CUSTOMER INFORMATION

TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;

fullName = textInfo.ToTitleCase(fullName.Trim().ToLower());
email = email.Trim().ToLower();

string emailProvider = email.Substring(email.IndexOf('@') + 1);

// VALIDATION

string errorMessage = "";

if (nationalId.Length != 14 || !ulong.TryParse(nationalId, out _))
{
    errorMessage = "Error: National identification number must contain exactly 14 digits.";
}
else if (dateOfBirth > applicationDate)
{
    errorMessage = "Error: Date of birth cannot be in the future.";
}
else if (employmentStartDate > applicationDate)
{
    errorMessage = "Error: Employment start date cannot be in the future.";
}
else if (employmentStartDate < dateOfBirth)
{
    errorMessage = "Error: Employment start date cannot be earlier than the date of birth.";
}
else if (monthlyIncome <= 0)
{
    errorMessage = "Error: Monthly net income must be greater than zero.";
}
else if (livingExpenses < 0)
{
    errorMessage = "Error: Monthly living expenses cannot be negative.";
}
else if (existingDebt < 0)
{
    errorMessage = "Error: Existing monthly debt payments cannot be negative.";
}
else if (financingAmount <= 0)
{
    errorMessage = "Error: Requested financing amount must be greater than zero.";
}
else if (duration <= 0)
{
    errorMessage = "Error: Financing duration must be greater than zero.";
}
else if (annualInterestRate < 0)
{
    errorMessage = "Error: Annual interest rate cannot be negative.";
}

// RESULT

if (errorMessage != "")
{
    Console.WriteLine("\n" + errorMessage);
}
else
{
    // CUSTOMER INFORMATION

    int age = applicationDate.Year - dateOfBirth.Year;

    if (applicationDate.Month < dateOfBirth.Month ||
        (applicationDate.Month == dateOfBirth.Month &&
         applicationDate.Day < dateOfBirth.Day))
    {
        age--;
    }

    int employmentMonths =
        (applicationDate.Year - employmentStartDate.Year) * 12
        + applicationDate.Month - employmentStartDate.Month;

    if (applicationDate.Day < employmentStartDate.Day)
    {
        employmentMonths--;
    }

    string customerReference =
        "LN-" + applicationDate.ToString("yyyyMMdd")
        + "-" + nationalId.Substring(10, 4);

    string maskedNationalId =
        "**********" + nationalId.Substring(10, 4);

    Console.WriteLine("\n========================================");
    Console.WriteLine("       CUSTOMER INFORMATION");
    Console.WriteLine("========================================");

    Console.WriteLine("Customer Reference: " + customerReference);
    Console.WriteLine("Application Date: " + applicationDate.ToString("dd/MM/yyyy"));
    Console.WriteLine("Full Name: " + fullName);
    Console.WriteLine("National ID: " + maskedNationalId);
    Console.WriteLine("Email: " + email);
    Console.WriteLine("Email Provider: " + emailProvider);
    Console.WriteLine("Date of Birth: " + dateOfBirth.ToString("dd/MM/yyyy"));
    Console.WriteLine("Age: " + age + " years");
    Console.WriteLine("Employment Start Date: " + employmentStartDate.ToString("dd/MM/yyyy"));
    Console.WriteLine("Employment Duration: " + employmentMonths + " months");

    Console.WriteLine("\nCustomer information is valid.");

    // FINANCIAL ASSESSMENT

    decimal disposableIncome =
        monthlyIncome - livingExpenses - existingDebt;

    decimal currentDTI =
        (existingDebt / monthlyIncome) * 100;

    // FLAT INTEREST PLAN

    decimal flatInterest =
        financingAmount * annualInterestRate * duration / 1200m;

    decimal flatInstallment =
        Math.Round(
            (financingAmount + flatInterest) / duration,
            2,
            MidpointRounding.AwayFromZero);

    decimal flatTotalRepayment =
        financingAmount + flatInterest;

    // REDUCING BALANCE PLAN

    decimal monthlyRate = annualInterestRate / 1200m;

    decimal reducingInstallment;

    if (monthlyRate == 0)
    {
        reducingInstallment =
            Math.Round(
                financingAmount / duration,
                2,
                MidpointRounding.AwayFromZero);
    }
    else
    {
        decimal power = 1;

        for (int i = 0; i < duration; i++)
        {
            power *= (1 + monthlyRate);
        }

        reducingInstallment =
            Math.Round(
                financingAmount * monthlyRate * power / (power - 1),
                2,
                MidpointRounding.AwayFromZero);
    }

    // CALCULATE REDUCING BALANCE INTEREST

    decimal openingBalance = financingAmount;
    decimal totalReducingInterest = 0;

    for (int month = 1; month <= duration; month++)
    {
        decimal interest = Math.Round(
            openingBalance * monthlyRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal principal = reducingInstallment - interest;

        if (month == duration)
        {
            principal = openingBalance;
        }

        openingBalance -= principal;
        totalReducingInterest += interest;
    }

    decimal reducingTotalRepayment =
        financingAmount + totalReducingInterest;

    decimal costDifference =
        Math.Abs(flatTotalRepayment - reducingTotalRepayment);

    // UPDATED FINANCIAL ASSESSMENT

    decimal totalMonthlyDebt =
        existingDebt + reducingInstallment;

    decimal updatedDTI =
        (totalMonthlyDebt / monthlyIncome) * 100;

    decimal remainingIncome =
        monthlyIncome - livingExpenses - totalMonthlyDebt;

    // DISPLAY FINANCIAL ASSESSMENT

    Console.WriteLine("\n========================================");
    Console.WriteLine("       FINANCIAL ASSESSMENT");
    Console.WriteLine("========================================");

    Console.WriteLine("Disposable Income: " +
        disposableIncome.ToString("N2") + " EGP");

    Console.WriteLine("Current DTI: " +
        currentDTI.ToString("N2") + "%");

    Console.WriteLine("Reducing Balance Installment: " +
        reducingInstallment.ToString("N2") + " EGP");

    Console.WriteLine("Total Monthly Debt After Financing: " +
        totalMonthlyDebt.ToString("N2") + " EGP");

    Console.WriteLine("Updated DTI: " +
        updatedDTI.ToString("N2") + "%");

    Console.WriteLine("Remaining Monthly Income: " +
        remainingIncome.ToString("N2") + " EGP");

    // DISPLAY PLAN COMPARISON

    Console.WriteLine("\n========================================");
    Console.WriteLine("       FINANCING PLAN COMPARISON");
    Console.WriteLine("========================================");

    Console.WriteLine("\nFLAT INTEREST PLAN");

    Console.WriteLine("Monthly Installment: " +
        flatInstallment.ToString("N2") + " EGP");

    Console.WriteLine("Total Interest: " +
        Math.Round(flatInterest, 2, MidpointRounding.AwayFromZero).ToString("N2") + " EGP");

    Console.WriteLine("Total Repayment: " +
        Math.Round(flatTotalRepayment, 2, MidpointRounding.AwayFromZero).ToString("N2") + " EGP");

    Console.WriteLine("\nREDUCING BALANCE PLAN");

    Console.WriteLine("Monthly Installment: " +
        reducingInstallment.ToString("N2") + " EGP");

    Console.WriteLine("Total Interest: " +
        totalReducingInterest.ToString("N2") + " EGP");

    Console.WriteLine("Total Repayment: " +
        reducingTotalRepayment.ToString("N2") + " EGP");

    Console.WriteLine("\nDifference Between Plans: " +
        Math.Round(costDifference, 2, MidpointRounding.AwayFromZero).ToString("N2") + " EGP");

    if (flatTotalRepayment < reducingTotalRepayment)
    {
        Console.WriteLine("Lower Cost Plan: Flat Interest");
    }
    else if (reducingTotalRepayment < flatTotalRepayment)
    {
        Console.WriteLine("Lower Cost Plan: Reducing Balance");
    }
    else
    {
        Console.WriteLine("Both plans have the same total cost.");
    }
}
