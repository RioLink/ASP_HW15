namespace ASP_HW15.Services
{
    public class CalculatorService : ICalculatorService
    {
        public int Add(int a, int b) => a + b;

        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Cannot divide by zero");

            return (double)a / b;
        }
    }
}
