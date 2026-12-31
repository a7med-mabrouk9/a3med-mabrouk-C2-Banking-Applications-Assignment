
using System;
using System.Globalization;

Console.WriteLine("========================================");
Console.WriteLine("       SMART LOAN MANAGEMENT SYSTEM");
Console.WriteLine("========================================");

Console.WriteLine("\nEnter Customer Information:\n");

Console.Write("Application Date (DD/MM/YYYY): ");
DateTime applicationDate = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Full Name: ");
string fullName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Email: ");
string email = Console.ReadLine()!;

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime dateOfBirth = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

Console.Write("Employment Start Date (DD/MM/YYYY): ");
DateTime employmentStartDate = DateTime.ParseExact(Console.ReadLine()!, "dd/MM/yyyy", CultureInfo.InvariantCulture);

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

// MAIN RESULT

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

    flatInterest = Math.Round(
        flatInterest,
        2,
        MidpointRounding.AwayFromZero);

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

    // ABSOLUTE DIFFERENCES BETWEEN PLANS

    decimal installmentDifference =
        Math.Abs(flatInstallment - reducingInstallment);

    decimal interestDifference =
        Math.Abs(flatInterest - totalReducingInterest);

    decimal repaymentDifference =
        Math.Abs(flatTotalRepayment - reducingTotalRepayment);

    // UPDATED FINANCIAL ASSESSMENT

    decimal totalMonthlyDebt =
        existingDebt + reducingInstallment;

    decimal updatedDTI =
        (totalMonthlyDebt / monthlyIncome) * 100;

    decimal remainingIncome =
        monthlyIncome - livingExpenses - totalMonthlyDebt;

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

    // FINANCING PLAN COMPARISON

    Console.WriteLine("\n========================================");
    Console.WriteLine("       FINANCING PLAN COMPARISON");
    Console.WriteLine("========================================");

    Console.WriteLine("\nFLAT INTEREST PLAN");

    Console.WriteLine("Monthly Installment: " +
        flatInstallment.ToString("N2") + " EGP");

    Console.WriteLine("Total Interest: " +
        flatInterest.ToString("N2") + " EGP");

    Console.WriteLine("Total Repayment: " +
        flatTotalRepayment.ToString("N2") + " EGP");

    Console.WriteLine("\nREDUCING BALANCE PLAN");

    Console.WriteLine("Monthly Installment: " +
        reducingInstallment.ToString("N2") + " EGP");

    Console.WriteLine("Total Interest: " +
        totalReducingInterest.ToString("N2") + " EGP");

    Console.WriteLine("Total Repayment: " +
        reducingTotalRepayment.ToString("N2") + " EGP");

    Console.WriteLine("\nABSOLUTE DIFFERENCES BETWEEN PLANS");

    Console.WriteLine("Monthly Installment Difference: " +
        installmentDifference.ToString("N2") + " EGP");

    Console.WriteLine("Total Interest Difference: " +
        interestDifference.ToString("N2") + " EGP");

    Console.WriteLine("Total Repayment Difference: " +
        repaymentDifference.ToString("N2") + " EGP");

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

    // ELIGIBILITY ASSESSMENT

    Console.WriteLine("\n========================================");
    Console.WriteLine("       ELIGIBILITY ASSESSMENT");
    Console.WriteLine("========================================");

    bool ageEligible = age >= 21 && age <= 60;
    bool incomeEligible = monthlyIncome >= 5000;
    bool employmentEligible = employmentMonths >= 6;
    bool durationEligible = duration >= 6 && duration <= 60;
    bool amountEligible = financingAmount <= 500000;
    bool dtiEligible = updatedDTI <= 40;
    bool remainingIncomeEligible = remainingIncome >= 2000;

    int failedConditions = 0;

    if (!ageEligible) failedConditions++;
    if (!incomeEligible) failedConditions++;
    if (!employmentEligible) failedConditions++;
    if (!durationEligible) failedConditions++;
    if (!amountEligible) failedConditions++;
    if (!dtiEligible) failedConditions++;
    if (!remainingIncomeEligible) failedConditions++;

    Console.WriteLine("Age Requirement: " + (ageEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Monthly Income Requirement: " + (incomeEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Employment Duration Requirement: " + (employmentEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Financing Duration Requirement: " + (durationEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Financing Amount Requirement: " + (amountEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Updated DTI Requirement: " + (dtiEligible ? "PASSED" : "FAILED"));
    Console.WriteLine("Remaining Income Requirement: " + (remainingIncomeEligible ? "PASSED" : "FAILED"));

    // RISK ASSESSMENT

    string riskLevel;

    if (updatedDTI <= 20)
    {
        riskLevel = "Low Risk";
    }
    else if (updatedDTI <= 30)
    {
        riskLevel = "Medium Risk";
    }
    else if (updatedDTI <= 40)
    {
        riskLevel = "High Risk";
    }
    else
    {
        riskLevel = "Unacceptable Risk";
    }

    Console.WriteLine("\n========================================");
    Console.WriteLine("       RISK ASSESSMENT");
    Console.WriteLine("========================================");

    Console.WriteLine("Updated DTI: " + updatedDTI.ToString("N2") + "%");
    Console.WriteLine("Risk Level: " + riskLevel);

    // LOAN DECISION

    bool approved = failedConditions == 0;

    Console.WriteLine("\n========================================");
    Console.WriteLine("       LOAN DECISION");
    Console.WriteLine("========================================");

    if (approved)
    {
        Console.WriteLine("APPLICATION STATUS: APPROVED");
        Console.WriteLine("Congratulations! Your financing application has been approved.");
    }
    else
    {
        Console.WriteLine("APPLICATION STATUS: REJECTED");
        Console.WriteLine("Number of Failed Conditions: " + failedConditions);

        Console.WriteLine("\nReasons for Rejection:");

        if (!ageEligible)
            Console.WriteLine("- Customer age must be between 21 and 60 years.");

        if (!incomeEligible)
            Console.WriteLine("- Monthly net income must be at least 5,000.00 EGP.");

        if (!employmentEligible)
            Console.WriteLine("- Employment duration must be at least 6 completed months.");

        if (!durationEligible)
            Console.WriteLine("- Financing duration must be between 6 and 60 months.");

        if (!amountEligible)
            Console.WriteLine("- Requested financing amount must not exceed 500,000.00 EGP.");

        if (!dtiEligible)
            Console.WriteLine("- Updated debt-to-income ratio must not exceed 40.00%.");

        if (!remainingIncomeEligible)
            Console.WriteLine("- Remaining monthly income must be at least 2,000.00 EGP.");
    }

    // REPAYMENT SCHEDULE - APPROVED APPLICATIONS ONLY

    if (approved)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("       REPAYMENT SCHEDULE");
        Console.WriteLine("========================================");

        Console.WriteLine("Customer: " + fullName);
        Console.WriteLine("Customer Reference: " + customerReference);
        Console.WriteLine("Financing Amount: " + financingAmount.ToString("N2") + " EGP");
        Console.WriteLine("Annual Interest Rate: " + annualInterestRate.ToString("N2") + "%");
        Console.WriteLine("Duration: " + duration + " months");

        Console.WriteLine("\nMonth | Due Date   | Opening Balance | Payment | Interest | Principal | Closing Balance");
        Console.WriteLine("--------------------------------------------------------------------------------------");

        decimal balance = financingAmount;
        decimal scheduleTotalInterest = 0;
        decimal scheduleTotalPayments = 0;

        DateTime firstPaymentDate = applicationDate.AddMonths(1);
        DateTime finalPaymentDate = applicationDate.AddMonths(duration);

        for (int month = 1; month <= duration; month++)
        {
            DateTime dueDate = applicationDate.AddMonths(month);

            decimal opening = balance;

            decimal interest = Math.Round(
                opening * monthlyRate,
                2,
                MidpointRounding.AwayFromZero);

            decimal payment = reducingInstallment;
            decimal principal = payment - interest;

            if (month == duration)
            {
                principal = opening;
                payment = principal + interest;
            }

            decimal closing = opening - principal;

            if (closing < 0)
            {
                closing = 0;
            }

            balance = closing;

            scheduleTotalInterest += interest;
            scheduleTotalPayments += payment;

            Console.WriteLine(
                month.ToString().PadRight(5) + " | " +
                dueDate.ToString("dd/MM/yyyy").PadRight(10) + " | " +
                opening.ToString("N2").PadLeft(15) + " | " +
                payment.ToString("N2").PadLeft(9) + " | " +
                interest.ToString("N2").PadLeft(8) + " | " +
                principal.ToString("N2").PadLeft(9) + " | " +
                closing.ToString("N2").PadLeft(15));
        }

        Console.WriteLine("--------------------------------------------------------------------------------------");

        Console.WriteLine("Total Payments: " +
            scheduleTotalPayments.ToString("N2") + " EGP");

        Console.WriteLine("Total Interest: " +
            scheduleTotalInterest.ToString("N2") + " EGP");

        Console.WriteLine("Final Remaining Balance: " +
            balance.ToString("N2") + " EGP");

        // FINAL LOAN REPORT

        Console.WriteLine("\n========================================");
        Console.WriteLine("       FINAL LOAN REPORT");
        Console.WriteLine("========================================");

        Console.WriteLine("Customer Name: " + fullName);
        Console.WriteLine("Customer Reference: " + customerReference);
        Console.WriteLine("National ID: " + maskedNationalId);
        Console.WriteLine("Application Date: " + applicationDate.ToString("dd/MM/yyyy"));

        Console.WriteLine("Application Status: APPROVED");
        Console.WriteLine("Risk Level: " + riskLevel);

        Console.WriteLine("Financing Amount: " +
            financingAmount.ToString("N2") + " EGP");

        Console.WriteLine("Monthly Installment: " +
            reducingInstallment.ToString("N2") + " EGP");

        Console.WriteLine("Total Interest: " +
            scheduleTotalInterest.ToString("N2") + " EGP");

        Console.WriteLine("Total Repayment: " +
            scheduleTotalPayments.ToString("N2") + " EGP");

        Console.WriteLine("First Payment Date: " +
            firstPaymentDate.ToString("dd/MM/yyyy"));

        Console.WriteLine("Final Payment Date: " +
            finalPaymentDate.ToString("dd/MM/yyyy"));

        Console.WriteLine("Loan Balance After Final Payment: " +
            balance.ToString("N2") + " EGP");
    }
}
