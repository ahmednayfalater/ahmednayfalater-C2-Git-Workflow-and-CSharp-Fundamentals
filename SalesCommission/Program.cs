// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000;
decimal grossSales = 210000;
decimal returnedProducts = 6000;
decimal monthlyTarget = 120000;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = netSales / monthlyTarget * 100;

    decimal commissionRate = 0;
    if (targetAchievement >= 150)
    {
        commissionRate = 8;
    }
    else if (targetAchievement >= 100)
    {
        commissionRate = 5;
    }
    else if (targetAchievement >= 50)
    {
        commissionRate = 2;
    }

    decimal originalCommission = netSales * commissionRate / 100;

    decimal returnRate = 0;
    if (grossSales > 0)
    {
        returnRate = returnedProducts / grossSales * 100;
    }

    decimal commissionDeduction = 0;
    if (returnRate > 10)
    {
        commissionDeduction = originalCommission * 50 / 100;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    decimal performanceBonus = 0;
    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 3000;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales            : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products      : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales              : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target         : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement     : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate            : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate        : {commissionRate}%");
    Console.WriteLine($"Original Commission    : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction   : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission       : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus      : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation     : {finalCompensation:N2} EGP");

    string performanceStatus = "Needs Improvement";
    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }

    Console.WriteLine($"Performance Status     : {performanceStatus}");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}
