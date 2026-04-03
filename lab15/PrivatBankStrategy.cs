namespace lab15
{
    public class PrivatBankStrategy : ICreditStrategy
    {
        public double CalculateOverpayment(double amount, int months)
        {
            double annualRate = 0.20;
            return amount * annualRate * months / 12;
        }
    }
}