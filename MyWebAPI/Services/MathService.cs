namespace MyWebAPI.Services;

public class MathService
{
    public double Power(double baseNum, int exponent)
    {
        if (baseNum == 0 && exponent <= 0)
            throw new ArgumentException("0 не можна підносити до нульового або від'ємного степеня.", nameof(exponent));

        if (exponent == 0)
            return 1.0;

        if (exponent < 0)
            return 1.0 / Power(baseNum, -exponent);

        double result = 1.0;
        double currentBase = baseNum;
        int exp = exponent;

        while (exp > 0)
        {
            if ((exp & 1) == 1)
                result *= currentBase;
            currentBase *= currentBase;
            exp >>= 1;
        }

        return result;
    }

    public double Sqrt(double number)
    {
        if (number < 0)
            throw new ArgumentOutOfRangeException(nameof(number), number, "Квадратний корінь з від'ємного числа не визначений.");

        if (number == 0)
            return 0.0;

        return Math.Sqrt(number);
    }

    public double Average(IEnumerable<double> numbers)
    {
        if (numbers == null)
            throw new ArgumentNullException(nameof(numbers), "Колекція чисел не може бути null.");

        double sum = 0.0;
        long count = 0;

        foreach (var num in numbers)
        {
            sum += num;
            count++;
        }

        if (count == 0)
            throw new ArgumentException("Неможливо обчислити середнє значення для порожньої колекції.", nameof(numbers));

        return sum / count;
    }

    public long Factorial(int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n), n, "Факторіал визначений лише для невід'ємних чисел.");
        if (n > 20)
            throw new ArgumentOutOfRangeException(nameof(n), n, "Значення факторіалу виходить за межі long.");

        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}
