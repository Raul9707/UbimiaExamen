namespace UbimiaExamen.Services;

public interface IFactorialService
{
    long CalculateFactorial(int number);
}

public class FactorialService : IFactorialService
{
    public long CalculateFactorial(int number)
    {
        try
        {
            if (number < 0)
            {
                throw new ArgumentException("El número debe ser positivo o cero.");
            }

            if (number > 20)
            {
                throw new ArgumentException("El número es demasiado grande. El factorial máximo soportado es 20.");
            }

            if (number == 0 || number == 1)
            {
                return 1;
            }

            long result = 1;
            for (int i = 2; i <= number; i++)
            {
                checked
                {
                    result *= i;
                }
            }

            return result;
        }
        catch (OverflowException)
        {
            throw new InvalidOperationException("El resultado del factorial es demasiado grande para ser representado.");
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error al calcular el factorial.", ex);
        }
    }
}
