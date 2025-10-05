using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    // Sample data - in a real application, this would come from a database
    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 999.99, Stock = 15 },
        new Product { Id = 2, Name = "Smartphone", Price = 699.99, Stock = 25 },
        new Product { Id = 3, Name = "Tablet", Price = 399.99, Stock = 0 },
        new Product { Id = 4, Name = "Headphones", Price = 199.99, Stock = 50 },
        new Product { Id = 5, Name = "Smart Watch", Price = 299.99, Stock = 12 },
        new Product { Id = 6, Name = "Gaming Console", Price = 499.99, Stock = 8 },
        new Product { Id = 7, Name = "Monitor", Price = 249.99, Stock = 20 },
        new Product { Id = 8, Name = "Keyboard", Price = 79.99, Stock = 35 },
        new Product { Id = 9, Name = "Mouse", Price = 49.99, Stock = 40 },
        new Product { Id = 10, Name = "Webcam", Price = 89.99, Stock = 18 }
    };

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<ApiResponse<Product[]>> GetProducts()
    {
        try
        {
            _logger.LogInformation("Fetching all products");
            
            var products = _products.ToArray();
            
            return Ok(new ApiResponse<Product[]>
            {
                Success = true,
                Data = products
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching products");
            return StatusCode(500, new ApiResponse<Product[]>
            {
                Success = false,
                ErrorMessage = "An error occurred while fetching products"
            });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<ApiResponse<Product>> GetProduct(int id)
    {
        try
        {
            _logger.LogInformation("Fetching product with ID: {ProductId}", id);
            
            var product = _products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound(new ApiResponse<Product>
                {
                    Success = false,
                    ErrorMessage = $"Product with ID {id} not found"
                });
            }

            return Ok(new ApiResponse<Product>
            {
                Success = true,
                Data = product
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching product with ID: {ProductId}", id);
            return StatusCode(500, new ApiResponse<Product>
            {
                Success = false,
                ErrorMessage = "An error occurred while fetching the product"
            });
        }
    }

    [HttpPost]
    public ActionResult<ApiResponse<Product>> CreateProduct([FromBody] Product product)
    {
        try
        {
            if (product == null)
            {
                return BadRequest(new ApiResponse<Product>
                {
                    Success = false,
                    ErrorMessage = "Product data is required"
                });
            }

            product.Id = _products.Max(p => p.Id) + 1;
            _products.Add(product);

            _logger.LogInformation("Created new product with ID: {ProductId}", product.Id);

            return CreatedAtAction(
                nameof(GetProduct), 
                new { id = product.Id }, 
                new ApiResponse<Product>
                {
                    Success = true,
                    Data = product
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating product");
            return StatusCode(500, new ApiResponse<Product>
            {
                Success = false,
                ErrorMessage = "An error occurred while creating the product"
            });
        }
    }
}