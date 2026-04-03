namespace lab15
{
    public class MonoBankStrategy : ICreditStrategy
    {
        public double CalculateOverpayment(double amount, int months)
        {
            double annualRate = 0.28;
            return amount * annualRate * months / 12;
        }
    }
}