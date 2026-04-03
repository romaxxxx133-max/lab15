namespace lab15
{
    public class OschadBankStrategy : ICreditStrategy
    {
        public double CalculateOverpayment(double amount, int months)
        {
            double annualRate = 0.24;
            return amount * annualRate * months / 12;
        }
    }
}