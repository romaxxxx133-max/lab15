namespace lab15
{
    public class CreditCalculator
    {
        public ICreditStrategy Strategy { get; set; }

        public CreditCalculator(ICreditStrategy strategy)
        {
            Strategy = strategy;
        }

        public double Calculate(double amount, int months)
        {
            return Strategy.CalculateOverpayment(amount, months);
        }
    }
}