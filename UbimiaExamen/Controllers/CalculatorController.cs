using Microsoft.AspNetCore.Mvc;
using UbimiaExamen.Services;

namespace UbimiaExamen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculatorController : ControllerBase
{
    private readonly IFactorialService _factorialService;
    private readonly ISortingService _sortingService;

    public CalculatorController(IFactorialService factorialService, ISortingService sortingService)
    {
        _factorialService = factorialService;
        _sortingService = sortingService;
    }

    /// <summary>
    /// Calcula el factorial de un número entero
    /// </summary>
    /// <param name="number">Número entero para calcular el factorial</param>
    /// <returns>Resultado del factorial</returns>
    [HttpGet("factorial/{number}")]
    public IActionResult GetFactorial(int number)
    {
        try
        {
            var result = _factorialService.CalculateFactorial(number);
            return Ok(new
            {
                Number = number,
                Factorial = result,
                Success = true
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = "Error inesperado al calcular el factorial.",
                Details = ex.Message,
                Success = false
            });
        }
    }

    /// <summary>
    /// Calcula el factorial de un número entero (método POST)
    /// </summary>
    /// <param name="request">Objeto con el número a calcular</param>
    /// <returns>Resultado del factorial</returns>
    [HttpPost("factorial")]
    public IActionResult PostFactorial([FromBody] FactorialRequest request)
    {
        try
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Error = "La solicitud no puede ser nula.",
                    Success = false
                });
            }

            var result = _factorialService.CalculateFactorial(request.Number);
            return Ok(new
            {
                Number = request.Number,
                Factorial = result,
                Success = true
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = "Error inesperado al calcular el factorial.",
                Details = ex.Message,
                Success = false
            });
        }
    }

    /// <summary>
    /// Ordena un arreglo de números enteros de menor a mayor
    /// </summary>
    /// <param name="request">Objeto con el arreglo de números a ordenar</param>
    /// <returns>Arreglo ordenado</returns>
    [HttpPost("sort")]
    public IActionResult SortNumbers([FromBody] SortRequest request)
    {
        try
        {
            if (request == null || request.Numbers == null)
            {
                return BadRequest(new
                {
                    Error = "La solicitud y los números no pueden ser nulos.",
                    Success = false
                });
            }

            var sortedNumbers = _sortingService.SortNumbers(request.Numbers);
            return Ok(new
            {
                OriginalNumbers = request.Numbers,
                SortedNumbers = sortedNumbers,
                Success = true
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(500, new
            {
                Error = ex.Message,
                Success = false
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = "Error inesperado al ordenar los números.",
                Details = ex.Message,
                Success = false
            });
        }
    }
}

public class FactorialRequest
{
    public int Number { get; set; }
}

public class SortRequest
{
    public int[] Numbers { get; set; } = Array.Empty<int>();
}
