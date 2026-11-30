static class SavingsAccount
{
    public static float InterestRate(decimal balance)
    {
        float rate = 0;
        if (balance < 0) { rate = 3.213f; }
        else if (balance < 1000) { rate = 0.5f; }
        else if (balance < 5000) { rate = 1.621f; }
        else if (balance >= 5000) { rate = 2.475f; }
        return rate;
    }

    public static decimal Interest(decimal balance) => 0.01m * (balance * (decimal)InterestRate(balance));

    public static decimal AnnualBalanceUpdate(decimal balance) => balance + Interest(balance);

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        int i = 0;
        while (balance < targetBalance)
        {
            i++;
            balance = AnnualBalanceUpdate(balance);
        }
        return i;
    }
}
