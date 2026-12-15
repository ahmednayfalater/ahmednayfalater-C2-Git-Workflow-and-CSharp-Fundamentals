// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000;
decimal grossSales = 210000;
decimal returnedProducts = 6000;
decimal monthlyTarget = 120000;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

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

    // ========== REPORT ==========
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
    Console.WriteLine(errorMessage);
}
