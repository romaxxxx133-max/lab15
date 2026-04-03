namespace lab15
{
    public interface ICreditStrategy
    {
        double CalculateOverpayment(double amount, int months);
    }
}