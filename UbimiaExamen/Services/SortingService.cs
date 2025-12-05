namespace UbimiaExamen.Services;

public interface ISortingService
{
    int[] SortNumbers(int[] numbers);
}

public class SortingService : ISortingService
{
    public int[] SortNumbers(int[] numbers)
    {
        try
        {
            if (numbers == null)
            {
                throw new ArgumentNullException(nameof(numbers), "El arreglo de números no puede ser nulo.");
            }

            if (numbers.Length == 0)
            {
                throw new ArgumentException("El arreglo de números no puede estar vacío.", nameof(numbers));
            }

            int[] sortedNumbers = (int[])numbers.Clone();
            
            // Algoritmo de ordenamiento Bubble Sort
            int n = sortedNumbers.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (sortedNumbers[j] > sortedNumbers[j + 1])
                    {
                        // Intercambio
                        int temp = sortedNumbers[j];
                        sortedNumbers[j] = sortedNumbers[j + 1];
                        sortedNumbers[j + 1] = temp;
                    }
                }
            }

            return sortedNumbers;
        }
        catch (ArgumentNullException)
        {
            throw;
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error al ordenar los números.", ex);
        }
    }
}
