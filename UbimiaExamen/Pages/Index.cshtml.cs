using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UbimiaExamen.Services;

namespace UbimiaExamen.Pages;

public class IndexModel : PageModel
{
    private readonly IFactorialService _factorialService;
    private readonly ISortingService _sortingService;

    public IndexModel(IFactorialService factorialService, ISortingService sortingService)
    {
        _factorialService = factorialService;
        _sortingService = sortingService;
    }

    public int? FactorialInput { get; set; }
    public long? FactorialResult { get; set; }
    public string? ErrorMessage { get; set; }

    public string? NumbersInput { get; set; }
    public int[]? OriginalNumbers { get; set; }
    public int[]? SortedNumbers { get; set; }
    public string? SortErrorMessage { get; set; }

    public void OnGet()
    {
        // Página inicial, sin cálculos
    }

    public IActionResult OnPostCalculateFactorial(int factorialNumber)
    {
        FactorialInput = factorialNumber;
        ErrorMessage = null;
        FactorialResult = null;

        try
        {
            FactorialResult = _factorialService.CalculateFactorial(factorialNumber);
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error inesperado: {ex.Message}";
        }

        return Page();
    }

    public IActionResult OnPostSortNumbers(string numbersToSort)
    {
        NumbersInput = numbersToSort;
        SortErrorMessage = null;
        SortedNumbers = null;
        OriginalNumbers = null;

        try
        {
            if (string.IsNullOrWhiteSpace(numbersToSort))
            {
                SortErrorMessage = "Debe ingresar al menos un número.";
                return Page();
            }

            var numberStrings = numbersToSort.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (numberStrings.Length == 0)
            {
                SortErrorMessage = "Debe ingresar al menos un número.";
                return Page();
            }

            var numbers = new List<int>();
            foreach (var numStr in numberStrings)
            {
                if (int.TryParse(numStr.Trim(), out int num))
                {
                    numbers.Add(num);
                }
                else
                {
                    SortErrorMessage = $"El valor '{numStr}' no es un número entero válido.";
                    return Page();
                }
            }

            OriginalNumbers = numbers.ToArray();
            SortedNumbers = _sortingService.SortNumbers(OriginalNumbers);
        }
        catch (ArgumentException ex)
        {
            SortErrorMessage = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            SortErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            SortErrorMessage = $"Error inesperado: {ex.Message}";
        }

        return Page();
    }
}
