namespace Interfaces
{
    public class CalculatorService
    {
        public int Add(int a, int b) => a + b;

        public int Subtract(int a, int b) => a - b;

        public int Multiply(int a, int b) => a * b;

        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("No se puede dividir entre cero");
            return (double)a / b;
        }
    }
}

